using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Return.Abstract;

namespace Return.AspNetCore.Results;

internal sealed class ReturnResultFilter : IAlwaysRunResultFilter, IOrderedFilter
{
	// Uygulamanın kendi süzgeçleri özgün ObjectResult'ı görsün diye en sonda çalışır.
	public int Order => int.MaxValue;

	public void OnResultExecuting(ResultExecutingContext context)
	{
		if (context.Result is not ObjectResult { Value: IReturn value } original)
			return;

		// CreatedAtAction gibi türler Location başlığını burada yazar.
		original.OnFormatting(context);
		context.Result = new ReturnResult(value, original.StatusCode);
	}

	public void OnResultExecuted(ResultExecutedContext context)
	{
	}
}
