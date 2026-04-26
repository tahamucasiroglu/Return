using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using Mapster;
using Return.Abstract;
using Return.Factory;
using Return.Map.Abstract;
using Return.Map.Extensions;
using Return.Map.Mapping;
using ReturnMapConfig = Return.Map.Configuration.MapperConfiguration;

namespace ReturnBenchmarks;

// ================================================================
// DOMAIN TYPES — Record + Class, Simple → Complex
// ================================================================

// --- Simple Record (convention: same property names) ---
public record PersonRecord(string FirstName, string LastName, int Age, string Email);
public record PersonDtoRecord(string FirstName, string LastName, int Age, string Email);

// --- Simple Class (convention: same property names) ---
public class PersonClass
{
	public string FirstName { get; set; } = "";
	public string LastName { get; set; } = "";
	public int Age { get; set; }
	public string Email { get; set; } = "";
}
public class PersonDtoClass
{
	public string FirstName { get; set; } = "";
	public string LastName { get; set; } = "";
	public int Age { get; set; }
	public string Email { get; set; } = "";
}

// --- Complex Record (transform: different names + expression + default) ---
public record EmployeeRecord(string FirstName, string LastName, int Age, string Email, string Department, decimal Salary);
public record EmployeeDtoRecord(string FullName, int Age, string Role, string Email, string Department, decimal AnnualSalary);

// --- Complex Class (transform: different names + expression + default) ---
public class EmployeeClass
{
	public string FirstName { get; set; } = "";
	public string LastName { get; set; } = "";
	public int Age { get; set; }
	public string Email { get; set; } = "";
	public string Department { get; set; } = "";
	public decimal Salary { get; set; }
}
public class EmployeeDtoClass
{
	public string FullName { get; set; } = "";
	public int Age { get; set; }
	public string Role { get; set; } = "";
	public string Email { get; set; } = "";
	public string Department { get; set; } = "";
	public decimal AnnualSalary { get; set; }
}

// --- Nested Record (flatten: inner object → flat properties) ---
public record AddressRecord(string City, string Country, string ZipCode);
public record OrderRecord(string OrderId, decimal Total, AddressRecord ShippingAddress, string CustomerName);
public record OrderDtoRecord(string OrderId, decimal Total, string City, string Country, string CustomerName);

// --- Nested Class (flatten: inner object → flat properties) ---
public class AddressClass
{
	public string City { get; set; } = "";
	public string Country { get; set; } = "";
	public string ZipCode { get; set; } = "";
}
public class OrderClass
{
	public string OrderId { get; set; } = "";
	public decimal Total { get; set; }
	public AddressClass ShippingAddress { get; set; } = new();
	public string CustomerName { get; set; } = "";
}
public class OrderDtoClass
{
	public string OrderId { get; set; } = "";
	public decimal Total { get; set; }
	public string City { get; set; } = "";
	public string Country { get; set; } = "";
	public string CustomerName { get; set; } = "";
}

// ================================================================
// ADAPTERS — AutoMapper & Mapster IReturnMapper implementations
// ================================================================

public class AutoMapperProvider : IReturnMapper
{
	private readonly IMapper _mapper;
	public AutoMapperProvider(IMapper mapper) => _mapper = mapper;
	public TDestination Map<TSource, TDestination>(TSource source) => _mapper.Map<TSource, TDestination>(source);
}

public class MapsterProvider : IReturnMapper
{
	public TDestination Map<TSource, TDestination>(TSource source) => source.Adapt<TDestination>();
}

// ================================================================
// BENCHMARK
// ================================================================

[Config(typeof(BenchmarkConfig))]
[MemoryDiagnoser]
[RankColumn]
public class MapperBenchmark
{
	private const int N = 100;

	// Mappers
	private ReturnMapper _returnMapper = null!;
	private IMapper _autoMapper = null!;
	private IReturnMapper _autoMapperProvider = null!;
	private IReturnMapper _mapsterProvider = null!;

	// Batch data — Records
	private List<PersonRecord> _personRecords = null!;
	private List<EmployeeRecord> _employeeRecords = null!;
	private List<OrderRecord> _orderRecords = null!;

	// Batch data — Classes
	private List<PersonClass> _personClasses = null!;
	private List<EmployeeClass> _employeeClasses = null!;
	private List<OrderClass> _orderClasses = null!;

	// Manual mapper delegates
	private static readonly Func<PersonRecord, PersonDtoRecord> ManualPersonRecord = s =>
		new PersonDtoRecord(s.FirstName, s.LastName, s.Age, s.Email);

	private static readonly Func<PersonClass, PersonDtoClass> ManualPersonClass = s =>
		new PersonDtoClass { FirstName = s.FirstName, LastName = s.LastName, Age = s.Age, Email = s.Email };

	private static readonly Func<EmployeeRecord, EmployeeDtoRecord> ManualEmployeeRecord = s =>
		new EmployeeDtoRecord(s.FirstName + " " + s.LastName, s.Age, "Employee", s.Email, s.Department, s.Salary * 12);

	private static readonly Func<EmployeeClass, EmployeeDtoClass> ManualEmployeeClass = s =>
		new EmployeeDtoClass { FullName = s.FirstName + " " + s.LastName, Age = s.Age, Role = "Employee", Email = s.Email, Department = s.Department, AnnualSalary = s.Salary * 12 };

	private static readonly Func<OrderRecord, OrderDtoRecord> ManualOrderRecord = s =>
		new OrderDtoRecord(s.OrderId, s.Total, s.ShippingAddress.City, s.ShippingAddress.Country, s.CustomerName);

	private static readonly Func<OrderClass, OrderDtoClass> ManualOrderClass = s =>
		new OrderDtoClass { OrderId = s.OrderId, Total = s.Total, City = s.ShippingAddress.City, Country = s.ShippingAddress.Country, CustomerName = s.CustomerName };

	[GlobalSetup]
	public void GlobalSetup()
	{
		// --- ReturnMapper (configured) ---
		var config = new ReturnMapConfig();
		config.For<EmployeeRecord, EmployeeDtoRecord>(m => m
			.Map(d => d.FullName, s => s.FirstName + " " + s.LastName)
			.Default(d => d.Role, "Employee")
			.Map(d => d.AnnualSalary, s => s.Salary * 12));
		config.For<EmployeeClass, EmployeeDtoClass>(m => m
			.Map(d => d.FullName, s => s.FirstName + " " + s.LastName)
			.Default(d => d.Role, "Employee")
			.Map(d => d.AnnualSalary, s => s.Salary * 12));
		config.For<OrderRecord, OrderDtoRecord>(m => m
			.Map(d => d.City, s => s.ShippingAddress.City)
			.Map(d => d.Country, s => s.ShippingAddress.Country));
		config.For<OrderClass, OrderDtoClass>(m => m
			.Map(d => d.City, s => s.ShippingAddress.City)
			.Map(d => d.Country, s => s.ShippingAddress.Country));
		_returnMapper = new ReturnMapper(config);

		// --- AutoMapper ---
		var amConfig = new MapperConfiguration(cfg =>
		{
			cfg.CreateMap<PersonRecord, PersonDtoRecord>();
			cfg.CreateMap<PersonClass, PersonDtoClass>();
			cfg.CreateMap<EmployeeRecord, EmployeeDtoRecord>()
				.ConstructUsing((s, _) => new EmployeeDtoRecord(
					s.FirstName + " " + s.LastName, s.Age, "Employee", s.Email, s.Department, s.Salary * 12));
			cfg.CreateMap<EmployeeClass, EmployeeDtoClass>()
				.ForMember(d => d.FullName, o => o.MapFrom(s => s.FirstName + " " + s.LastName))
				.ForMember(d => d.Role, o => o.MapFrom(_ => "Employee"))
				.ForMember(d => d.AnnualSalary, o => o.MapFrom(s => s.Salary * 12));
			cfg.CreateMap<OrderRecord, OrderDtoRecord>()
				.ConstructUsing((s, _) => new OrderDtoRecord(
					s.OrderId, s.Total, s.ShippingAddress.City, s.ShippingAddress.Country, s.CustomerName));
			cfg.CreateMap<OrderClass, OrderDtoClass>()
				.ForMember(d => d.City, o => o.MapFrom(s => s.ShippingAddress.City))
				.ForMember(d => d.Country, o => o.MapFrom(s => s.ShippingAddress.Country));
		});
		_autoMapper = amConfig.CreateMapper();
		_autoMapperProvider = new AutoMapperProvider(_autoMapper);

		// --- Mapster ---
		TypeAdapterConfig<PersonRecord, PersonDtoRecord>.NewConfig();
		TypeAdapterConfig<PersonClass, PersonDtoClass>.NewConfig();
		TypeAdapterConfig<EmployeeRecord, EmployeeDtoRecord>.NewConfig()
			.Map(d => d.FullName, s => s.FirstName + " " + s.LastName)
			.Map(d => d.Role, _ => "Employee")
			.Map(d => d.AnnualSalary, s => s.Salary * 12);
		TypeAdapterConfig<EmployeeClass, EmployeeDtoClass>.NewConfig()
			.Map(d => d.FullName, s => s.FirstName + " " + s.LastName)
			.Map(d => d.Role, _ => "Employee")
			.Map(d => d.AnnualSalary, s => s.Salary * 12);
		TypeAdapterConfig<OrderRecord, OrderDtoRecord>.NewConfig()
			.Map(d => d.City, s => s.ShippingAddress.City)
			.Map(d => d.Country, s => s.ShippingAddress.Country);
		TypeAdapterConfig<OrderClass, OrderDtoClass>.NewConfig()
			.Map(d => d.City, s => s.ShippingAddress.City)
			.Map(d => d.Country, s => s.ShippingAddress.Country);
		_mapsterProvider = new MapsterProvider();

		// --- Batch data: 100 items each ---
		var rng = new Random(42);
		_personRecords = Enumerable.Range(1, N)
			.Select(i => new PersonRecord($"First{i}", $"Last{i}", 20 + rng.Next(40), $"user{i}@test.com"))
			.ToList();

		_personClasses = Enumerable.Range(1, N)
			.Select(i => new PersonClass { FirstName = $"First{i}", LastName = $"Last{i}", Age = 20 + rng.Next(40), Email = $"user{i}@test.com" })
			.ToList();

		_employeeRecords = Enumerable.Range(1, N)
			.Select(i => new EmployeeRecord($"First{i}", $"Last{i}", 25 + rng.Next(30), $"emp{i}@corp.com", $"Dept{(i % 5) + 1}", 5000m + rng.Next(5000)))
			.ToList();

		_employeeClasses = Enumerable.Range(1, N)
			.Select(i => new EmployeeClass { FirstName = $"First{i}", LastName = $"Last{i}", Age = 25 + rng.Next(30), Email = $"emp{i}@corp.com", Department = $"Dept{(i % 5) + 1}", Salary = 5000m + rng.Next(5000) })
			.ToList();

		_orderRecords = Enumerable.Range(1, N)
			.Select(i => new OrderRecord($"ORD-{i:D4}", 100m + rng.Next(5000), new AddressRecord($"City{i % 10}", $"Country{i % 3}", $"Zip{i}"), $"Customer{i}"))
			.ToList();

		_orderClasses = Enumerable.Range(1, N)
			.Select(i => new OrderClass { OrderId = $"ORD-{i:D4}", Total = 100m + rng.Next(5000), ShippingAddress = new AddressClass { City = $"City{i % 10}", Country = $"Country{i % 3}", ZipCode = $"Zip{i}" }, CustomerName = $"Customer{i}" })
			.ToList();

		// Warmup caches
		_returnMapper.Map<PersonRecord, PersonDtoRecord>(_personRecords[0]);
		_returnMapper.Map<PersonClass, PersonDtoClass>(_personClasses[0]);
		_returnMapper.Map<EmployeeRecord, EmployeeDtoRecord>(_employeeRecords[0]);
		_returnMapper.Map<EmployeeClass, EmployeeDtoClass>(_employeeClasses[0]);
		_returnMapper.Map<OrderRecord, OrderDtoRecord>(_orderRecords[0]);
		_returnMapper.Map<OrderClass, OrderDtoClass>(_orderClasses[0]);
		_autoMapper.Map<PersonRecord, PersonDtoRecord>(_personRecords[0]);
		_autoMapper.Map<EmployeeRecord, EmployeeDtoRecord>(_employeeRecords[0]);
		_autoMapper.Map<OrderRecord, OrderDtoRecord>(_orderRecords[0]);
		_personRecords[0].Adapt<PersonDtoRecord>();
		_employeeRecords[0].Adapt<EmployeeDtoRecord>();
	}

	// ================================================================
	// 1. SIMPLE RECORD — Convention (same names)
	// ================================================================

	[Benchmark(Baseline = true, Description = "Manual: Record Simple x100")]
	[BenchmarkCategory("SimpleRecord")]
	public List<PersonDtoRecord> Manual_SimpleRecord() =>
		_personRecords.Select(ManualPersonRecord).ToList();

	[Benchmark(Description = "AutoMapper: Record Simple x100")]
	[BenchmarkCategory("SimpleRecord")]
	public List<PersonDtoRecord> AutoMapper_SimpleRecord() =>
		_autoMapper.Map<List<PersonDtoRecord>>(_personRecords);

	[Benchmark(Description = "Mapster: Record Simple x100")]
	[BenchmarkCategory("SimpleRecord")]
	public List<PersonDtoRecord> Mapster_SimpleRecord() =>
		_personRecords.Select(s => s.Adapt<PersonDtoRecord>()).ToList();

	[Benchmark(Description = "IReturn+ReturnMapper: Record Simple x100")]
	[BenchmarkCategory("SimpleRecord")]
	public List<IReturn<PersonDtoRecord>> IReturn_ReturnMapper_SimpleRecord() =>
		_personRecords.Select(s => Result.Ok(s).Map<PersonRecord, PersonDtoRecord>(_returnMapper)).ToList();

	[Benchmark(Description = "IReturn+AutoMapper: Record Simple x100")]
	[BenchmarkCategory("SimpleRecord")]
	public List<IReturn<PersonDtoRecord>> IReturn_AutoMapper_SimpleRecord() =>
		_personRecords.Select(s => Result.Ok(s).Map<PersonRecord, PersonDtoRecord>(_autoMapperProvider)).ToList();

	[Benchmark(Description = "IReturn+Mapster: Record Simple x100")]
	[BenchmarkCategory("SimpleRecord")]
	public List<IReturn<PersonDtoRecord>> IReturn_Mapster_SimpleRecord() =>
		_personRecords.Select(s => Result.Ok(s).Map<PersonRecord, PersonDtoRecord>(_mapsterProvider)).ToList();

	// ================================================================
	// 2. SIMPLE CLASS — Convention (same names)
	// ================================================================

	[Benchmark(Description = "Manual: Class Simple x100")]
	[BenchmarkCategory("SimpleClass")]
	public List<PersonDtoClass> Manual_SimpleClass() =>
		_personClasses.Select(ManualPersonClass).ToList();

	[Benchmark(Description = "AutoMapper: Class Simple x100")]
	[BenchmarkCategory("SimpleClass")]
	public List<PersonDtoClass> AutoMapper_SimpleClass() =>
		_autoMapper.Map<List<PersonDtoClass>>(_personClasses);

	[Benchmark(Description = "Mapster: Class Simple x100")]
	[BenchmarkCategory("SimpleClass")]
	public List<PersonDtoClass> Mapster_SimpleClass() =>
		_personClasses.Select(s => s.Adapt<PersonDtoClass>()).ToList();

	[Benchmark(Description = "IReturn+ReturnMapper: Class Simple x100")]
	[BenchmarkCategory("SimpleClass")]
	public List<IReturn<PersonDtoClass>> IReturn_ReturnMapper_SimpleClass() =>
		_personClasses.Select(s => Result.Ok(s).Map<PersonClass, PersonDtoClass>(_returnMapper)).ToList();

	[Benchmark(Description = "IReturn+AutoMapper: Class Simple x100")]
	[BenchmarkCategory("SimpleClass")]
	public List<IReturn<PersonDtoClass>> IReturn_AutoMapper_SimpleClass() =>
		_personClasses.Select(s => Result.Ok(s).Map<PersonClass, PersonDtoClass>(_autoMapperProvider)).ToList();

	[Benchmark(Description = "IReturn+Mapster: Class Simple x100")]
	[BenchmarkCategory("SimpleClass")]
	public List<IReturn<PersonDtoClass>> IReturn_Mapster_SimpleClass() =>
		_personClasses.Select(s => Result.Ok(s).Map<PersonClass, PersonDtoClass>(_mapsterProvider)).ToList();

	// ================================================================
	// 3. COMPLEX RECORD — Transform (different names + expression + default)
	// ================================================================

	[Benchmark(Description = "Manual: Record Complex x100")]
	[BenchmarkCategory("ComplexRecord")]
	public List<EmployeeDtoRecord> Manual_ComplexRecord() =>
		_employeeRecords.Select(ManualEmployeeRecord).ToList();

	[Benchmark(Description = "AutoMapper: Record Complex x100")]
	[BenchmarkCategory("ComplexRecord")]
	public List<EmployeeDtoRecord> AutoMapper_ComplexRecord() =>
		_autoMapper.Map<List<EmployeeDtoRecord>>(_employeeRecords);

	[Benchmark(Description = "Mapster: Record Complex x100")]
	[BenchmarkCategory("ComplexRecord")]
	public List<EmployeeDtoRecord> Mapster_ComplexRecord() =>
		_employeeRecords.Select(s => s.Adapt<EmployeeDtoRecord>()).ToList();

	[Benchmark(Description = "IReturn+ReturnMapper: Record Complex x100")]
	[BenchmarkCategory("ComplexRecord")]
	public List<IReturn<EmployeeDtoRecord>> IReturn_ReturnMapper_ComplexRecord() =>
		_employeeRecords.Select(s => Result.Ok(s).Map<EmployeeRecord, EmployeeDtoRecord>(_returnMapper)).ToList();

	[Benchmark(Description = "IReturn+AutoMapper: Record Complex x100")]
	[BenchmarkCategory("ComplexRecord")]
	public List<IReturn<EmployeeDtoRecord>> IReturn_AutoMapper_ComplexRecord() =>
		_employeeRecords.Select(s => Result.Ok(s).Map<EmployeeRecord, EmployeeDtoRecord>(_autoMapperProvider)).ToList();

	[Benchmark(Description = "IReturn+Mapster: Record Complex x100")]
	[BenchmarkCategory("ComplexRecord")]
	public List<IReturn<EmployeeDtoRecord>> IReturn_Mapster_ComplexRecord() =>
		_employeeRecords.Select(s => Result.Ok(s).Map<EmployeeRecord, EmployeeDtoRecord>(_mapsterProvider)).ToList();

	// ================================================================
	// 4. COMPLEX CLASS — Transform (different names + expression + default)
	// ================================================================

	[Benchmark(Description = "Manual: Class Complex x100")]
	[BenchmarkCategory("ComplexClass")]
	public List<EmployeeDtoClass> Manual_ComplexClass() =>
		_employeeClasses.Select(ManualEmployeeClass).ToList();

	[Benchmark(Description = "AutoMapper: Class Complex x100")]
	[BenchmarkCategory("ComplexClass")]
	public List<EmployeeDtoClass> AutoMapper_ComplexClass() =>
		_autoMapper.Map<List<EmployeeDtoClass>>(_employeeClasses);

	[Benchmark(Description = "Mapster: Class Complex x100")]
	[BenchmarkCategory("ComplexClass")]
	public List<EmployeeDtoClass> Mapster_ComplexClass() =>
		_employeeClasses.Select(s => s.Adapt<EmployeeDtoClass>()).ToList();

	[Benchmark(Description = "IReturn+ReturnMapper: Class Complex x100")]
	[BenchmarkCategory("ComplexClass")]
	public List<IReturn<EmployeeDtoClass>> IReturn_ReturnMapper_ComplexClass() =>
		_employeeClasses.Select(s => Result.Ok(s).Map<EmployeeClass, EmployeeDtoClass>(_returnMapper)).ToList();

	[Benchmark(Description = "IReturn+AutoMapper: Class Complex x100")]
	[BenchmarkCategory("ComplexClass")]
	public List<IReturn<EmployeeDtoClass>> IReturn_AutoMapper_ComplexClass() =>
		_employeeClasses.Select(s => Result.Ok(s).Map<EmployeeClass, EmployeeDtoClass>(_autoMapperProvider)).ToList();

	[Benchmark(Description = "IReturn+Mapster: Class Complex x100")]
	[BenchmarkCategory("ComplexClass")]
	public List<IReturn<EmployeeDtoClass>> IReturn_Mapster_ComplexClass() =>
		_employeeClasses.Select(s => Result.Ok(s).Map<EmployeeClass, EmployeeDtoClass>(_mapsterProvider)).ToList();

	// ================================================================
	// 5. NESTED RECORD — Flatten (inner object → flat properties)
	// ================================================================

	[Benchmark(Description = "Manual: Record Nested x100")]
	[BenchmarkCategory("NestedRecord")]
	public List<OrderDtoRecord> Manual_NestedRecord() =>
		_orderRecords.Select(ManualOrderRecord).ToList();

	[Benchmark(Description = "AutoMapper: Record Nested x100")]
	[BenchmarkCategory("NestedRecord")]
	public List<OrderDtoRecord> AutoMapper_NestedRecord() =>
		_autoMapper.Map<List<OrderDtoRecord>>(_orderRecords);

	[Benchmark(Description = "Mapster: Record Nested x100")]
	[BenchmarkCategory("NestedRecord")]
	public List<OrderDtoRecord> Mapster_NestedRecord() =>
		_orderRecords.Select(s => s.Adapt<OrderDtoRecord>()).ToList();

	[Benchmark(Description = "IReturn+ReturnMapper: Record Nested x100")]
	[BenchmarkCategory("NestedRecord")]
	public List<IReturn<OrderDtoRecord>> IReturn_ReturnMapper_NestedRecord() =>
		_orderRecords.Select(s => Result.Ok(s).Map<OrderRecord, OrderDtoRecord>(_returnMapper)).ToList();

	[Benchmark(Description = "IReturn+AutoMapper: Record Nested x100")]
	[BenchmarkCategory("NestedRecord")]
	public List<IReturn<OrderDtoRecord>> IReturn_AutoMapper_NestedRecord() =>
		_orderRecords.Select(s => Result.Ok(s).Map<OrderRecord, OrderDtoRecord>(_autoMapperProvider)).ToList();

	[Benchmark(Description = "IReturn+Mapster: Record Nested x100")]
	[BenchmarkCategory("NestedRecord")]
	public List<IReturn<OrderDtoRecord>> IReturn_Mapster_NestedRecord() =>
		_orderRecords.Select(s => Result.Ok(s).Map<OrderRecord, OrderDtoRecord>(_mapsterProvider)).ToList();

	// ================================================================
	// 6. NESTED CLASS — Flatten (inner object → flat properties)
	// ================================================================

	[Benchmark(Description = "Manual: Class Nested x100")]
	[BenchmarkCategory("NestedClass")]
	public List<OrderDtoClass> Manual_NestedClass() =>
		_orderClasses.Select(ManualOrderClass).ToList();

	[Benchmark(Description = "AutoMapper: Class Nested x100")]
	[BenchmarkCategory("NestedClass")]
	public List<OrderDtoClass> AutoMapper_NestedClass() =>
		_autoMapper.Map<List<OrderDtoClass>>(_orderClasses);

	[Benchmark(Description = "Mapster: Class Nested x100")]
	[BenchmarkCategory("NestedClass")]
	public List<OrderDtoClass> Mapster_NestedClass() =>
		_orderClasses.Select(s => s.Adapt<OrderDtoClass>()).ToList();

	[Benchmark(Description = "IReturn+ReturnMapper: Class Nested x100")]
	[BenchmarkCategory("NestedClass")]
	public List<IReturn<OrderDtoClass>> IReturn_ReturnMapper_NestedClass() =>
		_orderClasses.Select(s => Result.Ok(s).Map<OrderClass, OrderDtoClass>(_returnMapper)).ToList();

	[Benchmark(Description = "IReturn+AutoMapper: Class Nested x100")]
	[BenchmarkCategory("NestedClass")]
	public List<IReturn<OrderDtoClass>> IReturn_AutoMapper_NestedClass() =>
		_orderClasses.Select(s => Result.Ok(s).Map<OrderClass, OrderDtoClass>(_autoMapperProvider)).ToList();

	[Benchmark(Description = "IReturn+Mapster: Class Nested x100")]
	[BenchmarkCategory("NestedClass")]
	public List<IReturn<OrderDtoClass>> IReturn_Mapster_NestedClass() =>
		_orderClasses.Select(s => Result.Ok(s).Map<OrderClass, OrderDtoClass>(_mapsterProvider)).ToList();

	// ================================================================
	// CONFIG
	// ================================================================

	public class BenchmarkConfig : ManualConfig
	{
		public BenchmarkConfig()
		{
			AddJob(Job.ShortRun
				.WithWarmupCount(3)
				.WithIterationCount(10));

			AddExporter(MarkdownExporter.GitHub);
			AddExporter(CsvExporter.Default);
			AddExporter(HtmlExporter.Default);
			AddColumn(StatisticColumn.P95);
			AddColumn(StatisticColumn.StdDev);

			WithOption(ConfigOptions.JoinSummary, true);
			WithOption(ConfigOptions.DisableOptimizationsValidator, true);
		}
	}
}
