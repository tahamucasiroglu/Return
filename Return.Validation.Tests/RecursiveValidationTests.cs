using System.ComponentModel.DataAnnotations;
using Return.Abstract;
using Xunit;

namespace Return.Validation.Tests;

public class RecursiveValidationTests
{
	public sealed class Address
	{
		[Required] public string? Street { get; set; }
	}

	public sealed class Order
	{
		[Required] public string? Title { get; set; } = "t";
		public Address? Address { get; set; }
		public List<Address> Others { get; set; } = new();
		public Dictionary<string, Address> ByName { get; set; } = new();
		public byte[] Bytes { get; set; } = new byte[3];
	}

	public sealed record CreateUser([Required] string Name, [Range(1, 9)] int Level);

	public sealed class Node
	{
		public Node? Other { get; set; }
		[Required] public string? Name { get; set; }
	}

	public sealed class Endless
	{
		public Endless Next => new();
	}

	private static IReturn<T> Deep<T>(T data) => Validation.Validate(data, new DataAnnotationsValidator<T>(recursive: true));

	[Fact]
	public void Nested_Objects_Lists_And_Dictionaries_Are_Validated_With_Their_Path()
	{
		var order = new Order { Address = new(), Others = { new() { Street = "s" }, new() }, ByName = { ["ev"] = new() } };

		var errors = Deep(order).Message!.Split(" | ");

		Assert.Equal(new[] { "Address.Street", "Others[1].Street", "ByName[ev].Street" }, errors.Select(e => e.Split(':')[0]));
		Assert.Contains("required", errors[0]);
	}

	[Fact]
	public void Root_List_And_Own_Members_Are_Validated()
	{
		Assert.StartsWith("[1].Street: ", Deep(new List<Address> { new() { Street = "s" }, new() }).Message);
		Assert.StartsWith("Title: ", Deep(new Order { Title = null }).Message);
	}

	[Fact]
	public void Record_Parameters_Are_Validated()
	{
		var errors = Deep(new CreateUser(null!, 10)).Message!.Split(" | ");

		Assert.Equal(new[] { "Name", "Level" }, errors.Select(e => e.Split(':')[0]));
		Assert.True(Deep(new CreateUser("a", 1)).Status);
	}

	[Fact]
	public void Valid_Graph_And_Cycles_Finish()
	{
		var a = new Node { Name = "a" };
		var b = new Node { Name = "b", Other = a };
		a.Other = b;

		var result = Deep(a);
		Assert.Same(a, result.Data);

		b.Name = null;
		Assert.StartsWith("Other.Name: ", Deep(a).Message);
	}

	[Fact]
	public void Endless_Graph_Is_Reported_Instead_Of_Overflowing_The_Stack()
	{
		Assert.Throws<InvalidOperationException>(() => Deep(new Endless()));
	}

	[Fact]
	public void Default_Is_Still_Top_Level_Only()
	{
		Assert.True(Validation.Validate(new Order { Address = new() }).Status);
		Assert.True(Validation.Validate(new List<Address> { new() }).Status);
		Assert.True(Validation.Validate(new CreateUser(null!, 0)).Status);
	}
}
