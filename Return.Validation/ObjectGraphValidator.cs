using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Return.Validation;

/// <summary>
/// [TR] Data Annotations kurallarini ic ice nesneler, koleksiyonlar ve record kurucu parametreleri icin de uygular.
/// <para></para>
/// [EN] Applies Data Annotations to nested objects, collections and record constructor parameters as well.
/// </summary>
internal sealed class ObjectGraphValidator
{
	// System.Text.Json'in okuyabildigi en derin nesne; asilirsa yigin tasmasi yerine istisna verilir.
	private const int MaxDepth = 64;

	private readonly HashSet<object> _visited = new(ReferenceEqualityComparer.Instance);
	private readonly List<string> _errors = new();

	private ObjectGraphValidator()
	{
	}

	/// <summary>"yol: ileti" bicimindeki hatalari dondurur.</summary>
	public static IReadOnlyCollection<string> Validate(object root)
	{
		var validator = new ObjectGraphValidator();
		validator.Visit(root, string.Empty, 0);
		return validator._errors;
	}

	private void Visit(object? value, string path, int depth)
	{
		if (value is null || IsLeaf(value.GetType()) || !_visited.Add(value))
			return;

		if (depth > MaxDepth)
			throw new InvalidOperationException($"Validation exceeded the maximum depth of {MaxDepth} at '{path}'.");

		switch (value)
		{
			case IDictionary dictionary:
				foreach (DictionaryEntry entry in dictionary)
					Visit(entry.Value, $"{path}[{entry.Key}]", depth + 1);
				break;

			case IEnumerable items:
				var index = 0;
				foreach (var item in items)
					Visit(item, $"{path}[{index++}]", depth + 1);
				break;

			default:
				VisitObject(value, path, depth);
				break;
		}
	}

	private void VisitObject(object value, string path, int depth)
	{
		var properties = value.GetType()
			.GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(p => p.GetMethod is { IsPublic: true } && p.GetIndexParameters().Length == 0)
			.ToList();

		var results = new List<ValidationResult>();
		ValidateConstructorParameters(value, properties, results);
		Validator.TryValidateObject(value, new ValidationContext(value), results, validateAllProperties: true);
		foreach (var result in results)
			AddError(path, result);

		foreach (var property in properties)
		{
			if (!IsLeaf(property.PropertyType))
				Visit(property.GetValue(value), Join(path, property.Name), depth + 1);
		}
	}

	// Konumsal record'da [Required] string Name yazimi attribute'u ozellige degil kurucu parametresine koyar.
	private static void ValidateConstructorParameters(object value, List<PropertyInfo> properties, List<ValidationResult> results)
	{
		var members = value.GetType().GetConstructors()
			.Select(c => c.GetParameters().Select(p => (Parameter: p, Property: FindProperty(p))).ToList())
			.Where(list => list.TrueForAll(m => m.Property is not null))
			.OrderByDescending(list => list.Count)
			.FirstOrDefault();
		if (members is null)
			return;

		foreach (var (parameter, property) in members)
		{
			var attributes = parameter.GetCustomAttributes<ValidationAttribute>().ToList();
			if (attributes.Count > 0)
				Validator.TryValidateValue(property!.GetValue(value)!, new ValidationContext(value) { MemberName = property.Name }, results, attributes);
		}

		PropertyInfo? FindProperty(ParameterInfo parameter) =>
			properties.Find(p => p.Name == parameter.Name && p.PropertyType == parameter.ParameterType);
	}

	private void AddError(string path, ValidationResult result)
	{
		var member = Join(path, string.Join(", ", result.MemberNames));
		var message = string.IsNullOrEmpty(result.ErrorMessage) ? ValidationFailure.DefaultMessage : result.ErrorMessage;
		_errors.Add(member.Length == 0 ? message : $"{member}: {message}");
	}

	private static string Join(string path, string member) =>
		path.Length == 0 ? member : member.Length == 0 ? path : $"{path}.{member}";

	// Kendisi ve ogeleri dogrulama attribute'u tasiyamayan tipler; ozellikle byte[] gibi buyuk diziler gezilmez.
	private static bool IsLeaf(Type type)
	{
		type = Nullable.GetUnderlyingType(type) ?? type;
		if (type == typeof(object))
			return false;
		if (type == typeof(string) || type.IsPrimitive || type.IsEnum)
			return true;
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
			return IsLeaf(type.GenericTypeArguments[1]);
		if (typeof(IEnumerable).IsAssignableFrom(type))
			return GetElementType(type) is { } element && element != type && IsLeaf(element);

		return type.Namespace is { } name && (IsIn(name, "System") || IsIn(name, "Microsoft"));
	}

	private static bool IsIn(string name, string root) =>
		name == root || name.StartsWith(root + ".", StringComparison.Ordinal);

	private static Type? GetElementType(Type type) => type.GetInterfaces().Append(type)
		.FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>))
		?.GenericTypeArguments[0];
}
