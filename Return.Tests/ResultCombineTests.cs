using Xunit;
using Return.Abstract;
using Return.Factory;

namespace Return.Tests;

public class ResultCombineTests
{
	// ============================================================
	// COMBINE — params IReturn[]
	// ============================================================

	[Fact]
	public void Combine_AllSuccess_ReturnsSuccess()
	{
		var results = new IReturn[]
		{
			Result.Ok(),
			Result.Ok("info"),
			Result.Ok()
		};

		var combined = Result.Combine(results);

		Assert.True(combined.Status);
		Assert.Null(combined.Exception);
	}

	[Fact]
	public void Combine_OneError_ReturnsErrorWithCombinedMessage()
	{
		var results = new IReturn[]
		{
			Result.Ok(),
			Result.Fail("hata1"),
			Result.Ok()
		};

		var combined = Result.Combine(results);

		Assert.False(combined.Status);
		Assert.Equal("hata1", combined.Message);
	}

	[Fact]
	public void Combine_MultipleErrors_JoinsMessagesWithPipe()
	{
		var results = new IReturn[]
		{
			Result.Fail("hata1"),
			Result.Ok(),
			Result.Fail("hata2")
		};

		var combined = Result.Combine(results);

		Assert.False(combined.Status);
		Assert.Equal("hata1 | hata2", combined.Message);
	}

	[Fact]
	public void Combine_ErrorWithException_ReturnsFirstException()
	{
		var ex = new InvalidOperationException("boom");
		var results = new IReturn[]
		{
			Result.Fail("msg"),
			Result.Fail("hata", ex)
		};

		var combined = Result.Combine(results);

		Assert.False(combined.Status);
		Assert.Same(ex, combined.Exception);
		Assert.Equal("msg | hata", combined.Message);
	}

	[Fact]
	public void Combine_EmptyArray_ReturnsSuccess()
	{
		var combined = Result.Combine(Array.Empty<IReturn>());

		Assert.True(combined.Status);
	}

	[Fact]
	public void Combine_NullArray_ReturnsSuccess()
	{
		var combined = Result.Combine(null!);

		Assert.True(combined.Status);
	}

	// ============================================================
	// COMBINE — IEnumerable<IReturn>
	// ============================================================

	[Fact]
	public void Combine_IEnumerable_AllSuccess_ReturnsSuccess()
	{
		var list = new List<IReturn>
		{
			Result.Ok(),
			Result.Ok()
		};

		var combined = Result.Combine(list);

		Assert.True(combined.Status);
	}

	[Fact]
	public void Combine_IEnumerable_HasError_ReturnsError()
	{
		var list = new List<IReturn>
		{
			Result.Ok(),
			Result.Fail("err")
		};

		var combined = Result.Combine(list);

		Assert.False(combined.Status);
		Assert.Equal("err", combined.Message);
	}

	// ============================================================
	// COMBINEALL — params IReturn<T>[]
	// ============================================================

	[Fact]
	public void CombineAll_AllSuccess_ReturnsDataList()
	{
		var results = new IReturn<int>[]
		{
			Result.Ok(1),
			Result.Ok(2),
			Result.Ok(3)
		};

		var combined = Result.CombineAll(results);

		Assert.True(combined.Status);
		Assert.NotNull(combined.Data);
		Assert.Equal(new List<int> { 1, 2, 3 }, combined.Data);
	}

	[Fact]
	public void CombineAll_OneError_ReturnsErrorWithCombinedMessage()
	{
		var results = new IReturn<int>[]
		{
			Result.Ok(1),
			Result.Fail<int>("bad"),
			Result.Ok(3)
		};

		var combined = Result.CombineAll(results);

		Assert.False(combined.Status);
		Assert.Equal("bad", combined.Message);
	}

	[Fact]
	public void CombineAll_MultipleErrors_JoinsMessages()
	{
		var results = new IReturn<int>[]
		{
			Result.Fail<int>("e1"),
			Result.Ok(2),
			Result.Fail<int>("e2")
		};

		var combined = Result.CombineAll(results);

		Assert.False(combined.Status);
		Assert.Equal("e1 | e2", combined.Message);
	}

	[Fact]
	public void CombineAll_EmptyArray_ReturnsEmptyList()
	{
		var combined = Result.CombineAll(Array.Empty<IReturn<int>>());

		Assert.True(combined.Status);
		Assert.NotNull(combined.Data);
		Assert.Empty(combined.Data);
	}

	[Fact]
	public void CombineAll_NullArray_ReturnsEmptyList()
	{
		var combined = Result.CombineAll<int>(null!);

		Assert.True(combined.Status);
		Assert.Empty(combined.Data!);
	}

	[Fact]
	public void CombineAll_StringType_CollectsData()
		{
			var results = new IReturn<string>[]
			{
				Result.Ok<string>("a"),
				Result.Ok<string>("b")
			};

			var combined = Result.CombineAll(results);

			Assert.True(combined.Status);
			Assert.Equal(new List<string?> { "a", "b" }, combined.Data);
		}

	// ============================================================
	// COMBINEALL — IEnumerable<IReturn<T>>
	// ============================================================

	[Fact]
	public void CombineAll_IEnumerable_AllSuccess_ReturnsDataList()
		{
			var list = new List<IReturn<string>>
			{
				Result.Ok<string>("x"),
				Result.Ok<string>("y")
			};

			var combined = Result.CombineAll(list);

			Assert.True(combined.Status);
			Assert.Equal(new List<string?> { "x", "y" }, combined.Data);
		}

	// ============================================================
	// ALLSUCCESS
	// ============================================================

	[Fact]
	public void AllSuccess_AllTrue_ReturnsTrue()
	{
		Assert.True(Result.AllSuccess(Result.Ok(), Result.Ok("msg")));
	}

	[Fact]
	public void AllSuccess_OneError_ReturnsFalse()
	{
		Assert.False(Result.AllSuccess(Result.Ok(), Result.Fail("err")));
	}

	[Fact]
	public void AllSuccess_EmptyArray_ReturnsTrue()
	{
		Assert.True(Result.AllSuccess());
	}

	[Fact]
	public void AllSuccess_NullArray_ReturnsTrue()
	{
		Assert.True(Result.AllSuccess(null!));
	}

	// ============================================================
	// ANYFAIL
	// ============================================================

	[Fact]
	public void AnyFail_HasError_ReturnsTrue()
	{
		Assert.True(Result.AnyFail(Result.Ok(), Result.Fail("err")));
	}

	[Fact]
	public void AnyFail_AllSuccess_ReturnsFalse()
	{
		Assert.False(Result.AnyFail(Result.Ok(), Result.Ok()));
	}

	[Fact]
	public void AnyFail_EmptyArray_ReturnsFalse()
	{
		Assert.False(Result.AnyFail());
	}

	[Fact]
	public void AnyFail_NullArray_ReturnsFalse()
	{
		Assert.False(Result.AnyFail(null!));
	}

	// ============================================================
	// EDGE CASES
	// ============================================================

	[Fact]
	public void Combine_WarningAndSuccess_StatusTrue()
	{
		// Warning Status=true oldugu icin Combine basarili donmeli
		var results = new IReturn[]
		{
			Result.Warn("dikkat"),
			Result.Ok()
		};

		var combined = Result.Combine(results);

		Assert.True(combined.Status);
	}

	[Fact]
	public void Combine_CriticalAndSuccess_StatusFalse()
	{
		// Critical Status=false oldugu icin Combine hata donmeli
		var results = new IReturn[]
		{
			Result.Critical("crash"),
			Result.Ok()
		};

		var combined = Result.Combine(results);

		Assert.False(combined.Status);
		Assert.Equal("crash", combined.Message);
	}

	[Fact]
	public void Combine_SingleSuccess_ReturnsSuccess()
	{
		var combined = Result.Combine(Result.Ok());

		Assert.True(combined.Status);
	}

	[Fact]
	public void Combine_SingleError_ReturnsError()
	{
		var combined = Result.Combine(Result.Fail("alone"));

		Assert.False(combined.Status);
		Assert.Equal("alone", combined.Message);
	}

	[Fact]
	public void CombineAll_ErrorWithException_PropagatesException()
	{
		var ex = new NullReferenceException("null ref");
		var results = new IReturn<string>[]
		{
			Result.Ok<string>("data"),
			Result.Fail<string>("err", ex)
		};

		var combined = Result.CombineAll(results);

		Assert.False(combined.Status);
		Assert.Same(ex, combined.Exception);
	}

	[Fact]
	public void CombineAll_NullDataInSuccess_CollectsNulls()
	{
		var results = new IReturn<string>[]
		{
			Result.Ok<string>(null),
			Result.Ok<string>("data")
		};

		var combined = Result.CombineAll(results);

		Assert.True(combined.Status);
		Assert.Equal(2, combined.Data!.Count);
		Assert.Null(combined.Data[0]);
		Assert.Equal("data", combined.Data[1]);
	}
}
