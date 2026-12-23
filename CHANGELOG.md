# Sürüm Notları

[English](#release-notes)

## 2.1.0 (23 Aralık 2026)

2.0'daki hiçbir imza kaldırılmadı ya da değişmedi; 2.0 ile derlenmiş kod yeniden derlenmeden çalışır. Hataları düzeltmek için bazı davranışlar değişti. Yükseltmeden önce aşağıdaki bölümü oku.

### Davranışı değişen yerler

**Return**

- `Map`, `Bind`, `MapAsync` ve `BindAsync` hata yolunda `ErrorCode`, `Critical` düzeyi ve `Context`'i koruyor. Zincirin sonunda `Error` bekleyen kod artık `Critical` görebilir; `ReturnResult` bu durumda 500 yerine 503 döner. Taşınan hata `ReturnHooks.OnCreated`'a yeniden bildirilmez.
- Bağlam `Map`'te artık kaybolmadığı için `WithContext` ile eklediğin bilgi HTTP yanıtına da girebilir. **İstemcinin görmemesi gereken bir şey ekliyorsan** `ReturnResult` ya da `ToResponse()` öncesinde gözden geçir.
- `Map` başarı yolunda uyarı düzeyini, mesajı, kodu ve bağlamı koruyor.
- `Combine` ve `CombineAll`, girdilerde varsa `Critical` ya da `Warning` döndürüyor. `CombineAll` hata kodunu da taşıyor.
- `Ensure`, verilen hata kodunun hazır mesajını kullanıyor ve bağlamı koruyor.
- `GetDataOrDefault`, `int` ve `Guid` gibi değer tiplerinde başarısız sonuç için verdiğin varsayılanı döndürüyor. Eskiden tipin sıfır değeri dönüyordu.
- `Try` ve `TryAsync`: iptal 5002, zaman aşımından gelen iptal 4003 kodu taşıyor.
- `ReturnBuilder`: `WithStatus` artık etkili. `WithMessage` ile verilen mesaj, sonradan çağrılan `WithError()` ile silinmiyor. Generic builder hata kodunun mesajını çözüyor ve istisnayı koruyor.
- `ReturnHooks.OnCreated` içinde fırlayan istisna sonucu üreten koda ulaşmıyor; `ReturnHooks.OnHookError`'a, o boşsa `Trace`'e gidiyor. Hook içinde aynı iş parçacığında üretilen sonuçlar yeniden bildirilmiyor.
- `NullDataError` ve `NullDataSuccess` iki kez değil bir kez bildiriliyor.
- `new SuccessReturnStruct<T>()` ve `new WarningReturnStruct<T>()` artık `Status = true`. `default` değerlerde `Severity` de `Error`.
- `Task` üzerindeki `OnSuccess` ve `OnError`'a verilen async lambda bekleniyor, istisnası çağırana ulaşıyor. Eskiden beklenmeden çalışıyordu.
- `Exception` alanı System.Text.Json çıktısına yazılmıyor (`Return.Pure` dahil). Newtonsoft.Json bu ayarı görmez, 2.0'daki gibi yazar.
- Hata mesajı istenen dilde yoksa İngilizcesi kullanılıyor. `InvariantGlobalization` açıkken hazır mesajlar artık boş değil, İngilizce.
- İki `ReturnContext`, içeriği aynıysa eşit sayılıyor.

**Return.AspNetCore**

- `UseReturnExceptionHandler`, `IncludeExceptionDetails` kapalıyken istisna iletisini istemciye göndermiyor; `message` alanında genel bir hata mesajı var. Kendi mesajın için `CustomExceptionMapper` kullan.
- Yakalanan istisna `ILogger`'a yazılıyor. Return.Logging de kuruluysa aynı hata iki kayıtta görünür.
- İstemcinin iptal ettiği istek 499 ile bitiyor, `BadHttpRequestException` kendi kodunu koruyor.
- Yanıt başladıktan sonra gelen istisna yutulmuyor, sunucuya iletiliyor.
- Hata yanıtı `Cache-Control: no-cache, no-store` taşıyor; önceki `ETag` ve `Content-Length` gibi içerik başlıkları siliniyor.
- `CustomExceptionMapper`'ın verdiği sonuçta `TraceId` varsa yanıtta o kalıyor; eskiden isteğin kimliği üzerine yazılıyordu.
- `new ReturnResult(Result.Ok(user))`, `UseReturnResponse` ve özel eşleyici yanıtlarında `data` alanı artık var; `IReturn<T>`'nin verisi yoksa değeri `null`.
- `UseReturnResponse`'a verdiğin seçenekler artık uygulanıyor.
- `ReturnResult` minimal API'de `{}` ve 200 yerine gerçek yanıtı döndürüyor. 204, 205 ve 304'te gövde yazılmıyor.

**Return.Logging**

- İstisna varsayılan ayarla da loga yazılıyor: satır sonuna türü ve iletisi ekleniyor.
- `IncludeData = true` ve kalıpta `{Data}` varsa veri artık gerçekten yazılıyor. **Kişisel veri loga geçebilir**, bu ayarı açtıysan gözden geçir.
- Zaman, `TraceId` ve veri, yazım anında değil `Log` çağrısında alınıyor.
- `ILogger`'a giden kayıt yapısal: `ReturnMessage`, `ReturnSeverity`, `ReturnErrorCode`, `ReturnTraceId`, `ReturnType`. Bu, konsolda görünen metni etkilemiyor.
- Otomatik loglama, `ReturnHooks.OnCreated`'da var olan aboneyi silmiyor. Aynı süreçte iki host çalışıyorsa sonuçlar ikisinde de loglanır.
- `AddReturnLogging`, daha önce kaydettiğin `ILogger` ve `IReturnLogger`'ı koruyor.

**Return.Validation**

- Doğrulama hataları `ErrorCode = 2001` taşıyor.
- Null üyeye bakan kural istisna fırlatmak yerine sağlanmamış sayılıyor; istisna sonuca ekleniyor.
- `ValidateEnum` ve `ValidateEnumList`, tanımlı üyelerin birleşimi olan `[Flags]` değerlerini kabul ediyor.
- Zincirde geçen doğrulama özgün sonucu döndürüyor; uyarı, mesaj ve bağlam korunuyor.
- `ValidateList`, hook'a öğe başına değil bir kez bildirim yapıyor.

**Return.Map**

- `AddReturnMapper` kaydından sonra `IReturnMapper` istemek uygulamayı kilitlemiyor. `AddReturnMapper(c => ...)` ile verilen kurallar artık `result.Map<,>()` için de geçerli; eskiden sessizce uygulanmıyordu.
- `result.Map<,>()`, `Critical` ve `Warning` düzeyini, hata kodunu ve bağlamı koruyor.
- Dönüşüm sırasında fırlayan istisna `result.Map<,>()`'ten çağırana ulaşmıyor: mesajı `Mapping failed.` olan, istisnayı `Exception` alanında taşıyan başarısız sonuç dönüyor. `IReturnMapper.Map`'i doğrudan çağırırsan istisna yine fırlar.
- Veri null ise başarı mesajı hata mesajı olarak dönmüyor; mesaj `Source data is null.` oluyor.
- Kaynakta karşılığı olmayan ya da türü uyuşmayan üyeye dokunulmuyor. Eskiden `null` ya da 0 yazılıyordu; şimdi hedefin başlangıç değeri ve kurucu parametresinin varsayılanı kalıyor.
- Salt okunur özellikler kurucu üzerinden doluyor. Birden çok kurucu varsa kaynağı en çok kullanan seçiliyor, eskiden ilk yazılan seçiliyordu.
- `Default(d => d.X, null)` kuralı uygulanıyor. Eskiden yok sayılıyor ve kaynaktaki değer kopyalanıyordu.
- Aynı çift için ikinci `For`, dokunmadığı kuralları silmiyor. `Ignore` aynı `For` içindeki diğer kurallara üstün.
- `d => d.Address.City` gibi iç içe seçiciler ve alan seçicileri `ArgumentException` veriyor. Eskiden kural yanlış üyeye uygulanıyor ya da kayboluyordu.
- `int` -> `decimal` gibi basit tür çiftleri 0 yerine, `HashSet` gibi desteklenmeyen koleksiyonlar boş dönmek yerine hata veriyor.

### Derleme sırasında görebileceğin fark

`WithTraceId`, `WithTimestamp` ve `WithContext` artık `IReturn<T>` tipini koruyor. `var` ile alınan sonuca sonradan `IReturn` atıyorsan ya da `Task.FromResult(...)` sonucunu `Task<IReturn>` olarak döndürüyorsan tipi açık yaz:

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
- Return.Map: kendi dönüşümün için `IReturnConverter<TSource, TDestination>` ve `MapperConfiguration.Use`; `explicit`/`implicit` operatörün için `Use<User, UserDto>(u => (UserDto)u)`.
- Return.Map: `WithLogging` her dönüşümün başını, süresini ve hatasını `ILogger`'a yazar. Nesnenin içeriğini yazmaz ama hata kaydında istisnanın iletisi bulunur. Bunun için `Microsoft.Extensions.Logging.Abstractions` bağımlılığı eklendi. Return.Logging de kuruluysa başarısız dönüşüm iki kayıtta görünür: biri dönüşümün, biri dönen sonucun.
- Return.Map: dizi ve liste eşleme, `int` -> `int?` gibi çiftler, struct hedefler, eksik üyeleri bildiren `Strict()` ve `app.Services.UseReturnMapper()`.
- Sembol paketleri (`snupkg`).

### Belgeler

- README Türkçe (`README.md`) ve İngilizce (`README.en.md`) olarak ikiye ayrıldı ve baştan yazıldı. Eskisindeki birçok örnek derlenmiyordu: `Result.Ok("metin")`, `Match`, `Tap`, `Ensure`, `WhenAllReturn` ve ASP.NET Core kurulumu. Return.Validation'ın hiç bölümü yoktu.
- `ROADMAP.md` ve kod görselleri eklendi.
- `Benchmark.md`'nin sonuç bölümü kendi tablolarıyla çelişiyordu, tablolara göre düzeltildi. Ölçümler 2.0.0'a ait, 2.1.0 ile yinelenmedi.
- Return.Map'in paket açıklaması, pakette olmayan AutoMapper ve Mapster adaptörlerinden söz etmiyor.
- Return.Pure'un README'si ve açıklaması yeniden yazıldı; "sıfır overhead" ve "en hızlı" iddiaları kaldırıldı.

---

# Release Notes

## 2.1.0 (23 December 2026)

No 2.0 signature was removed or changed; code compiled against 2.0 keeps running without a rebuild. Some behaviour changed in order to fix bugs. Read this section before upgrading.

### Changed behaviour

**Return**

- `Map`, `Bind`, `MapAsync` and `BindAsync` keep `ErrorCode`, `Critical` severity and `Context` on failure. Code that expected `Error` at the end of a chain may now see `Critical`, for which `ReturnResult` responds with 503 instead of 500. A carried failure is not reported to `ReturnHooks.OnCreated` again.
- `Map` no longer drops the context, so what you attach with `WithContext` can end up in the HTTP response. **If you attach anything the client should not see**, check it before `ReturnResult` or `ToResponse()`.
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
- `Exception` is not written by System.Text.Json (including `Return.Pure`). Newtonsoft.Json does not see this setting and still writes it, as in 2.0.
- When an error message is missing in the requested language, the English one is used. With `InvariantGlobalization` the built-in messages are now English instead of empty.
- Two `ReturnContext` objects with the same content are equal.

**Return.AspNetCore**

- `UseReturnExceptionHandler` does not send the exception message to the client while `IncludeExceptionDetails` is off; `message` holds a generic text. Use `CustomExceptionMapper` for your own message.
- Caught exceptions are written to `ILogger`. If Return.Logging is also installed, the same error appears in two entries.
- A request aborted by the client ends with 499, and `BadHttpRequestException` keeps its own status code.
- An exception raised after the response has started is passed on to the server instead of being swallowed.
- Error responses carry `Cache-Control: no-cache, no-store`; earlier content headers such as `ETag` and `Content-Length` are removed.
- If the result of `CustomExceptionMapper` has a `TraceId`, the response keeps it; it used to be overwritten with the id of the request.
- `data` is now present for `new ReturnResult(Result.Ok(user))`, `UseReturnResponse` and custom mappers; it is `null` when an `IReturn<T>` holds no data.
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
- `ValidateEnum` and `ValidateEnumList` accept `[Flags]` values that combine defined members.
- A passing validation in a chain returns the original result, so its warning, message and context are kept.
- `ValidateList` reports to the hook once, not once per item.

**Return.Map**

- Asking for `IReturnMapper` after `AddReturnMapper` no longer hangs the application. Rules given with `AddReturnMapper(c => ...)` now apply to `result.Map<,>()` as well; they used to be skipped silently.
- `result.Map<,>()` keeps the `Critical` and `Warning` severity, the error code and the context.
- An exception thrown by the conversion does not leave `result.Map<,>()`: you get a failed result with the message `Mapping failed.` and the exception in `Exception`. Calling `IReturnMapper.Map` directly still throws.
- When the data is null, the success message is no longer returned as the error message; the message is `Source data is null.`
- A member with no counterpart in the source, or with a different type, is left alone. It used to be overwritten with `null` or 0; now the destination's initial value and the default of a constructor parameter are kept.
- Read-only properties are filled through the constructor. With several constructors, the one that uses the source most is chosen instead of the first one declared.
- The rule `Default(d => d.X, null)` is applied. It used to be ignored and the source value was copied.
- A second `For` for the same pair keeps the rules it does not touch. `Ignore` wins over the other rules in the same `For`.
- Nested selectors such as `d => d.Address.City` and field selectors throw `ArgumentException`. The rule used to be applied to the wrong member or lost.
- Pairs of simple types such as `int` -> `decimal` throw instead of giving 0, and unsupported collections such as `HashSet` throw instead of coming back empty.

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
- Return.Map: `IReturnConverter<TSource, TDestination>` and `MapperConfiguration.Use` for your own conversion; `Use<User, UserDto>(u => (UserDto)u)` for your `explicit`/`implicit` operator.
- Return.Map: `WithLogging` writes the start, duration and failure of each conversion to `ILogger`. It does not write the content of the object, but a failure entry contains the exception's message. This adds a dependency on `Microsoft.Extensions.Logging.Abstractions`. If Return.Logging is also installed, a failed conversion appears in two entries: one for the conversion and one for the returned result.
- Return.Map: array and list mapping, pairs such as `int` -> `int?`, struct destinations, `Strict()` to report missing members, and `app.Services.UseReturnMapper()`.
- Symbol packages (`snupkg`).

### Documentation

- The README is now two files, Turkish (`README.md`) and English (`README.en.md`), both rewritten. Many examples in the old one did not compile: `Result.Ok("text")`, `Match`, `Tap`, `Ensure`, `WhenAllReturn` and the ASP.NET Core setup. Return.Validation had no section at all.
- Added `ROADMAP.md` and code images.
- The conclusions in `Benchmark.md` contradicted its own tables and now follow them. The measurements are from 2.0.0 and were not repeated with 2.1.0.
- The package description of Return.Map no longer mentions AutoMapper and Mapster adapters that were never in the package.
- The README and description of Return.Pure were rewritten; the "zero-overhead" and "fastest" claims are gone.
