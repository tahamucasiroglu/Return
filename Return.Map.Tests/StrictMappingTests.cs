using Return.Factory;
using Return.Map.Configuration;
using Return.Map.Extensions;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

public class StrictMappingTests
{
	public class ReadOnlyDest
	{
		public ReadOnlyDest(string name, string note) { Name = name; Note = note; }
		public string Name { get; }
		public string Note { get; }
	}

	private static ReturnMapper Strict(Action<MapperConfiguration>? configure = null)
	{
		var configuration = new MapperConfiguration().Strict();
		configure?.Invoke(configuration);
		return new ReturnMapper(configuration);
	}

	[Fact]
	public void UnmatchedMembers_ShouldAllBeListed()
	{
		var user = Assert.Throws<InvalidOperationException>(() =>
			Strict().Map<SourceUser, DestUser>(new("a", "b", 1, "c")));
		var number = Assert.Throws<InvalidOperationException>(() =>
			Strict().Map<TypeSource, TypeDest>(new(1, "a")));
		var constructor = Assert.Throws<InvalidOperationException>(() =>
			Strict().Map<SimpleSource, ReadOnlyDest>(new("a", 1)));

		Assert.Contains("FullName, Role, InternalId", user.Message);
		Assert.DoesNotContain("Age", user.Message);
		Assert.Contains("Number (System.Int32 -> System.Int64)", number.Message);
		Assert.Contains("note", constructor.Message);
	}

	[Fact]
	public void MembersWithARuleOrConverter_ShouldBeAccepted()
	{
		var user = Strict(c => c.For<SourceUser, DestUser>(m => m
			.Map(d => d.FullName, s => s.FirstName).Default(d => d.Role, null!).Ignore(d => d.InternalId)));
		var number = Strict(c => c.Use<int, long>(x => x));

		Assert.Equal("a", user.Map<SourceUser, DestUser>(new("a", "b", 1, "c")).FullName);
		Assert.Equal(1L, number.Map<TypeSource, TypeDest>(new(1, "a")).Number);
	}

	[Fact]
	public void ListItems_ShouldBeCheckedToo() =>
		Assert.Throws<InvalidOperationException>(() => Strict().Map<List<TypeSource>, List<TypeDest>>(new()));

	[Fact]
	public void InTheChain_ShouldBecomeAFailedResult()
	{
		var mapped = Result.Ok(new TypeSource(1, "a")).Map<TypeSource, TypeDest>(Strict());

		Assert.False(mapped.Status);
		Assert.IsType<InvalidOperationException>(mapped.Exception);
	}
}
