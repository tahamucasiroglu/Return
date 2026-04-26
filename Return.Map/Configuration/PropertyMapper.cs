using System;
using System.Collections.Generic;
using System.Linq.Expressions;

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
		var destName = GetPropertyName(destProp);
		Rules.Add(new PropertyMappingRule(destName, typeof(TMember), srcExpr));
		return this;
	}

	/// <summary>
	/// [TR] Hedef property icin varsayilan deger atar.
	/// <para></para>
	/// [EN] Sets default value for destination property.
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
	/// [TR] Hedef property yi mapping disinda birakir.
	/// <para></para>
	/// [EN] Ignores destination property during mapping.
	/// </summary>
	public PropertyMapper<TSource, TDestination> Ignore<TMember>(
		Expression<Func<TDestination, TMember>> destProp)
	{
		var destName = GetPropertyName(destProp);
		Rules.Add(new PropertyMappingRule(destName, typeof(TMember), IsIgnored: true));
		return this;
	}

	private static string GetPropertyName<TObj, TProp>(Expression<Func<TObj, TProp>> expr)
	{
		return expr.Body is MemberExpression me
			? me.Member.Name
			: throw new ArgumentException("Expression must be a simple property access.");
	}
}
