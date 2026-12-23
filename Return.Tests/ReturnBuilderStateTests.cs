using Xunit;
using Return.Abstract;
using Return.Factory;
using Return.Localization;

namespace Return.Tests;

public class ReturnBuilderStateTests
{
	// WithStatus yalnız _status alanını yazıyordu; Build ise yalnız _severity'ye bakıyor.
	[Fact]
	public void WithStatus_False_Builds_Error()
	{
		Assert.Equal((false, Severity.Error), State(Result.Create().WithStatus(false).Build()));
		Assert.Equal((false, Severity.Error), State(Result.Create().WithData(1).WithStatus(false).Build()));
	}

	[Fact]
	public void WithStatus_True_After_Error_Builds_Success()
	{
		Assert.Equal((true, Severity.Success), State(Result.Create().WithError("x").WithStatus(true).Build()));
		Assert.Equal((true, Severity.Success), State(Result.Create().WithData(1).WithError("x").WithStatus(true).Build()));
	}

	[Fact]
	public void WithStatus_Keeps_Severity_When_Already_Consistent()
	{
		Assert.Equal((true, Severity.Warning), State(Result.Create().WithWarning().WithStatus(true).Build()));
		Assert.Equal((false, Severity.Critical), State(Result.Create().WithCritical().WithStatus(false).Build()));
	}

	[Theory]
	[InlineData(Severity.Success)]
	[InlineData(Severity.Warning)]
	[InlineData(Severity.Error)]
	[InlineData(Severity.Critical)]
	public void Generic_Build_Keeps_Exception(Severity severity)
	{
		var ex = new InvalidOperationException("asıl");

		var result = Result.Create().WithData(5).WithSeverity(severity).WithException(ex).Build();

		Assert.Same(ex, result.Exception);
		Assert.Equal(severity, result.Severity);
		Assert.Equal(5, result.Data);
	}

	[Theory]
	[InlineData(Severity.Warning)]
	[InlineData(Severity.Error)]
	[InlineData(Severity.Critical)]
	public void Generic_Build_Resolves_Message_From_ErrorCode(Severity severity)
	{
		ReturnLocalization.Language = ReturnLanguage.English;
		try
		{
			var builder = Result.Create().WithData("d").WithSeverity(severity).WithErrorCode(ReturnErrorCode.NotFound);
			Assert.Equal("Resource not found", builder.Build().Message);
			Assert.Equal("açık mesaj", builder.WithMessage("açık mesaj").Build().Message);
		}
		finally
		{
			ReturnLocalization.Language = ReturnLanguage.Auto;
		}
	}

	[Fact]
	public void Generic_Build_Success_Does_Not_Resolve_Message()
	{
		Assert.Null(Result.Create().WithData("d").WithSuccess().WithErrorCode(ReturnErrorCode.NotFound).Build().Message);
	}

	[Fact]
	public void Hook_Sees_ErrorCode_And_Context()
	{
		using var probe = new HookProbe();

		Result.Create().WithError("tekil").WithErrorCode(4001).WithTraceId("t1").Build();
		Result.Create().WithData(1).WithError("tekil").WithErrorCode(4001).WithTraceId("t2").Build();

		Assert.Equal(new int?[] { 4001, 4001 }, probe.Items.Select(i => i.ErrorCode));
		Assert.Equal(new[] { "t1", "t2" }, probe.Items.Select(i => i.TraceId));
	}

	[Theory]
	[InlineData(Severity.Success)]
	[InlineData(Severity.Warning)]
	[InlineData(Severity.Error)]
	[InlineData(Severity.Critical)]
	public void WithMessage_Survives_Later_Status_Call(Severity severity)
	{
		var plain = Result.Create().WithMessage("m");
		var typed = Result.Create().WithData(1).WithMessage("m");
		_ = severity switch
		{
			Severity.Success => (object)(plain.WithSuccess(), typed.WithSuccess()),
			Severity.Warning => (plain.WithWarning(), typed.WithWarning()),
			Severity.Error => (plain.WithError(), typed.WithError()),
			_ => (plain.WithCritical(), typed.WithCritical())
		};

		Assert.Equal("m", plain.Build().Message);
		Assert.Equal("m", typed.Build().Message);
	}

	[Fact]
	public void Message_Given_By_Status_Call_Does_Not_Leak_Into_Next_State()
	{
		Assert.Null(Result.Create().WithError("e").WithSuccess().Build().Message);
		Assert.Equal("e", Result.Create().WithMessage("m").WithError("e").Build().Message);
		Assert.Equal("m", Result.Create().WithError().WithMessage("m").Build().Message);
	}

	private static (bool, Severity) State(IReturn result) => (result.Status, result.Severity);
}
