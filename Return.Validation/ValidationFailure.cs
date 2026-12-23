using System;
using Return.Abstract;
using Return.Concrete;
using Return.Factory;

namespace Return.Validation;

/// <summary>
/// [TR] Dogrulama hatasinin metni ve varsa hataya yol acan istisna.
/// <para></para>
/// [EN] Text of a validation failure and the exception that caused it, if any.
/// </summary>
internal sealed record ValidationFailure(string Message, Exception? Exception = null)
{
	public const string DefaultMessage = "Validation failed";

	// Kod kurucuda verilir ki ReturnHooks.OnCreated sonucu eksiksiz gorsun.
	public IReturn<T> ToResult<T>() => new ErrorReturn<T>(ReturnErrorCode.ValidationError, Message, Exception);

	public IReturn<T> ToResult<T>(T data)
	{
		var builder = Result.Create().WithData(data).WithError(Message).WithErrorCode(ReturnErrorCode.ValidationError);
		if (Exception is not null)
			builder.WithException(Exception);
		return builder.Build();
	}
}

/// <summary>
/// [TR] Sonuc nesnesi uretmeden denetleyebilen yerlesik validator'lar. Liste dogrulamasi her gecersiz oge icin
/// ayri bir hata sonucu bildirmesin diye kullanilir.
/// <para></para>
/// [EN] Built-in validators that can check without creating a result object. Used so that list validation
/// does not report a separate error result for every invalid item.
/// </summary>
internal interface IFailureSource<in T>
{
	ValidationFailure? Check(T data);
}
