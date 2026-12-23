using Return.Abstract;
using Return.Concrete;
using Return.Models;

namespace Return.Extensions;

/// <summary>
/// [TR] Zincirde tip değişirken sonucun mesaj, istisna, hata kodu, önem seviyesi ve bağlamını yeni tipe taşır.
/// <para></para>
/// [EN] Carries message, exception, error code, severity and context over when the data type changes in a chain.
/// </summary>
internal static class ResultCarrier
{
	/// <summary>
	/// [TR] Başarısız sonucu TResult tipine taşır. Kaynak hook'a zaten bildirildiyse yeniden bildirmez.
	/// Struct ve özel IReturn tipleri bildirilmediği için ilk taşımada bildirilir.
	/// <para></para>
	/// [EN] Carries a failed result to TResult. Does not report again when the source was already reported.
	/// Structs and custom IReturn types are not reported on creation, so they are reported here.
	/// </summary>
	internal static IReturn<TResult> Failure<T, TResult>(IReturn<T> source)
	{
		var notify = source is not (ErrorReturn<T> or CriticalReturn<T>);

		return source.Severity == Severity.Critical
			? new CriticalReturn<TResult>(default, source.Message, source.Exception, source.ErrorCode, source.Context, notify)
			: new ErrorReturn<TResult>(default, source.Message, source.Exception, source.ErrorCode, source.Context, notify);
	}

	/// <summary>
	/// [TR] Başarılı sonucu yeni veriyle TResult tipine taşır. Aynı uyarı zincirde yeniden bildirilmez.
	/// <para></para>
	/// [EN] Carries a successful result to TResult with new data. The same warning is not reported again along the chain.
	/// </summary>
	internal static IReturn<TResult> Success<T, TResult>(IReturn<T> source, TResult? data)
	{
		if (source.Severity == Severity.Warning)
		{
			var notify = source is not (WarningReturn<T> or NullDataSuccess<T>);
			return new WarningReturn<TResult>(data, source.Message, source.Exception, source.ErrorCode, source.Context, notify);
		}

		return new SuccessReturn<TResult>(data, source.Message, source.Exception, source.ErrorCode, source.Context, notify: true);
	}

	/// <summary>
	/// [TR] Ensure koşulu sağlanmayınca dönen hata. Kaynağın bağlamını taşır.
	/// <para></para>
	/// [EN] Error returned when an Ensure condition is not met. Carries the source context.
	/// </summary>
	internal static IReturn<T> ConditionFailed<T>(IReturn<T> source, string? message, int? errorCode) =>
		new ErrorReturn<T>(
			default,
			Localization.ErrorMessageResolver.Resolve(message, errorCode) ?? "Condition not met",
			null, errorCode, source.Context, notify: true);
}
