using Return.Abstract;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Return.Hooks;
using Return.Models;
using Xunit;

namespace Return.Tests;

public class ReturnHooksTests : IDisposable
{
	public void Dispose()
	{
		ReturnHooks.OnCreated = null;
		ReturnHooks.OnHookError = null;
	}

	[Fact]
	public void Hook_Exception_Goes_To_OnHookError()
	{
		var thrown = new InvalidOperationException("hook");
		(Exception Error, IReturn Result)? seen = null;
		ReturnHooks.OnCreated = _ => throw thrown;
		ReturnHooks.OnHookError = (ex, r) => { seen = (ex, r); throw new Exception("bildirim de patladı"); };

		var result = Result.Fail("x");

		Assert.Same(thrown, seen?.Error);
		Assert.Same(result, seen?.Result);
	}

	[Fact]
	public void Throwing_Hook_Does_Not_Break_Result_Creation()
	{
		ReturnHooks.OnCreated = _ => throw new InvalidOperationException("hook");

		Assert.Equal("x", Result.Fail("x").Message);
		Assert.Equal(5, Result.Ok(5).Data);
	}

	[Fact]
	public async Task Throwing_Hook_Does_Not_Hide_The_Original_Exception_In_Try()
	{
		ReturnHooks.OnCreated = _ => throw new InvalidOperationException("hook");

		Assert.Equal("asıl", Result.Try(() => throw new Exception("asıl")).Message);
		Assert.Equal("asıl", (await Result.TryAsync(() => throw new Exception("asıl"))).Message);
	}

	[Fact]
	public void Throwing_Subscriber_Does_Not_Stop_The_Others()
	{
		var seen = 0;
		ReturnHooks.OnCreated = _ => throw new InvalidOperationException("hook");
		ReturnHooks.OnCreated += _ => seen++;

		Result.Fail("x");

		Assert.Equal(1, seen);
	}

	[Fact]
	public void Creating_A_Result_Inside_The_Hook_Does_Not_Recurse()
	{
		// 50 sınırı, koruma yokken test sürecini StackOverflow ile düşürmemek için.
		var calls = 0;
		ReturnHooks.OnCreated = _ => { if (++calls < 50) Result.Ok(); };

		Result.Fail("x");
		Assert.Equal(1, calls);

		Result.Fail("y");
		Assert.Equal(2, calls);
	}

	[Fact]
	public void Recursion_Guard_Is_Released_After_The_Hook_Throws()
	{
		var calls = 0;
		ReturnHooks.OnCreated = _ => { calls++; throw new InvalidOperationException("hook"); };

		Result.Fail("x");
		Result.Fail("y");

		Assert.Equal(2, calls);
	}

	[Fact]
	public void Assigned_Hook_Is_Readable_And_Removable()
	{
		Action<IReturn> handler = _ => { };

		ReturnHooks.OnCreated = handler;
		Assert.Same(handler, ReturnHooks.OnCreated);

		ReturnHooks.OnCreated -= handler;
		Assert.Null(ReturnHooks.OnCreated);
	}

	// ---- NullData tipleri: taban kurucu zaten bildiriyor, türetilmiş kurucu bir daha bildiriyordu. ----

	[Fact]
	public void NullData_Types_Are_Reported_Once()
	{
		using var probe = new HookProbe();

		_ = new NullDataError<string>("tekil");
		_ = new NullDataSuccess<string>("tekil");

		Assert.Equal(new[] { Severity.Error, Severity.Warning }, probe.Items.Select(i => i.Severity));
	}

	[Fact]
	public void NullDataError_Keeps_Code_And_Context_Of_Source()
	{
		using var probe = new HookProbe();
		var source = Result.Fail(ReturnErrorCode.NotFound).WithTraceId("t1");
		probe.Items.Clear();

		var result = new NullDataError<string>(source);

		Assert.Equal((1001, "t1", source.Message), (result.ErrorCode, result.GetTraceId(), result.Message));
		Assert.Equal((1001, "t1"), (Assert.Single(probe.Items).ErrorCode, probe.Items[0].TraceId));
	}
}
