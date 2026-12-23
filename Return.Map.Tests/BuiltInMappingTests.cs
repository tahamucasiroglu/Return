using Return.Map.Configuration;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

/// <summary>Yerleşik eşleyicinin yapılandırma olmadan üye üye ne yaptığını doğrular.</summary>
public class BuiltInMappingTests
{
	private readonly ReturnMapper _mapper = new();

	public enum Kind { A, B }

	public class Holder<T> { public T Value { get; set; } = default!; }
	public record Positional<T>(T Value);

	// ---------- Boş geçilebilir ve daha genel türler ----------

	private void AssertConverted<TFrom, TTo>(TFrom value)
	{
		var source = new Holder<TFrom> { Value = value };

		Assert.Equal<object>(value, _mapper.Map<Holder<TFrom>, Holder<TTo>>(source).Value);
		Assert.Equal<object>(value, _mapper.Map<Holder<TFrom>, Positional<TTo>>(source).Value);
	}

	[Fact] public void Int_ToNullableInt() => AssertConverted<int, int?>(42);
	[Fact] public void DateTime_ToNullableDateTime() => AssertConverted<DateTime, DateTime?>(new DateTime(2026, 1, 2));
	[Fact] public void Enum_ToNullableEnum() => AssertConverted<Kind, Kind?>(Kind.B);
	[Fact] public void Int_ToObject() => AssertConverted<int, object>(42);
	[Fact] public void String_ToObject() => AssertConverted<string, object>("a");

	// ---------- Başlangıç ve varsayılan değerler ----------

	public class AgeOnly { public int Age { get; set; } }
	public class WithInitializers
	{
		public int Age { get; set; }
		public string Status { get; set; } = "Active";
		public List<string> Tags { get; set; } = new();
	}
	public record Page(string Name, int Size = 20, Kind? Kind = BuiltInMappingTests.Kind.B, Kind Other = BuiltInMappingTests.Kind.B);
	public class LongWithInitializer { public long Value { get; set; } = 7; }

	[Fact]
	public void UnmatchedMember_ShouldKeepItsInitializer()
	{
		var first = _mapper.Map<AgeOnly, WithInitializers>(new AgeOnly { Age = 42 });
		var second = _mapper.Map<AgeOnly, WithInitializers>(new AgeOnly { Age = 42 });

		Assert.Equal(42, first.Age);
		Assert.Equal("Active", first.Status);
		Assert.NotNull(first.Tags);
		Assert.NotSame(first.Tags, second.Tags);
	}

	[Fact]
	public void IncompatibleMember_ShouldKeepItsInitializer() =>
		Assert.Equal(7, _mapper.Map<Holder<int>, LongWithInitializer>(new Holder<int> { Value = 42 }).Value);

	[Fact]
	public void UnmatchedConstructorParameter_ShouldUseItsDefaultValue()
	{
		var page = _mapper.Map<SimpleSource, Page>(new SimpleSource("a", 1));

		Assert.Equal(new Page("a", 20, Kind.B, Kind.B), page);
	}

	[Fact]
	public void MatchedConstructorParameter_ShouldUseTheSource() =>
		Assert.Equal(5, _mapper.Map<Page, Page>(new Page("a", 5)).Size);

	// ---------- Kurucuyla dolan sınıflar ----------

	public class ReadOnlyUser
	{
		public ReadOnlyUser(string name, int age) { Name = name; Age = age; }
		public string Name { get; }
		public int Age { get; }
	}
	public class NameAndAge { public string Name { get; set; } = ""; public int Age { get; set; } }
	public class TwoConstructors
	{
		public TwoConstructors(string name) => Name = name;
		public TwoConstructors(string name, int age) { Name = name; Age = age; }
		public string Name { get; }
		public int Age { get; }
	}

	[Fact]
	public void ReadOnlyProperties_ShouldBeFilledThroughTheConstructor()
	{
		var user = _mapper.Map<NameAndAge, ReadOnlyUser>(new NameAndAge { Name = "Taha", Age = 30 });

		Assert.Equal("Taha", user.Name);
		Assert.Equal(30, user.Age);
	}

	[Fact]
	public void ConstructorWithMostMatches_ShouldWin() =>
		Assert.Equal(30, _mapper.Map<NameAndAge, TwoConstructors>(new NameAndAge { Name = "Taha", Age = 30 }).Age);

	[Fact]
	public void ReadOnlyProperties_ShouldFollowRules()
	{
		var mapper = new ReturnMapper(new MapperConfiguration().For<NameAndAge, ReadOnlyUser>(m => m
			.Map(d => d.Name, s => s.Name.ToUpperInvariant())
			.Default(d => d.Age, 5)));
		var ignoring = new ReturnMapper(new MapperConfiguration().For<NameAndAge, ReadOnlyUser>(m => m.Ignore(d => d.Name)));
		var source = new NameAndAge { Name = "taha", Age = 30 };

		var ruled = mapper.Map<NameAndAge, ReadOnlyUser>(source);

		Assert.Equal("TAHA", ruled.Name);
		Assert.Equal(5, ruled.Age);
		Assert.Null(ignoring.Map<NameAndAge, ReadOnlyUser>(source).Name);
	}

	// ---------- Gizlenen özellik, indeksleyici, arayüz ----------

	public class HidingBase { public object? Data { get; set; } }
	public class Hiding : HidingBase { public new string? Data { get; set; } }
	public class DataDto { public string? Data { get; set; } }
	public class Indexed
	{
		public string Name { get; set; } = "";
		public int this[int i] { get => i; set { } }
		public int this[string s] { get => s.Length; set { } }
	}
	public interface IEntity { int Id { get; } }
	public interface IOther { int Id { get; } }
	public interface IUser : IEntity { string Name { get; } }
	public interface IDiamond : IEntity, IOther { string Name { get; } }
	public interface IRedeclares : IEntity { new string Id { get; } }
	public class Entity : IUser, IDiamond { public int Id { get; set; } public string Name { get; set; } = ""; }
	public class Redeclares : IRedeclares { int IEntity.Id => 1; public string Id => "alt"; }
	public class EntityDto { public int Id { get; set; } public string Name { get; set; } = ""; }

	[Fact]
	public void HiddenProperty_ShouldUseTheMostDerivedOne()
	{
		var source = new Hiding { Data = "a" };

		Assert.Equal("a", _mapper.Map<Hiding, DataDto>(source).Data);
		Assert.Equal("a", _mapper.Map<Hiding, Hiding>(source).Data);
	}

	[Fact]
	public void Indexers_ShouldBeSkipped()
	{
		Assert.Equal("a", _mapper.Map<Indexed, Indexed>(new Indexed { Name = "a" }).Name);
		Assert.Equal("a", _mapper.Map<EntityDto, Indexed>(new EntityDto { Name = "a" }).Name);
	}

	[Fact]
	public void InterfaceSource_ShouldReadInheritedProperties()
	{
		var entity = new Entity { Id = 5, Name = "a" };

		Assert.Equal(5, _mapper.Map<IUser, EntityDto>(entity).Id);
		Assert.Equal(5, _mapper.Map<IDiamond, EntityDto>(entity).Id);
		Assert.Equal("alt", _mapper.Map<IRedeclares, Positional2>(new Redeclares()).Id);
	}

	public record Positional2(string Id);

	// ---------- Struct hedefler ----------

	public struct PointDto { public int X { get; set; } public int Y { get; set; } }
	public readonly record struct PointRecord(int X, int Y);
	public class Counted { public int Count { get; set; } }
	public class Point { public int X { get; set; } public int Y { get; set; } }

	[Fact]
	public void Struct_ShouldBeMapped()
	{
		var source = new Point { X = 1, Y = 2 };

		Assert.Equal(new PointDto { X = 1, Y = 2 }, _mapper.Map<Point, PointDto>(source));
		Assert.Equal(new PointRecord(1, 2), _mapper.Map<Point, PointRecord>(source));
		Assert.Equal(default, _mapper.Map<AgeOnly, PointDto>(new AgeOnly()));
	}

	[Fact]
	public void SimpleValue_ToAnotherSimpleType_ShouldThrowInsteadOfReturningZero()
	{
		Assert.Throws<InvalidOperationException>(() => _mapper.Map<int, long>(5));
		Assert.Throws<InvalidOperationException>(() => _mapper.Map<int, decimal>(5));
		Assert.Throws<InvalidOperationException>(() => _mapper.Map<int, string>(5));
		// new string(char c, int count) kurucusu yalnız adı tuttuğu için seçilmemeli.
		Assert.Throws<InvalidOperationException>(() => _mapper.Map<Counted, string>(new Counted { Count = 3 }));
	}

	// ---------- Aynı tür ----------

	private void AssertSame<T>(T value) => Assert.Equal(value, _mapper.Map<T, T>(value));

	[Fact]
	public void SameSimpleType_ShouldReturnTheValue()
	{
		AssertSame("abc");
		AssertSame(5m);
		AssertSame(5);
		AssertSame(new DateTime(2026, 1, 2));
		AssertSame(Guid.NewGuid());
		AssertSame(Kind.B);
		Assert.Equal(5, _mapper.Map<int, int?>(5));
	}

	[Fact]
	public void SameClass_ShouldStillReturnACopy()
	{
		var source = new NameAndAge { Name = "a", Age = 1 };

		var copy = _mapper.Map<NameAndAge, NameAndAge>(source);

		Assert.NotSame(source, copy);
		Assert.Equal("a", copy.Name);
	}

	[Fact]
	public void SameStruct_ShouldStillFollowItsRules()
	{
		var mapper = new ReturnMapper(new MapperConfiguration().For<PointDto, PointDto>(m => m.Ignore(d => d.Y)));

		Assert.Equal(new PointDto { X = 1 }, mapper.Map<PointDto, PointDto>(new PointDto { X = 1, Y = 2 }));
	}

	// ---------- Koleksiyonlar ----------

	public class ListWithTotal : List<int> { public int Total { get; set; } }
	public class Paged : IEnumerable<int>
	{
		public int Total { get; set; }
		public IEnumerator<int> GetEnumerator() => Enumerable.Range(0, Total).GetEnumerator();
		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
	}

	private static readonly List<SimpleSource> Sources = new() { new("a", 1), new("b", 2), null! };

	private static void AssertItems(IEnumerable<SimpleDest> items) =>
		Assert.Equal(new SimpleDest[] { new("a", 1), new("b", 2), null! }, items);

	[Fact] public void List_ToList() => AssertItems(_mapper.Map<List<SimpleSource>, List<SimpleDest>>(Sources));
	[Fact] public void Array_ToArray() => AssertItems(_mapper.Map<SimpleSource[], SimpleDest[]>(Sources.ToArray()));
	[Fact] public void List_ToReadOnlyList() => AssertItems(_mapper.Map<List<SimpleSource>, IReadOnlyList<SimpleDest>>(Sources));
	[Fact] public void List_ToCollection() => AssertItems(_mapper.Map<List<SimpleSource>, ICollection<SimpleDest>>(Sources));
	[Fact] public void Enumerable_ToList() => AssertItems(_mapper.Map<IEnumerable<SimpleSource>, List<SimpleDest>>(Sources.Where(_ => true)));
	[Fact] public void HashSet_ToEnumerable() => Assert.Equal(new[] { 1, 2 }, _mapper.Map<HashSet<int>, IEnumerable<int>>(new HashSet<int> { 1, 2 }));

	[Fact]
	public void EmptyList_ShouldStayEmpty() =>
		Assert.Empty(_mapper.Map<List<SimpleSource>, List<SimpleDest>>(new List<SimpleSource>()));

	[Fact]
	public void List_ShouldApplyTheRulesOfItsItems()
	{
		var mapper = new ReturnMapper(new MapperConfiguration()
			.For<SimpleSource, SimpleDest>(m => m.Map(d => d.Name, s => s.Name + "!")));

		Assert.Equal("a!", mapper.Map<List<SimpleSource>, List<SimpleDest>>(Sources)[0].Name);
	}

	[Fact]
	public void UnsupportedCollection_ShouldThrowInsteadOfReturningEmpty()
	{
		Assert.Throws<NotSupportedException>(() =>
			_mapper.Map<Dictionary<string, int>, Dictionary<string, long>>(new() { ["a"] = 1 }));
		Assert.Throws<NotSupportedException>(() => _mapper.Map<List<int>, HashSet<int>>(new() { 1 }));
		Assert.Throws<NotSupportedException>(() => _mapper.Map<List<int>, ISet<int>>(new() { 1 }));
		Assert.Throws<NotSupportedException>(() => _mapper.Map<ListWithTotal, ListWithTotal>(new() { 1 }));
		Assert.Throws<NotSupportedException>(() => _mapper.Map<SimpleSource, List<SimpleDest>>(new("a", 1)));
	}

	[Fact]
	public void OwnClassThatIsEnumerable_ShouldStillBeMappedByItsProperties() =>
		Assert.Equal(9, _mapper.Map<Paged, Paged>(new Paged { Total = 9 }).Total);
}
