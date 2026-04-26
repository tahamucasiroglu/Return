using Return.Abstract;
using Return.Factory;
using Return.Map.Configuration;
using Return.Map.Extensions;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

public record SourceUser(string FirstName, string LastName, int Age, string Email);
public record DestUser(string FullName, int Age, string Role, string InternalId);

public record SimpleSource(string Name, int Value);
public record SimpleDest(string Name, int Value);

public record TypeSource(int Number, string Text);
public record TypeDest(long Number, string Text);

public class ReturnMapperTests
{
	private readonly ReturnMapper _mapper = new();

	[Fact]
	public void ConventionBased_SameProperties_ShouldMap()
	{
		var source = new SimpleSource("test", 42);
		var result = _mapper.Map<SimpleSource, SimpleDest>(source);

		Assert.Equal("test", result.Name);
		Assert.Equal(42, result.Value);
	}

	[Fact]
	public void ConventionBased_NullSource_ShouldReturnDefault()
	{
		var result = _mapper.Map<SimpleSource, SimpleDest>(null!);
		Assert.Null(result);
	}

	[Fact]
	public void CustomExpression_Map_ShouldTransform()
	{
		var config = new MapperConfiguration();
		config.For<SourceUser, DestUser>(m => m
			.Map(dest => dest.FullName, src => src.FirstName + " " + src.LastName));

		var mapper = new ReturnMapper(config);
		var source = new SourceUser("Taha", "Mucasiroglu", 30, "taha@test.com");
		var result = mapper.Map<SourceUser, DestUser>(source);

		Assert.Equal("Taha Mucasiroglu", result.FullName);
	}

	[Fact]
	public void DefaultValue_ShouldAssignConstant()
	{
		var config = new MapperConfiguration();
		config.For<SourceUser, DestUser>(m => m
			.Default(dest => dest.Role, "Admin"));

		var mapper = new ReturnMapper(config);
		var source = new SourceUser("Taha", "M", 30, "taha@test.com");
		var result = mapper.Map<SourceUser, DestUser>(source);

		Assert.Equal("Admin", result.Role);
	}

	[Fact]
	public void Ignore_ShouldSkipProperty()
	{
		var config = new MapperConfiguration();
		config.For<SourceUser, DestUser>(m => m
			.Ignore(dest => dest.InternalId));

		var mapper = new ReturnMapper(config);
		var source = new SourceUser("Taha", "M", 30, "taha@test.com");
		var result = mapper.Map<SourceUser, DestUser>(source);

		Assert.Null(result.InternalId);
	}

	[Fact]
	public void CombinedRules_AllThree_ShouldWork()
	{
		var config = new MapperConfiguration();
		config.For<SourceUser, DestUser>(m => m
			.Map(dest => dest.FullName, src => src.FirstName + " " + src.LastName)
			.Default(dest => dest.Role, "User")
			.Ignore(dest => dest.InternalId));

		var mapper = new ReturnMapper(config);
		var source = new SourceUser("Taha", "Mucasiroglu", 30, "taha@test.com");
		var result = mapper.Map<SourceUser, DestUser>(source);

		Assert.Equal("Taha Mucasiroglu", result.FullName);
		Assert.Equal(30, result.Age);
		Assert.Equal("User", result.Role);
		Assert.Null(result.InternalId);
	}

	[Fact]
	public void IncompatibleTypes_ShouldUseDefault()
	{
		var source = new TypeSource(42, "hello");
		var result = _mapper.Map<TypeSource, TypeDest>(source);

		Assert.Equal(0L, result.Number);
		Assert.Equal("hello", result.Text);
	}

	[Fact]
	public void MapperCache_ShouldReturnSameDelegate()
	{
		MapperCache.Clear();

		var func1 = MapperCache.GetOrCompile(() =>
			ExpressionMapperBuilder.Build<SimpleSource, SimpleDest>());

		var func2 = MapperCache.GetOrCompile(() =>
			ExpressionMapperBuilder.Build<SimpleSource, SimpleDest>());

		Assert.Same(func1, func2);
	}

	[Fact]
	public void MapperCache_Clear_ShouldReset()
	{
		var func1 = MapperCache.GetOrCompile(() =>
			ExpressionMapperBuilder.Build<SimpleSource, SimpleDest>());

		MapperCache.Clear();

		var func2 = MapperCache.GetOrCompile(() =>
			ExpressionMapperBuilder.Build<SimpleSource, SimpleDest>());

		Assert.NotSame(func1, func2);
	}
}

public class ReturnMappingExtensionsTests
{
	[Fact]
	public void Map_OnSuccessResult_ShouldMapData()
	{
		var user = new SimpleSource("Taha", 30);
		var result = Result.Ok(user);
		var mapped = result.Map<SimpleSource, SimpleDest>();

		Assert.True(mapped.Status);
		Assert.Equal("Taha", mapped.Data!.Name);
		Assert.Equal(30, mapped.Data.Value);
	}

	[Fact]
	public void Map_OnErrorResult_ShouldPreserveError()
	{
		var result = Result.Fail<SimpleSource>("not found");
		var mapped = result.Map<SimpleSource, SimpleDest>();

		Assert.False(mapped.Status);
		Assert.Equal("not found", mapped.Message);
		Assert.Null(mapped.Data);
	}

	[Fact]
	public void Map_OnNullData_ShouldReturnError()
	{
		var result = Result.Ok<SimpleSource>(null!);
		var mapped = result.Map<SimpleSource, SimpleDest>();

		Assert.False(mapped.Status);
		Assert.Null(mapped.Data);
	}

	[Fact]
	public void Map_WithCustomMapper_ShouldUseProvidedMapper()
	{
		var config = new MapperConfiguration();
		config.For<SourceUser, DestUser>(m => m
			.Map(dest => dest.FullName, src => src.FirstName + " " + src.LastName)
			.Default(dest => dest.Role, "Admin")
			.Ignore(dest => dest.InternalId));

		var customMapper = new ReturnMapper(config);
		var user = new SourceUser("Taha", "M", 30, "taha@test.com");
		var result = Result.Ok(user);

		var mapped = result.Map<SourceUser, DestUser>(customMapper);

		Assert.True(mapped.Status);
		Assert.Equal("Taha M", mapped.Data!.FullName);
		Assert.Equal("Admin", mapped.Data.Role);
		Assert.Null(mapped.Data.InternalId);
	}

	[Fact]
	public void Map_WithCustomMapper_OnError_ShouldPreserveError()
	{
		var customMapper = new ReturnMapper();
		var result = Result.Fail<SourceUser>("error");

		var mapped = result.Map<SourceUser, DestUser>(customMapper);

		Assert.False(mapped.Status);
		Assert.Equal("error", mapped.Message);
	}

	[Fact]
	public void Configure_StaticMapper_ShouldBeUsed()
	{
		var config = new MapperConfiguration();
		config.For<SourceUser, DestUser>(m => m
			.Map(dest => dest.FullName, src => src.FirstName.ToUpper()));

		ReturnMappingExtensions.Configure(new ReturnMapper(config));

		var user = new SourceUser("taha", "m", 30, "t@t.com");
		var result = Result.Ok(user);
		var mapped = result.Map<SourceUser, DestUser>();

		Assert.True(mapped.Status);
		Assert.Equal("TAHA", mapped.Data!.FullName);

		ReturnMappingExtensions.Configure(new ReturnMapper());
	}

	[Fact]
	public void Map_WithMessage_ShouldPreserveMessage()
	{
		var user = new SimpleSource("test", 1);
		var result = Result.Ok(user, "success message");
		var mapped = result.Map<SimpleSource, SimpleDest>();

		Assert.True(mapped.Status);
		Assert.Equal("success message", mapped.Message);
		Assert.Equal("test", mapped.Data!.Name);
	}
}
