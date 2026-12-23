# Sürüm Notları

[English](#release-notes)

## 2.1.0 (yayınlanmadı)

2.0'daki hiçbir imza kaldırılmadı ya da değişmedi; 2.0 ile derlenmiş kod yeniden derlenmeden çalışır. Hataları düzeltmek için bazı davranışlar değişti. Yükseltmeden önce aşağıdaki bölümü okuyun.

### Davranışı değişen yerler

**Return**

- `Map`, `Bind`, `MapAsync` ve `BindAsync` hata yolunda `ErrorCode`, `Critical` düzeyi ve `Context`'i koruyor. Zincirin sonunda `Error` bekleyen kod artık `Critical` görebilir; `ReturnResult` bu durumda 500 yerine 503 döner. Taşınan hata `ReturnHooks.OnCreated`'a yeniden bildirilmez.
- `Map` başarı yolunda uyarı düzeyini, mesajı, kodu ve bağlamı koruyor.
- `Combine` ve `CombineAll`, girdilerde varsa `Critical` ya da `Warning` döndürüyor. `CombineAll` hata kodunu da taşıyor.
- `Ensure`, verilen hata kodunun hazır mesajını kullanıyor ve bağlamı koruyor.
- `GetDataOrDefault`, `int` ve `Guid` gibi değer tiplerinde başarısız sonuç için verdiğiniz varsayılanı döndürüyor. Eskiden tipin sıfır değeri dönüyordu.
- `Try` ve `TryAsync`: iptal 5002, zaman aşımından gelen iptal 4003 kodu taşıyor.
- `ReturnBuilder`: `WithStatus` artık etkili. `WithMessage` ile verilen mesaj, sonradan çağrılan `WithError()` ile silinmiyor. Generic builder hata kodunun mesajını çözüyor ve istisnayı koruyor.
- `ReturnHooks.OnCreated` içinde fırlayan istisna sonucu üreten koda ulaşmıyor; `ReturnHooks.OnHookError`'a, o boşsa `Trace`'e gidiyor. Hook içinde aynı iş parçacığında üretilen sonuçlar yeniden bildirilmiyor.
- `NullDataError` ve `NullDataSuccess` iki kez değil bir kez bildiriliyor.
- `new SuccessReturnStruct<T>()` ve `new WarningReturnStruct<T>()` artık `Status = true`. `default` değerlerde `Severity` de `Error`.
- `Task` üzerindeki `OnSuccess` ve `OnError`'a verilen async lambda bekleniyor, istisnası çağırana ulaşıyor. Eskiden beklenmeden çalışıyordu.
- `Exception` alanı JSON çıktısına yazılmıyor (`Return.Pure` dahil).
- Hata mesajı istenen dilde yoksa İngilizcesi kullanılıyor. `InvariantGlobalization` açıkken hazır mesajlar artık boş değil, İngilizce.
- İki `ReturnContext`, içeriği aynıysa eşit sayılıyor.

**Return.AspNetCore**

- `UseReturnExceptionHandler`, `IncludeExceptionDetails` kapalıyken istisna iletisini istemciye göndermiyor; `message` alanında genel bir hata mesajı var. Özel mesaj için `CustomExceptionMapper` kullanın.
- Yakalanan istisna `ILogger`'a yazılıyor. Return.Logging de kuruluysa aynı hata iki kayıtta görünür.
- İstemcinin iptal ettiği istek 499 ile bitiyor, `BadHttpRequestException` kendi kodunu koruyor.
- Yanıt başladıktan sonra gelen istisna yutulmuyor, sunucuya iletiliyor.
- Hata yanıtı `Cache-Control: no-cache, no-store` taşıyor; önceki `ETag` ve `Content-Length` gibi içerik başlıkları siliniyor.
- `new ReturnResult(Result.Ok(user))`, `UseReturnResponse` ve özel eşleyici yanıtlarında `data` alanı artık var.
- `UseReturnResponse`'a verdiğiniz seçenekler artık uygulanıyor.
- `ReturnResult` minimal API'de `{}` ve 200 yerine gerçek yanıtı döndürüyor. 204, 205 ve 304'te gövde yazılmıyor.

**Return.Logging**

- İstisna varsayılan ayarla da loga yazılıyor: satır sonuna türü ve iletisi ekleniyor.
- `IncludeData = true` ve kalıpta `{Data}` varsa veri artık gerçekten yazılıyor. **Kişisel veri loga geçebilir**, bu ayarı açtıysanız gözden geçirin.
- Zaman, `TraceId` ve veri, yazım anında değil `Log` çağrısında alınıyor.
- `ILogger`'a giden kayıt yapısal: `ReturnMessage`, `ReturnSeverity`, `ReturnErrorCode`, `ReturnTraceId`, `ReturnType`. Bu, konsolda görünen metni etkilemiyor.
- Otomatik loglama, `ReturnHooks.OnCreated`'da var olan aboneyi silmiyor. Aynı süreçte iki host çalışıyorsa sonuçlar ikisinde de loglanır.
- `AddReturnLogging`, daha önce kaydettiğiniz `ILogger` ve `IReturnLogger`'ı koruyor.

**Return.Validation**

- Doğrulama hataları `ErrorCode = 2001` taşıyor.
- Null üyeye bakan kural istisna fırlatmak yerine sağlanmamış sayılıyor; istisna sonuca ekleniyor.
- `ValidateEnum` ve `ValidateEnumList`, tanımlı bitlerden oluşan `[Flags]` değerlerini kabul ediyor.
- Zincirde geçen doğrulama özgün sonucu döndürüyor; uyarı, mesaj ve bağlam korunuyor.
- `ValidateList`, hook'a öğe başına değil bir kez bildirim yapıyor.

### Derleme sırasında görebileceğiniz fark

`WithTraceId`, `WithTimestamp` ve `WithContext` artık `IReturn<T>` tipini koruyor. `var` ile alınan sonuca sonradan `IReturn` atıyorsanız ya da `Task.FromResult(...)` sonucunu `Task<IReturn>` olarak döndürüyorsanız tipi açık yazın:

```csharp
IReturn result = Result.Ok(user).WithTraceId();
```

### Eklenenler

- `Result.Fail` ve `Result.Critical` için `int` hata kodlu, `Fail<T>` ve `Critical<T>` dahil eksik aşırı yüklemeler.
- `OnSuccessAsync`, `OnErrorAsync`, `TapAsync`, `MapAsync`, `BindAsync` ve `EnsureAsync`, `IReturn` üzerinden de çağrılabiliyor. `WhenAllReturn`, `WhenAnyReturn` ve `CombineAllAsync` görev listesinde uzantı metodu.
- `TryGetData`: veriyi `T` bilinmeden okur.
- `IsDataNotNull` ya da `CheckStatusAndData` denetiminden sonra derleyici `Data` için null uyarısı vermiyor.
- `ReturnHooks.OnHookError`.
- `services.AddReturnAspNetCore(...)`, `AddControllers().AddReturnResults()`; `StatusCodeMapper`, `MapErrorCodeToStatusCode` ve `UseApplicationJsonOptions` seçenekleri. Hepsi varsayılan olarak kapalı.
- `LogWithTemplate`; kalıplarda `{TraceId}`, `{ErrorCode}` ve hizalama (`{Level,-8}`).
- `new DataAnnotationsValidator<T>(recursive: true)`: iç içe nesneleri, liste öğelerini ve record parametrelerini de doğrular.
- Sembol paketleri (`snupkg`).

---

# Release Notes

## 2.1.0 (unreleased)

No 2.0 signature was removed or changed; code compiled against 2.0 keeps running without a rebuild. Some behaviour changed in order to fix bugs. Read this section before upgrading.

### Changed behaviour

**Return**

- `Map`, `Bind`, `MapAsync` and `BindAsync` keep `ErrorCode`, `Critical` severity and `Context` on failure. Code that expected `Error` at the end of a chain may now see `Critical`, for which `ReturnResult` responds with 503 instead of 500. A carried failure is not reported to `ReturnHooks.OnCreated` again.
- `Map` keeps the warning severity, message, code and context on success.
- `Combine` and `CombineAll` return `Critical` or `Warning` when an input has it. `CombineAll` also carries the error code.
- `Ensure` uses the built-in message of the given error code and keeps the context.
- `GetDataOrDefault` returns your default for failed results of value types such as `int` and `Guid`. It used to return the type's zero value.
- `Try` and `TryAsync` set code 5002 for cancellation and 4003 for cancellation caused by a timeout.
- `ReturnBuilder`: `WithStatus` now takes effect. A message set with `WithMessage` survives a later `WithError()`. The generic builder resolves the error code message and keeps the exception.
- An exception thrown in `ReturnHooks.OnCreated` no longer reaches the code that created the result; it goes to `ReturnHooks.OnHookError`, or to `Trace` when that is empty. Results created inside the hook on the same thread are not reported again.
- `NullDataError` and `NullDataSuccess` are reported once instead of twice.
- `new SuccessReturnStruct<T>()` and `new WarningReturnStruct<T>()` now have `Status = true`. For `default` values `Severity` is `Error`.
- An async lambda passed to `OnSuccess` or `OnError` on a `Task` is awaited and its exception reaches the caller. It used to run unobserved.
- `Exception` is not written to JSON (including `Return.Pure`).
- When an error message is missing in the requested language, the English one is used. With `InvariantGlobalization` the built-in messages are now English instead of empty.
- Two `ReturnContext` objects with the same content are equal.

**Return.AspNetCore**

- `UseReturnExceptionHandler` does not send the exception message to the client while `IncludeExceptionDetails` is off; `message` holds a generic text. Use `CustomExceptionMapper` for your own message.
- Caught exceptions are written to `ILogger`. If Return.Logging is also installed, the same error appears in two entries.
- A request aborted by the client ends with 499, and `BadHttpRequestException` keeps its own status code.
- An exception raised after the response has started is passed on to the server instead of being swallowed.
- Error responses carry `Cache-Control: no-cache, no-store`; earlier content headers such as `ETag` and `Content-Length` are removed.
- `data` is now present for `new ReturnResult(Result.Ok(user))`, `UseReturnResponse` and custom mappers.
- Options passed to `UseReturnResponse` are now applied.
- In minimal APIs `ReturnResult` returns the real response instead of `{}` with 200. No body is written for 204, 205 and 304.

**Return.Logging**

- Exceptions are logged with the default settings too: type and message are appended to the line.
- With `IncludeData = true` and `{Data}` in the template, the data is now really written. **Personal data may end up in your logs**; review this setting if you enabled it.
- Time, `TraceId` and data are captured when `Log` is called, not when the entry is written.
- Entries sent to `ILogger` are structured: `ReturnMessage`, `ReturnSeverity`, `ReturnErrorCode`, `ReturnTraceId`, `ReturnType`. This does not affect the text shown on the console.
- Automatic logging keeps existing `ReturnHooks.OnCreated` subscribers. With two hosts in one process, both log every result.
- `AddReturnLogging` keeps an `ILogger` or `IReturnLogger` you registered earlier.

**Return.Validation**

- Validation failures carry `ErrorCode = 2001`.
- A rule that touches a null member counts as failed instead of throwing; the exception is attached to the result.
- `ValidateEnum` and `ValidateEnumList` accept `[Flags]` values made of defined bits.
- A passing validation in a chain returns the original result, so its warning, message and context are kept.
- `ValidateList` reports to the hook once, not once per item.

### A difference you may see when compiling

`WithTraceId`, `WithTimestamp` and `WithContext` now keep the `IReturn<T>` type. If you assign an `IReturn` later to a `var` result, or return `Task.FromResult(...)` as `Task<IReturn>`, write the type explicitly:

```csharp
IReturn result = Result.Ok(user).WithTraceId();
```

### Added

- Missing `int` error code overloads of `Result.Fail` and `Result.Critical`, including `Fail<T>` and `Critical<T>`.
- `OnSuccessAsync`, `OnErrorAsync`, `TapAsync`, `MapAsync`, `BindAsync` and `EnsureAsync` can start from an `IReturn`. `WhenAllReturn`, `WhenAnyReturn` and `CombineAllAsync` are extension methods on task lists.
- `TryGetData` reads the data without knowing `T`.
- After checking `IsDataNotNull` or `CheckStatusAndData` the compiler no longer warns about a null `Data`.
- `ReturnHooks.OnHookError`.
- `services.AddReturnAspNetCore(...)`, `AddControllers().AddReturnResults()`, and the options `StatusCodeMapper`, `MapErrorCodeToStatusCode` and `UseApplicationJsonOptions`. All off by default.
- `LogWithTemplate`; `{TraceId}`, `{ErrorCode}` and alignment (`{Level,-8}`) in templates.
- `new DataAnnotationsValidator<T>(recursive: true)` also validates nested objects, list items and record parameters.
- Symbol packages (`snupkg`).
