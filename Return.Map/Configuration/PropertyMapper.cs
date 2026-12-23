using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Return.Map.Configuration;

/// <summary>
/// [TR] Tek bir property eslestirme kuralini tutan record.
/// <para></para>
/// [EN] Record holding a single property mapping rule.
/// </summary>
public sealed record PropertyMappingRule(
	string DestinationPropertyName,
	Type PropertyType,
	Expression? CustomExpression = null,
	object? DefaultValue = null,
	bool IsIgnored = false);

/// <summary>
/// [TR] TSource - TDestination icin fluent kural olusturucu.
/// <para></para>
/// [EN] Fluent rule builder for TSource to TDestination mapping.
/// </summary>
public sealed class PropertyMapper<TSource, TDestination>
{
	internal List<PropertyMappingRule> Rules { get; } = new();

	/// <summary>
	/// [TR] Hedef property yi ozel bir ifadeyle eslestirir.
	/// <para></para>
	/// [EN] Maps destination property with a custom expression.
	/// </summary>
	public PropertyMapper<TSource, TDestination> Map<TMember>(
		Expression<Func<TDestination, TMember>> destProp,
		Expression<Func<TSource, TMember>> srcExpr)
	{
		if (srcExpr is null)
			throw new ArgumentNullException(nameof(srcExpr));

		var destName = GetPropertyName(destProp);
		Rules.Add(new PropertyMappingRule(destName, typeof(TMember), srcExpr));
		return this;
	}

	/// <summary>
	/// [TR] Hedef property'ye sabit değer atar; null da verilebilir. Nesne bütün sonuçlarda paylaşılır,
	/// liste gibi değiştirilebilir bir varsayılan için Map(d => d.Tags, s => new List&lt;string&gt;()) kullanın.
	/// <para></para>
	/// [EN] Sets a constant value for destination property; null is allowed. The object is shared by all results,
	/// so for a mutable default such as a list use Map(d => d.Tags, s => new List&lt;string&gt;()).
	/// </summary>
	public PropertyMapper<TSource, TDestination> Default<TMember>(
		Expression<Func<TDestination, TMember>> destProp,
		TMember value)
	{
		var destName = GetPropertyName(destProp);
		Rules.Add(new PropertyMappingRule(destName, typeof(TMember), null, value));
		return this;
	}

	/// <summary>
	/// [TR] Hedef property'yi eşleme dışında bırakır; hedefin kendi başlangıç değeri kalır. Aynı For içindeki diğer kurallara üstündür.
	/// <para></para>
	/// [EN] Ignores destination property during mapping, so it keeps its own initial value. Wins over the other rules in the same For.
	/// </summary>
	public PropertyMapper<TSource, TDestination> Ignore<TMember>(
		Expression<Func<TDestination, TMember>> destProp)
	{
		var destName = GetPropertyName(destProp);
		Rules.Add(new PropertyMappingRule(destName, typeof(TMember), IsIgnored: true));
		return this;
	}

	// d => d.Address.City kabul edilirse kural üst düzeydeki City'ye uygulanır ya da sessizce kaybolur.
	private static string GetPropertyName<TObj, TProp>(Expression<Func<TObj, TProp>> expr)
	{
		return expr.Body is MemberExpression { Member: PropertyInfo property } member
			&& StripConvert(member.Expression) is ParameterExpression
				? property.Name
				: throw new ArgumentException($"Expression must be a direct property access such as d => d.Name. Given: {expr}");
	}

	private static Expression? StripConvert(Expression? expression)
	{
		while (expression is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.TypeAs } unary)
			expression = unary.Operand;
		return expression;
	}
}
