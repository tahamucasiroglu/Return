using Microsoft.Extensions.DependencyInjection;
using Return.Factory;
using Return.Map.Abstract;
using Return.Map.Configuration;
using Return.Map.DependencyInjection;
using Return.Map.Extensions;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

public class ReturnMapperServiceTests : IDisposable
{
	private static readonly SourceUser User = new("Taha", "M", 30, "taha@test.com");

	public void Dispose() => StaticMapper.Reset();

	// Kendini çözen kayıt istisna atmaz, sonsuza dek bekler; bu yüzden süre sınırı var.
	private static Task<IReturnMapper> Resolve(IServiceProvider provider) =>
		Task.Run(() => provider.GetRequiredService<IReturnMapper>()).WaitAsync(TimeSpan.FromSeconds(5));

	private static void MapFullName(MapperConfiguration configuration) =>
		configuration.For<SourceUser, DestUser>(m => m.Map(d => d.FullName, s => s.FirstName + " " + s.LastName));

	[Fact]
	public async Task AddReturnMapper_Default_ShouldResolveSingleInstance()
	{
		var services = new ServiceCollection().AddReturnMapper();
		using var provider = services.BuildServiceProvider();

		var mapper = await Resolve(provider);

		Assert.IsType<ReturnMapper>(mapper);
		Assert.Same(mapper, await Resolve(provider));
		Assert.Single(services, d => d.ServiceType == typeof(IReturnMapper));
	}

	[Fact]
	public async Task AddReturnMapper_WithConfiguration_ShouldResolveConfiguredMapper()
	{
		using var provider = new ServiceCollection().AddReturnMapper(MapFullName).BuildServiceProvider();

		var mapper = await Resolve(provider);

		Assert.Equal("Taha M", mapper.Map<SourceUser, DestUser>(User).FullName);
	}

	[Fact]
	public async Task AddReturnMapper_CustomType_ShouldResolveWithItsDependencies()
	{
		using var provider = new ServiceCollection()
			.AddSingleton(new CallCounter())
			.AddReturnMapper<CountingMapper>()
			.BuildServiceProvider();

		Assert.IsType<CountingMapper>(await Resolve(provider));
	}

	[Fact]
	public void UseReturnMapper_ShouldMakeResultMapUseTheRegisteredMapper()
	{
		var counter = new CallCounter();
		using var provider = new ServiceCollection()
			.AddSingleton(counter)
			.AddReturnMapper<CountingMapper>()
			.BuildServiceProvider();

		provider.UseReturnMapper();
		Result.Ok(User).Map<SourceUser, DestUser>();

		Assert.Equal(1, counter.Count);
	}

	[Fact]
	public void AddReturnMapper_WithConfiguration_ShouldApplyToResultMapWithoutResolving()
	{
		new ServiceCollection().AddReturnMapper(MapFullName);

		var mapped = Result.Ok(User).Map<SourceUser, DestUser>();

		Assert.Equal("Taha M", mapped.Data!.FullName);
	}

	[Fact]
	public async Task AddReturnMapper_Default_ShouldNotReplaceAlreadyConfiguredMapper()
	{
		var configuration = new MapperConfiguration();
		MapFullName(configuration);
		ReturnMappingExtensions.Configure(new ReturnMapper(configuration));

		using var provider = new ServiceCollection().AddReturnMapper().BuildServiceProvider();
		await Resolve(provider);

		Assert.Equal("Taha M", Result.Ok(User).Map<SourceUser, DestUser>().Data!.FullName);
	}

	[Fact]
	public void Map_WithoutConfiguredMapper_ShouldNotAllocateAMapperPerCall()
	{
		StaticMapper.Reset();
		var result = Result.Ok(new SimpleSource("a", 1));
		result.Map<SimpleSource, SimpleDest>();

		var before = GC.GetAllocatedBytesForCurrentThread();
		for (var i = 0; i < 1000; i++)
			result.Map<SimpleSource, SimpleDest>();
		var perCall = (GC.GetAllocatedBytesForCurrentThread() - before) / 1000;

		Assert.InRange(perCall, 0, 400);
	}
}

public sealed class CallCounter
{
	public int Count { get; set; }
}

public sealed class CountingMapper : IReturnMapper
{
	private readonly CallCounter _counter;
	private readonly ReturnMapper _inner = new();

	public CountingMapper(CallCounter counter) => _counter = counter;

	public TDestination Map<TSource, TDestination>(TSource source)
	{
		_counter.Count++;
		return _inner.Map<TSource, TDestination>(source);
	}
}
