using Microsoft.Extensions.DependencyInjection;
using Return.Factory;
using Return.Map.Abstract;
using Return.Map.Configuration;
using Return.Map.DependencyInjection;
using Return.Map.Extensions;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

/// <summary>Kişinin kendi dönüşümü: IReturnConverter, explicit/implicit operatör ve temsilci.</summary>
public class OwnConversionTests : IDisposable
{
	public class Customer
	{
		public string Name { get; set; } = "";
		public Money Balance { get; set; } = new(0);
		public Address? Address { get; set; }
		public List<Address> Branches { get; set; } = new();

		public static explicit operator CustomerDto(Customer c) => new() { Name = "operatör: " + c.Name };
	}
	public record Money(decimal Amount)
	{
		public static implicit operator decimal(Money money) => money.Amount;
	}
	public class Address { public string City { get; set; } = ""; }
	public class AddressDto { public string Line { get; set; } = ""; }
	public class CustomerDto
	{
		public string Name { get; set; } = "";
		public decimal Balance { get; set; }
		public AddressDto? Address { get; set; } = new();
		public List<AddressDto>? Branches { get; set; }
	}

	public class Prefix { public string Text { get; init; } = "sınıf: "; }
	public class CustomerConverter : IReturnConverter<Customer, CustomerDto>
	{
		private readonly Prefix _prefix;
		public CustomerConverter(Prefix prefix) => _prefix = prefix;
		public CustomerDto Convert(Customer source) => new() { Name = _prefix.Text + source.Name };
	}
	public class BrokenConverter : IReturnConverter<Customer, CustomerDto>
	{
		public CustomerDto Convert(Customer source) => throw new FormatException("bozuk");
	}

	private static readonly Customer Source = new()
	{
		Name = "Taha",
		Balance = new Money(5),
		Address = new Address { City = "Ankara" },
		Branches = { new Address { City = "İzmir" }, new Address { City = "Bursa" } }
	};

	public void Dispose() => StaticMapper.Reset();

	private static ReturnMapper Mapper(Action<MapperConfiguration> configure)
	{
		var configuration = new MapperConfiguration();
		configure(configuration);
		return new ReturnMapper(configuration);
	}

	[Fact]
	public void Converter_ShouldBeUsedInTheChain()
	{
		var mapper = Mapper(c => c.Use(new CustomerConverter(new Prefix())));

		Assert.Equal("sınıf: Taha", Result.Ok(Source).Map<Customer, CustomerDto>(mapper).Data!.Name);
	}

	[Fact]
	public void Operators_ShouldBeUsable()
	{
		var mapper = Mapper(c => c
			.Use<Customer, CustomerDto>(x => (CustomerDto)x)
			.Use<Money, decimal>(x => x));

		Assert.Equal("operatör: Taha", mapper.Map<Customer, CustomerDto>(Source).Name);
		Assert.Equal(5m, mapper.Map<Money, decimal>(Source.Balance));
	}

	[Fact]
	public void Operator_ShouldNotBeUsedUnlessRegistered() =>
		Assert.Equal("Taha", new ReturnMapper().Map<Customer, CustomerDto>(Source).Name);

	[Fact]
	public void Use_ShouldWinOverRules()
	{
		var mapper = Mapper(c => c
			.Use(new CustomerConverter(new Prefix()))
			.For<Customer, CustomerDto>(m => m.Default(d => d.Name, "kural")));

		Assert.Equal("sınıf: Taha", mapper.Map<Customer, CustomerDto>(Source).Name);
	}

	[Fact]
	public void Use_ShouldApplyToListItems()
	{
		var mapper = Mapper(c => c.Use(new CustomerConverter(new Prefix())));

		var list = mapper.Map<List<Customer>, List<CustomerDto>>(new() { Source, null! });

		Assert.Equal("sınıf: Taha", list[0].Name);
		Assert.Null(list[1]);
	}

	[Fact]
	public void Use_ShouldFillMembersWhoseTypesDiffer()
	{
		var mapper = Mapper(c => c
			.Use<Money, decimal>(x => x)
			.Use<Address, AddressDto>(a => new AddressDto { Line = a.City }));

		var dto = mapper.Map<Customer, CustomerDto>(Source);

		Assert.Equal(5m, dto.Balance);
		Assert.Equal("Ankara", dto.Address!.Line);
		Assert.Equal(new[] { "İzmir", "Bursa" }, dto.Branches!.Select(b => b.Line));
	}

	[Fact]
	public void Use_ShouldNotCallTheConverterForANullMember()
	{
		var mapper = Mapper(c => c.Use<Address, AddressDto>(a => new AddressDto { Line = a.City }));

		var dto = mapper.Map<Customer, CustomerDto>(new Customer { Address = null, Branches = null! });

		Assert.Null(dto.Address);
		Assert.Null(dto.Branches);
	}

	[Fact]
	public void Use_Null_ShouldThrow()
	{
		Assert.Throws<ArgumentNullException>(() => new MapperConfiguration().Use((Func<Money, decimal>)null!));
		Assert.Throws<ArgumentNullException>(() => new MapperConfiguration().Use((IReturnConverter<Money, decimal>)null!));
	}

	[Fact]
	public void ConverterException_ShouldBecomeAFailedResult()
	{
		var mapped = Result.Ok(Source).Map<Customer, CustomerDto>(Mapper(c => c.Use(new BrokenConverter())));

		Assert.False(mapped.Status);
		Assert.IsType<FormatException>(mapped.Exception);
	}

	[Fact]
	public void WithoutDI_ShouldWorkThroughConfigure()
	{
		ReturnMappingExtensions.Configure(Mapper(c => c.Use<Customer, CustomerDto>(x => (CustomerDto)x)));

		Assert.Equal("operatör: Taha", Result.Ok(Source).Map<Customer, CustomerDto>().Data!.Name);
	}

	[Fact]
	public void WithDI_ConverterShouldGetItsDependencies()
	{
		using var provider = new ServiceCollection()
			.AddSingleton(new Prefix { Text = "DI: " })
			.AddSingleton<CustomerConverter>()
			.AddSingleton<IReturnMapper>(sp => new ReturnMapper(
				new MapperConfiguration().Use(sp.GetRequiredService<CustomerConverter>())))
			.BuildServiceProvider();

		provider.UseReturnMapper();

		Assert.Equal("DI: Taha", Result.Ok(Source).Map<Customer, CustomerDto>().Data!.Name);
	}
}
