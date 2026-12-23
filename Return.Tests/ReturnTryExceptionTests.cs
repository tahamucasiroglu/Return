using Return.Abstract;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnTryExceptionTests
{
	private static readonly CancellationToken Cancelled = new(canceled: true);

	[Fact]
	public async Task Cancellation_Gets_Its_Own_ErrorCode()
	{
		var results = new IReturn[]
		{
			Result.Try(() => throw new OperationCanceledException("iptal")),
			Result.Try<int>(() => throw new OperationCanceledException("iptal")),
			await Result.TryAsync(() => Task.FromCanceled<IReturn>(Cancelled)),
			await Result.TryAsync(() => Task.FromCanceled<IReturn<int>>(Cancelled))
		};

		Assert.All(results, r =>
		{
			Assert.Equal((false, 5002), (r.Status, r.ErrorCode));
			Assert.IsAssignableFrom<OperationCanceledException>(r.Exception);
			Assert.Equal(r.Exception!.Message, r.Message);
		});
	}

	[Fact]
	public async Task Timeout_Is_Not_Reported_As_Cancellation()
	{
		// HttpClient zaman aşımı da TaskCanceledException fırlatır, içinde TimeoutException vardır.
		var timeout = new TaskCanceledException("zaman aşımı", new TimeoutException());

		Assert.Equal(4003, Result.Try(() => throw timeout).ErrorCode);
		Assert.Equal(4003, (await Result.TryAsync(() => throw timeout)).ErrorCode);
	}

	[Fact]
	public void Other_Exceptions_Have_No_ErrorCode_And_OnError_Wins()
	{
		Assert.Null(Result.Try(() => throw new InvalidOperationException("x")).ErrorCode);

		var custom = Result.Fail("özel");
		Assert.Same(custom, Result.Try(() => throw new OperationCanceledException(), _ => custom));
	}

	[Fact]
	public async Task Null_From_OnError_Falls_Back_To_The_Original_Exception()
	{
		var results = new IReturn?[]
		{
			await Result.TryAsync(() => throw new Exception("asıl"), _ => (IReturn)null!),
			await Result.TryAsync(() => throw new Exception("asıl"), _ => Task.FromResult<IReturn>(null!)),
			await Result.TryAsync<int>(() => throw new Exception("asıl"), _ => (IReturn<int>)null!),
			await Result.TryAsync<int>(() => throw new Exception("asıl"), _ => Task.FromResult<IReturn<int>>(null!))
		};

		Assert.All(results, r => Assert.Equal((false, "asıl"), (r?.Status, r?.Message)));
	}
}
