using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Return.Map.Configuration;

namespace Return.Map.Mapping;

/// <summary>
/// [TR] Expression tree kullanarak mapper delegate derler.
/// <para></para>
/// [EN] Compiles mapper delegates using expression trees.
/// </summary>
public static class ExpressionMapperBuilder
{
	/// <summary>
	/// [TR] TSource - TDestination için derlenmiş mapper delegate oluşturur. Üyeler ada göre eşlenir;
	/// kaynakta karşılığı bulunmayan ya da türü uyuşmayan üyeye dokunulmaz, hedefin kendi başlangıç değeri kalır.
	/// Dizi ve listelerde öğeler tek tek eşlenir.
	/// <para></para>
	/// [EN] Builds compiled mapper delegate for TSource to TDestination. Members are matched by name;
	/// a member with no counterpart or an incompatible type is left alone and keeps the destination's own initial value.
	/// Arrays and lists are mapped item by item.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// [TR] Hedef oluşturulamıyor ya da int -> long gibi iki basit tür arasında dönüşüm isteniyor.
	/// <para></para>
	/// [EN] The destination cannot be created, or a conversion between two simple types such as int -> long is requested.
	/// </exception>
	/// <exception cref="NotSupportedException">
	/// [TR] Hedef, Dictionary ve HashSet gibi desteklenmeyen bir koleksiyon.
	/// <para></para>
	/// [EN] The destination is an unsupported collection such as Dictionary or HashSet.
	/// </exception>
	public static Func<TSource, TDestination> Build<TSource, TDestination>(
		MapperConfiguration? configuration = null)
	{
		var sourceType = typeof(TSource);
		var destType = typeof(TDestination);

		if (configuration?.GetConverter(sourceType, destType) is { } converter)
			return (Func<TSource, TDestination>)converter;

		PropertyMapper<TSource, TDestination>? propertyMapper = null;
		configuration?.TryGetPropertyMapper(out propertyMapper);

		var source = Expression.Parameter(sourceType, "src");

		if (propertyMapper is null && (sourceType.IsValueType || sourceType == typeof(string))
			&& ConvertTo(source, destType) is { } sameValue)
			return Expression.Lambda<Func<TSource, TDestination>>(sameValue, source).Compile();

		if (CollectionMapping.TryBuild(sourceType, destType, (s, d) => Build(s, d, configuration)) is { } collection)
			return (Func<TSource, TDestination>)collection;

		if (CollectionMapping.IsUnsupported(destType))
			throw new NotSupportedException(
				$"Cannot map {sourceType} to the collection type {destType}. Only arrays, List<T> and its interfaces are supported; "
				+ "register your own conversion with MapperConfiguration.Use for others.");

		var body = BuildObject(source, destType, propertyMapper?.Rules ?? new List<PropertyMappingRule>(), configuration);
		return Expression.Lambda<Func<TSource, TDestination>>(body, source).Compile();
	}

	private static Delegate Build(Type source, Type destination, MapperConfiguration? configuration) =>
		(Delegate)typeof(ExpressionMapperBuilder)
			.GetMethod(nameof(Build), BindingFlags.Public | BindingFlags.Static)!
			.MakeGenericMethod(source, destination)
			.Invoke(null, BindingFlags.DoNotWrapExceptions, null, new object?[] { configuration }, null)!;

	private static Expression BuildObject(
		ParameterExpression source, Type destType, List<PropertyMappingRule> rules, MapperConfiguration? configuration)
	{
		var sourceProps = GetProperties(source.Type, p => p.CanRead);
		var destProps = GetProperties(destType, p => p.CanWrite);

		// Üyeye verilecek değer. null: karşılığı yok ya da Ignore edilmiş, hedefin kendi değeri kalır.
		Expression? Resolve(string name, Type type, StringComparison comparison)
		{
			var memberRules = rules.FindAll(r => string.Equals(r.DestinationPropertyName, name, comparison));
			if (memberRules.Count > 0)
				return memberRules.Exists(r => r.IsIgnored) ? null : GetRuleValue(memberRules[0], source, type);

			return FindSourceProperty(name, comparison) is { } sourceProp
				? ConvertMember(Expression.Property(source, sourceProp), type, configuration)
				: null;
		}

		PropertyInfo? FindSourceProperty(string name, StringComparison comparison) =>
			sourceProps.Find(p => p.Name == name) ?? sourceProps.Find(p => string.Equals(p.Name, name, comparison));

		var (creation, filled, missing) = BuildCreation(source.Type, destType, destProps.Count > 0, Resolve);

		var bindings = new List<MemberBinding>();
		foreach (var destProp in destProps)
		{
			if (filled.Contains(destProp.Name))
				continue;

			if (Resolve(destProp.Name, destProp.PropertyType, StringComparison.Ordinal) is { } value)
			{
				bindings.Add(Expression.Bind(destProp, value));
				missing.Remove(destProp.Name);
			}
			else
			{
				missing[destProp.Name] = destProp.PropertyType;
			}
		}

		if (configuration?.IsStrict == true)
			ThrowIfMissing();

		return Expression.MemberInit(creation, bindings);

		void ThrowIfMissing()
		{
			var members = missing
				.Where(m => !rules.Exists(r => string.Equals(r.DestinationPropertyName, m.Key, StringComparison.OrdinalIgnoreCase)))
				.Select(m => FindSourceProperty(m.Key, StringComparison.OrdinalIgnoreCase) is { } sourceProp
					? $"{m.Key} ({sourceProp.PropertyType} -> {m.Value})"
					: m.Key)
				.ToList();

			if (members.Count > 0)
				throw new InvalidOperationException(
					$"Strict mapping {source.Type} -> {destType} has members without a source: {string.Join(", ", members)}. "
					+ "Add a Map, Default or Ignore rule, or a converter with Use.");
		}
	}

	private static (NewExpression Creation, HashSet<string> Filled, Dictionary<string, Type> Missing) BuildCreation(
		Type sourceType, Type destType, bool hasWritableMember, Func<string, Type, StringComparison, Expression?> resolve)
	{
		var filled = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var missing = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

		if (destType.GetConstructor(Type.EmptyTypes) is { } parameterless)
			return (Expression.New(parameterless), filled, missing);

		// Kaynağı en çok kullanan kurucu; eşitlikte boşta kalan parametresi az olan, sonra ilk bildirilen.
		var best = destType.GetConstructors()
			.Select(ctor => (Ctor: ctor, Arguments: ctor.GetParameters()
				.Select(p => (Parameter: p, Value: ResolveParameter(p, resolve)))
				.ToArray()))
			.OrderByDescending(c => c.Arguments.Count(a => a.Value is not null))
			.ThenBy(c => c.Arguments.Length)
			.FirstOrDefault();

		var matches = best.Arguments?.Count(a => a.Value is not null) ?? 0;

		// Yazılabilir üyesi olmayan basit bir hedefe (long, decimal) hiçbir şey taşınamıyorsa sonuç sessizce 0 olurdu.
		// string'in kurucuları (char c, int count) ise ad eşleşmesiyle anlamsız metin üretir.
		if (destType == typeof(string) || (matches == 0 && !hasWritableMember && destType.IsValueType))
			throw new InvalidOperationException(
				$"Cannot map {sourceType} to {destType}. Register your own conversion with MapperConfiguration.Use.");

		if (best.Ctor is null)
		{
			// Kurucusu yazılmamış struct'ın örtük kurucusu yansımada görünmez.
			return destType.IsValueType
				? (Expression.New(destType), filled, missing)
				: throw new InvalidOperationException($"Type {destType.Name} has no public constructor.");
		}

		foreach (var argument in best.Arguments!)
		{
			if (argument.Value is not null)
				filled.Add(argument.Parameter.Name!);
			else if (argument.Parameter.Name is { } name)
				missing[name] = argument.Parameter.ParameterType;
		}

		return (Expression.New(best.Ctor, best.Arguments.Select(a => a.Value ?? GetDefault(a.Parameter))), filled, missing);
	}

	private static Expression? ResolveParameter(
		ParameterInfo parameter, Func<string, Type, StringComparison, Expression?> resolve)
	{
		if (parameter.Name is null)
			return null;

		// Kuralın türü özelliğe göredir; aynı adlı parametrenin türü farklıysa kural kurucuda kullanılamaz.
		var value = resolve(parameter.Name, parameter.ParameterType, StringComparison.OrdinalIgnoreCase);
		return value?.Type == parameter.ParameterType ? value : null;
	}

	// Boş geçilebilir enum parametresinde DefaultValue alttaki sayı olarak gelebilir, bu yüzden dönüştürülür.
	private static Expression GetDefault(ParameterInfo parameter) =>
		parameter.HasDefaultValue && parameter.DefaultValue is { } value
			? Expression.Convert(Expression.Constant(value), parameter.ParameterType)
			: Expression.Default(parameter.ParameterType);

	private static Expression GetRuleValue(PropertyMappingRule rule, ParameterExpression source, Type type)
	{
		var value = rule.CustomExpression is LambdaExpression custom
			? ParameterReplacer.Replace(custom.Body, custom.Parameters[0], source)
			: Expression.Constant(rule.DefaultValue, rule.PropertyType);

		return ConvertTo(value, type) ?? value;
	}

	// Türler doğrudan uyuşmuyorsa Use ile verilen dönüşüm; liste çiftinde öğelerin dönüşümü.
	private static Expression? ConvertMember(Expression value, Type type, MapperConfiguration? configuration)
	{
		if (ConvertTo(value, type) is { } direct)
			return direct;

		var converter = configuration?.GetConverter(value.Type, type)
			?? (configuration is null ? null : CollectionMapping.TryBuild(value.Type, type, configuration.GetConverter));
		if (converter is null)
			return null;

		return Expression.Call(
			typeof(ExpressionMapperBuilder), nameof(ConvertOrDefault), new[] { value.Type, type },
			Expression.Constant(converter, typeof(Func<,>).MakeGenericType(value.Type, type)), value);
	}

	private static TDestination ConvertOrDefault<TSource, TDestination>(Func<TSource, TDestination> converter, TSource source) =>
		source is null ? default! : converter(source);

	// int -> int? gibi çiftler atanabilir sayılır ama ifade ağacı dönüşümü kendiliğinden eklemez.
	private static Expression? ConvertTo(Expression value, Type type)
	{
		if (value.Type == type)
			return value;

		return type.IsAssignableFrom(value.Type) ? Expression.Convert(value, type) : null;
	}

	/// <summary>
	/// [TR] İndeksleyiciler dışındaki özellikler. Aynı adlılardan en türemiş türdeki alınır;
	/// arayüzlerde üst arayüzlerin üyeleri de katılır, yansıma onları kendiliğinden vermez.
	/// <para></para>
	/// [EN] Properties other than indexers. Of those sharing a name, the most derived one is taken;
	/// for interfaces the members of base interfaces are included, which reflection does not return by itself.
	/// </summary>
	private static List<PropertyInfo> GetProperties(Type type, Func<PropertyInfo, bool> filter)
	{
		var declaring = type.IsInterface ? type.GetInterfaces().Prepend(type) : new[] { type };

		return declaring
			.SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
			.Where(p => p.GetIndexParameters().Length == 0 && filter(p))
			.GroupBy(p => p.Name)
			.Select(g => g.Aggregate((a, b) => b.DeclaringType!.IsAssignableFrom(a.DeclaringType) ? a : b))
			.ToList();
	}

	private sealed class ParameterReplacer : ExpressionVisitor
	{
		private readonly ParameterExpression _oldParam;
		private readonly ParameterExpression _newParam;

		private ParameterReplacer(ParameterExpression oldParam, ParameterExpression newParam)
		{
			_oldParam = oldParam;
			_newParam = newParam;
		}

		public static Expression Replace(Expression body, ParameterExpression oldParam, ParameterExpression newParam)
			=> new ParameterReplacer(oldParam, newParam).Visit(body);

		protected override Expression VisitParameter(ParameterExpression node)
			=> node == _oldParam ? _newParam : node;
	}
}
