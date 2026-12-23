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

	/// <summary>
	/// [TR] Hata kodu bilinen bir HTTP durumuna karsilik geliyorsa onu kullan: 1001 -&gt; 404, 1002 ve 5003 -&gt; 409,
	/// 2001-2004 -&gt; 400, 3001 ve 3003 -&gt; 401, 3002 -&gt; 403, 4003 -&gt; 504, 4004 -&gt; 503.
	/// Yalnizca Error duzeyindeki sonuclar icindir; Critical 503 kalir. Varsayilan kapali.
	/// <para></para>
	/// [EN] Use the matching HTTP status when the error code has one: 1001 -&gt; 404, 1002 and 5003 -&gt; 409,
	/// 2001-2004 -&gt; 400, 3001 and 3003 -&gt; 401, 3002 -&gt; 403, 4003 -&gt; 504, 4004 -&gt; 503.
	/// Applies to results with Error severity only; Critical stays 503. Off by default.
	/// </summary>
	public bool MapErrorCodeToStatusCode { get; set; } = false;

	/// <summary>
	/// [TR] Uygulamanin JSON ayarlarini kullan: controller'da AddJsonOptions, minimal API ve middleware'lerde
	/// ConfigureHttpJsonOptions. Acikken CamelCaseJson dikkate alinmaz. Varsayilan kapali.
	/// <para></para>
	/// [EN] Use the application's JSON settings: AddJsonOptions in controllers, ConfigureHttpJsonOptions in
	/// minimal APIs and middlewares. CamelCaseJson is ignored when this is on. Off by default.
	/// </summary>
	public bool UseApplicationJsonOptions { get; set; } = false;
}
