using System.Collections;
using System.Collections.Generic;

namespace Return.Logging;

/// <summary>
/// [TR] ILogger'a verilen adlandırılmış alanlar. ToString hazır metni döndürür; alanları tanımayan sağlayıcı onu yazar.
/// <para></para>
/// [EN] Named fields passed to ILogger. ToString returns the finished text for providers that do not read fields.
/// </summary>
internal sealed class LogValues : IReadOnlyList<KeyValuePair<string, object?>>
{
	private readonly string _text;
	private readonly KeyValuePair<string, object?>[] _values;

	public LogValues(string text, params (string Name, object? Value)[] values)
	{
		_text = text;
		_values = new KeyValuePair<string, object?>[values.Length];
		for (var i = 0; i < values.Length; i++)
			_values[i] = new(values[i].Name, values[i].Value);
	}

	public int Count => _values.Length;
	public KeyValuePair<string, object?> this[int index] => _values[index];
	public IEnumerator<KeyValuePair<string, object?>> GetEnumerator() => ((IEnumerable<KeyValuePair<string, object?>>)_values).GetEnumerator();
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	public override string ToString() => _text;
}
