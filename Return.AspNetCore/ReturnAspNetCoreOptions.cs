#pragma warning disable CS1591
using System;
using Return.Abstract;

namespace Return.AspNetCore;

/// <summary>
/// [TR] ASP.NET Core middleware yapilandirma secenekleri.
/// <para></para>
/// [EN] ASP.NET Core middleware configuration options.
/// </summary>
public class ReturnAspNetCoreOptions
{
	/// <summary>
	/// [TR] Exception detaylarini JSON response'a dahil et. Prod'da false onerilir.
	/// Kapaliyken "message" alaninda da exception iletisi degil genel bir hata mesaji bulunur.
	/// <para></para>
	/// [EN] Include exception details in JSON response. Recommended false in production.
	/// When off, the "message" field also carries a generic error message instead of the exception's own.
	/// </summary>
	public bool IncludeExceptionDetails { get; set; } = false;

	/// <summary>
	/// [TR] Stack trace'i dahil et.
	/// <para></para>
	/// [EN] Include stack trace.
	/// </summary>
	public bool IncludeStackTrace { get; set; } = false;

	/// <summary>
	/// [TR] Hata durumunda donulecek HTTP status kodu.
	/// <para></para>
	/// [EN] HTTP status code for error responses.
	/// </summary>
	public int DefaultErrorStatusCode { get; set; } = 500;

	/// <summary>
	/// [TR] Basarili durumda donulecek HTTP status kodu.
	/// <para></para>
	/// [EN] HTTP status code for success responses.
	/// </summary>
	public int DefaultSuccessStatusCode { get; set; } = 200;

	/// <summary>
	/// [TR] Ozel exception mapper. Exception'dan IReturn olusturmayi ozellestirir.
	/// <para></para>
	/// [EN] Custom exception mapper. Customizes how exceptions are converted to IReturn.
	/// </summary>
	public Func<Exception, IReturn>? CustomExceptionMapper { get; set; }

	/// <summary>
	/// [TR] Yakalanan exception icin HTTP durum kodunu secer; ikinci parametre istemciye yazilacak sonuctur.
	/// Null donerse BadHttpRequestException kendi kodunu, digerleri DefaultErrorStatusCode'u kullanir.
	/// <para></para>
	/// [EN] Chooses the HTTP status code for a caught exception; the second argument is the result written to the client.
	/// When it returns null, BadHttpRequestException keeps its own code and the rest use DefaultErrorStatusCode.
	/// </summary>
	public Func<Exception, IReturn, int?>? StatusCodeMapper { get; set; }

	/// <summary>
	/// [TR] Response'a traceId eklensin mi?
	/// <para></para>
	/// [EN] Add trace ID to response?
	/// </summary>
	public bool AddTraceIdToResponse { get; set; } = true;

	/// <summary>
	/// [TR] JSON response camelCase olsun mu?
	/// <para></para>
	/// [EN] Use camelCase in JSON response?
	/// </summary>
	public bool CamelCaseJson { get; set; } = true;
}
