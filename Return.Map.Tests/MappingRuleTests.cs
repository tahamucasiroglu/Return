using Return.Map.Configuration;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

public class MappingRuleTests
{
	public interface IHasId { int Id { get; } }
	public class Address { public string City { get; set; } = ""; }
	public class Account
	{
		public string? FullName { get; set; }
		public string? Role { get; set; }
		public string? PasswordHash { get; set; }
		public string? City { get; set; }
		public int? Age { get; set; }
	}
	public class AccountDto : IHasId
	{
		public int Id { get; set; } = 3;
		public string? FullName { get; set; }
		public string? Role { get; set; }
		public string? PasswordHash { get; set; }
		public string? City { get; set; }
		public int? Age { get; set; }
		public Address? Address { get; set; }
		public List<string>? Tags { get; set; }
		public string? Field;
	}
	public record AccountRecord(string? FullName, string? PasswordHash, int? Age);

	private static readonly Account Source = new()
	{
		FullName = "Taha", Role = "Admin", PasswordHash = "abc", City = "Ankara", Age = 30
	};

	private static AccountDto Map(params Action<PropertyMapper<Account, AccountDto>>[] rules)
	{
		var configuration = new MapperConfiguration();
		foreach (var rule in rules)
			configuration.For(rule);
		return new ReturnMapper(configuration).Map<Account, AccountDto>(Source);
	}

	[Fact]
	public void Default_Null_ShouldClearTheMember()
	{
		var dto = Map(m => m.Default(d => d.PasswordHash, null).Default(d => d.Age, null));

		Assert.Null(dto.PasswordHash);
		Assert.Null(dto.Age);
		Assert.Equal("Taha", dto.FullName);
	}

	[Fact]
	public void Default_Null_ShouldClearTheMemberOfARecord()
	{
		var configuration = new MapperConfiguration().For<Account, AccountRecord>(m => m
			.Default(d => d.PasswordHash, null).Default(d => d.Age, 5));

		var record = new ReturnMapper(configuration).Map<Account, AccountRecord>(Source);

		Assert.Equal(new AccountRecord("Taha", null, 5), record);
	}

	[Fact]
	public void Map_NullExpression_ShouldThrow() =>
		Assert.Throws<ArgumentNullException>(() => Map(m => m.Map(d => d.Role, null!)));

	[Fact]
	public void NestedOrFieldSelector_ShouldBeRejected()
	{
		Action<PropertyMapper<Account, AccountDto>>[] rules =
		{
			m => m.Map(d => d.Address!.City, s => s.City!),
			m => m.Default(d => d.Address!.City, "x"),
			m => m.Ignore(d => d.Address!.City),
			m => m.Ignore(d => d.Field)
		};

		Assert.All(rules, rule => Assert.Throws<ArgumentException>(() => Map(rule)));
		Assert.Contains("d.Address.City", Assert.Throws<ArgumentException>(() => Map(rules[2])).Message);
	}

	[Fact]
	public void SelectorThroughAnInterface_ShouldStillWork() =>
		Assert.Equal(9, Map(m => m.Default(d => ((IHasId)d).Id, 9)).Id);

	[Fact]
	public void SecondFor_ShouldKeepTheRulesItDoesNotTouch()
	{
		var dto = Map(
			m => m.Map(d => d.FullName, s => s.FullName + "!").Default(d => d.Role, "User"),
			m => m.Ignore(d => d.PasswordHash).Default(d => d.Role, "Guest"));

		Assert.Equal("Taha!", dto.FullName);
		Assert.Null(dto.PasswordHash);
		Assert.Equal("Guest", dto.Role);
	}

	[Fact]
	public void SecondFor_ShouldBeAbleToMapAnIgnoredMember() =>
		Assert.Equal("Admin", Map(m => m.Ignore(d => d.Role), m => m.Map(d => d.Role, s => s.Role)).Role);

	[Fact]
	public void Ignore_ShouldWinRegardlessOfOrder()
	{
		Assert.Null(Map(m => m.Map(d => d.Role, s => s.Role).Ignore(d => d.Role)).Role);
		Assert.Null(Map(m => m.Ignore(d => d.Role).Map(d => d.Role, s => s.Role)).Role);
	}

	[Fact]
	public void FirstRule_ShouldStillWinWithinOneFor() =>
		Assert.Equal("Admin", Map(m => m.Map(d => d.Role, s => s.Role).Default(d => d.Role, "User")).Role);

	// Default verilen nesneyi bütün sonuçlarda paylaşır; değiştirilebilir varsayılanın belgelenen yolu budur.
	[Fact]
	public void MutableDefault_ShouldBeCreatedPerMapping()
	{
		var mapper = new ReturnMapper(new MapperConfiguration()
			.For<Account, AccountDto>(m => m.Map(d => d.Tags, s => new List<string>())));

		Assert.NotSame(mapper.Map<Account, AccountDto>(Source).Tags, mapper.Map<Account, AccountDto>(Source).Tags);
	}
}
