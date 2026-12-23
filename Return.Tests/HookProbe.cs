using Return.Abstract;
using Return.Hooks;

namespace Return.Tests;

/// <summary>
/// Hook'a düşen sonuçları, bildirim anındaki alan değerleriyle birlikte toplar.
/// Nesneyi saklayıp sonra okumak "alan bildirimden sonra atandı" hatasını gizler.
/// </summary>
internal sealed class HookProbe : IDisposable
{
	internal sealed record Seen(Type Type, Severity Severity, string? Message, int? ErrorCode, string? TraceId);

	private readonly Action<IReturn>? _previous = ReturnHooks.OnCreated;

	public List<Seen> Items { get; } = new();

	public HookProbe() =>
		ReturnHooks.OnCreated = r => Items.Add(new Seen(r.GetType(), r.Severity, r.Message, r.ErrorCode, r.Context?.TraceId));

	public void Dispose() => ReturnHooks.OnCreated = _previous;
}
