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
	/// [TR] TSource - TDestination icin derlenmis mapper delegate olusturur.
	/// <para></para>
	/// [EN] Builds compiled mapper delegate for TSource to TDestination.
	/// </summary>
	public static Func<TSource, TDestination> Build<TSource, TDestination>(
		MapperConfiguration? configuration = null)
	{
		var sourceType = typeof(TSource);
		var destType = typeof(TDestination);

		var sourceParam = Expression.Parameter(sourceType, "src");

		var destProps = destType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(p => p.CanWrite)
			.ToList();

		var sourceProps = sourceType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(p => p.CanRead)
			.ToDictionary(p => p.Name, p => p);

		PropertyMapper<TSource, TDestination>? propertyMapper = null;
		configuration?.TryGetPropertyMapper(out propertyMapper);

		var bindings = new List<MemberBinding>();

		foreach (var destProp in destProps)
		{
			var userRule = propertyMapper?.Rules.Find(
				r => r.DestinationPropertyName == destProp.Name);

			if (userRule?.IsIgnored == true)
				continue;

			if (userRule?.CustomExpression is LambdaExpression customLambda)
			{
				var body = ParameterReplacer.Replace(
					customLambda.Body, customLambda.Parameters[0], sourceParam);
				bindings.Add(Expression.Bind(destProp, body));
				continue;
			}

			if (userRule is { CustomExpression: null, DefaultValue: not null })
			{
				bindings.Add(Expression.Bind(destProp,
					Expression.Constant(userRule.DefaultValue, destProp.PropertyType)));
				continue;
			}

			if (sourceProps.TryGetValue(destProp.Name, out var sourceProp))
			{
				if (IsAssignable(sourceProp.PropertyType, destProp.PropertyType))
				{
					bindings.Add(Expression.Bind(destProp, Expression.Property(sourceParam, sourceProp)));
				}
				else
				{
					bindings.Add(Expression.Bind(destProp, Expression.Default(destProp.PropertyType)));
				}
			}
			else
			{
				bindings.Add(Expression.Bind(destProp, Expression.Default(destProp.PropertyType)));
			}
		}

		var parameterlessCtor = destType.GetConstructor(Type.EmptyTypes);
		Expression newExpr;

		if (parameterlessCtor is not null)
		{
			newExpr = Expression.MemberInit(Expression.New(parameterlessCtor), bindings);
		}
		else
		{
			var ctor = destType.GetConstructors().FirstOrDefault()
				?? throw new InvalidOperationException(
					$"Type {destType.Name} has no public constructor.");

			var ctorParams = ctor.GetParameters();
			var ctorArgs = new Expression[ctorParams.Length];

			for (var i = 0; i < ctorParams.Length; i++)
			{
				var param = ctorParams[i];
				var matchingBinding = bindings.FindIndex(
					b => b is MemberAssignment ma &&
					     string.Equals(((PropertyInfo)ma.Member).Name, param.Name,
						     StringComparison.OrdinalIgnoreCase));

				if (matchingBinding >= 0)
				{
					ctorArgs[i] = ((MemberAssignment)bindings[matchingBinding]).Expression;
					bindings.RemoveAt(matchingBinding);
				}
				else
				{
					ctorArgs[i] = Expression.Default(param.ParameterType);
				}
			}

			newExpr = Expression.MemberInit(Expression.New(ctor, ctorArgs), bindings);
		}

		var lambda = Expression.Lambda<Func<TSource, TDestination>>(newExpr, sourceParam);

		return lambda.Compile();
	}

	private static bool IsAssignable(Type source, Type dest)
	{
		if (dest.IsAssignableFrom(source))
			return true;
		var nullableUnderlying = Nullable.GetUnderlyingType(dest);
		if (nullableUnderlying is not null && nullableUnderlying == source)
			return true;
		return false;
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
