# Return

[![NuGet](https://img.shields.io/nuget/v/TahaMucasiroglu.Return.svg)](https://www.nuget.org/packages/TahaMucasiroglu.Return)
[![Lisans](https://img.shields.io/github/license/tahamucasiroglu/Return.svg)](https://github.com/tahamucasiroglu/Return/blob/main/LICENSE)

[English](https://github.com/tahamucasiroglu/Return/blob/main/README.en.md) · [Sürüm notları](https://github.com/tahamucasiroglu/Return/blob/main/CHANGELOG.md) · [Yol haritası](https://github.com/tahamucasiroglu/Return/blob/main/ROADMAP.md)

Bir servis metodu aradığı kaydı bulamadı. Ne döndürsün?

`null` döndürürse çağıran nedenini bilemez, denetlemeyi unutursa da hata bambaşka bir yerde patlar. İstisna fırlatırsa "kayıt yok" gibi sıradan bir durum için her yere `try/catch` girer. `(bool, string, User)` döndürürse bir süre sonra her metodun kendi üçlüsü olur.

Return'de metot her zaman `IReturn` ya da `IReturn<T>` döndürür. İşin olup olmadığı, veri, mesaj, hata kodu ve varsa istisna aynı nesnenin içindedir. Controller, log ve test hep aynı şekle bakar.

![VS Code görünümünde kod: Find metodu kayıt varsa Result.Ok, yoksa Result.Fail döndürüyor. Terminalde iki satır var: "1: Ada" ve "99: Kaynak bulunamadı (1001)".](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/ilk-ornek.png)

```csharp
using Return.Abstract;
using Return.Extensions;
using Return.Factory;

var users = new List<User> { new(1, "Ada"), new(2, "Kemal") };

IReturn<User> Find(int id)
{
    var user = users.Find(u => u.Id == id);

    return user is null
        ? Result.Fail<User>(ReturnErrorCode.NotFound)
        : Result.Ok(user);
}

foreach (var id in new[] { 1, 99 })
{
    Console.WriteLine(Find(id).Match(
        onSuccess: user => $"{id}: {user!.Name}",
        onError: error => $"{id}: {error.Message} ({error.ErrorCode})"));
}

record User(int Id, string Name);
```

```text
1: Ada
99: Kaynak bulunamadı (1001)
```

"Kaynak bulunamadı" yazısı `NotFound` kodunun hazır mesajı. Sistem dili Türkçe olduğu için Türkçe geldi, başka dillerde İngilizcesi gelir.

## Kurulum

```bash
dotnet add package TahaMucasiroglu.Return
```

Çekirdek paket bununla gelir. Gerisini ihtiyacın oldukça eklersin:

| Paket | Ne işe yarar |
|---|---|
| `TahaMucasiroglu.Return` | `IReturn`, `Result`, zincir metotları, hata kodları |
| `TahaMucasiroglu.Return.AspNetCore` | Sonucu HTTP yanıtına çevirir, yakalanmayan istisnayı aynı biçimde döndürür |
| `TahaMucasiroglu.Return.Logging` | Başarısız sonuçları kendiliğinden `ILogger`'a yazar |
| `TahaMucasiroglu.Return.Validation` | Doğrulama kuralları; sonucu yine `IReturn<T>` |
| `TahaMucasiroglu.Return.Map` | Nesneyi DTO'ya çevirir; kendi dönüşümünü ya da Mapster'ı takabilirsin |
| `TahaMucasiroglu.Return.Pure` | Tek başına çalışan küçük sürüm; hata kodu, log ve dil desteği yok |

Paketler .NET 6, 7, 8, 9 ve 10 için derlenir.

Bu sayfa 2.1.0'ı anlatıyor. Baştaki rozet hâlâ 2.0.0 gösteriyorsa 2.1.0 henüz NuGet'e çıkmamıştır ve buradaki bazı parçalar indirdiğin pakette bulunmaz. 2.0'dan geçiyorsan önce [sürüm notlarına](https://github.com/tahamucasiroglu/Return/blob/main/CHANGELOG.md) bak: imzalar aynı kaldı ama bazı davranışlar değişti.

## Sonuç üretmek

```csharp
using Return.Abstract;
using Return.Factory;

Result.Ok();
Result.Ok(user);
Result.Ok(user, "Kayıt açıldı");

Result.Warn(user, "E-posta doğrulanmamış");

Result.Fail("Stok yok");
Result.Fail<User>(ReturnErrorCode.NotFound);
Result.Fail<User>("Kayıt okunamadı", exception);

Result.Critical("Veritabanına ulaşılamıyor", exception);
```

| Metot | `Status` | `Severity` | Ne zaman |
|---|---|---|---|
| `Ok` | `true` | `Success` | İş oldu |
| `Warn` | `true` | `Warning` | İş oldu ama bilinmesi gereken bir şey var |
| `Fail` | `false` | `Error` | İş olmadı |
| `Critical` | `false` | `Critical` | Sistem tarafında bir şey bozuk |

İki yerde dikkat et. Tek bir metin verirsen `Ok` onu veri değil mesaj sayar. Uyarıya sayı verirsen de sayı hata kodu değil veri olur:

```csharp
using Return.Abstract;
using Return.Factory;

IReturn message = Result.Ok("abc");                    // Message = "abc", veri yok
IReturn<string> data = Result.Ok<string>("abc");       // Data = "abc"

IReturn<int> number = Result.Warn(6001, "Stok az");    // Data = 6001
IReturn code = Result.Warn((ReturnErrorCode)6001, "Stok az");   // ErrorCode = 6001
```

Parça parça toplanan bir sonuç için `Result.Create()` var:

```csharp
using Return.Abstract;
using Return.Factory;

IReturn<User> result = Result.Create()
    .WithError("Bu işlem için yetkin yok")
    .WithErrorCode(ReturnErrorCode.Forbidden)
    .WithTraceId("a1b2")
    .WithContext("sayfa", "faturalar")
    .WithData(user)
    .Build();
```

## Sonucu okumak

| Alan | Anlamı |
|---|---|
| `Status` | İş oldu mu |
| `Severity` | `Success`, `Warning`, `Error` ya da `Critical` |
| `Message`, `ErrorCode`, `Exception` | Hatanın ayrıntısı; hepsi boş olabilir |
| `Context` | İzleme kimliği, zaman ve eklediğin bilgiler |
| `Data` | Yalnız `IReturn<T>`'de |
| `CheckStatusAndData` | İş oldu ve veri de dolu |

```csharp
using Return.Extensions;

var result = FindUser(1);

if (result.CheckStatusAndData)
    Console.WriteLine(result.Data.Name); // Ada

var age = FindAge(99).GetDataOrDefault(18);
Console.WriteLine(age); // 18
```

`CheckStatusAndData` denetiminden sonra derleyici `Data` için null uyarısı vermez.

## Adımları zincirlemek

Çoğu iş "bul, denetle, öde, numarasını ver" diye gider ve her adım başarısız olabilir. Zincirde ilk başarısız adımdan sonrası çalışmaz; hatanın mesajı, kodu ve önem düzeyi sona kadar taşınır.

![VS Code görünümünde kod: Pay metodu siparişi buluyor, Ensure ile tutarı denetliyor, Bind ile ödemeyi alıyor ve Map ile makbuz numarasını döndürüyor. Terminalde üç siparişin sonucu var: "1: R-1", "2: Sepet boş" ve "3: Kaynak bulunamadı".](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/zincir.png)

```csharp
using Return.Abstract;
using Return.Extensions;

IReturn<string> Pay(int orderId) =>
    FindOrder(orderId)
        .Ensure(order => order!.Total > 0, "Sepet boş")
        .Bind(order => Charge(order!))
        .Map(receipt => receipt!.Number);

foreach (var id in new[] { 1, 2, 3 })
{
    var result = Pay(id);
    Console.WriteLine($"{id}: {(result.Status ? result.Data : result.Message)}");
}
```

```text
1: R-1
2: Sepet boş
3: Kaynak bulunamadı
```

`FindOrder` ve `Charge` de `IReturn<T>` döndüren sıradan metotlar. Lambda'ya gelen değer `T?` tipinde olduğu için `!` var; başarılı sonucu veriyle döndürdüğünü bildiğin yerde yazarsın.

| Metot | Ne yapar |
|---|---|
| `Map` | Veriyi dönüştürür |
| `Bind` | `IReturn` döndüren bir sonraki adımı çağırır |
| `Ensure` | Koşul tutmazsa zinciri hatayla bitirir |
| `Tap`, `OnSuccess`, `OnWarning`, `OnError`, `OnCritical` | Araya iş sokar, sonucu değiştirmez |
| `Match`, `Switch` | Zinciri bitirip değer döndürür; `Switch` dört durumu ayırır |

Hepsinin `MapAsync`, `BindAsync`, `TapAsync` gibi async karşılığı var. `await` bir kez, en başta:

```csharp
using Return.Abstract;
using Return.Extensions;

IReturn<string> city = await FindUserAsync(1)
    .BindAsync(user => FindAddressAsync(user!.Id))
    .MapAsync(address => address!.City);

Console.WriteLine(city.Data); // Ankara

IReturn<List<User>> all = await new[] { FindUserAsync(1), FindUserAsync(2) }.CombineAllAsync();
Console.WriteLine(all.Data!.Count); // 2
```

Elinde hazır bir `IReturn` varken `OnSuccess`, `OnError` ya da `Tap`'e async lambda verme; bunlar `Action` alır, lambda beklenmeden akar gider. `OnSuccessAsync`, `OnErrorAsync` ve `TapAsync` bunun için var.

Birbirinden bağımsız sonuçları toplamak için `Result.Combine(a, b, c)` yeter. Biri bile başarısızsa sonuç başarısızdır, mesajlar birleşir.

## İstisnayı sonuca çevirmek

Dosya, veritabanı ya da dış servis istisna fırlatır. `Result.Try` onu yakalayıp başarısız bir sonuca koyar:

```csharp
using Return.Abstract;
using Return.Factory;

IReturn<string> text = Result.Try(() => Result.Ok<string>(File.ReadAllText("yok.txt")));

Console.WriteLine(text.Status); // False
Console.WriteLine(text.Exception?.GetType().Name); // FileNotFoundException
```

Lambda `IReturn` döndürmeli; elindeki metot düz değer döndürüyorsa örnekteki gibi `Result.Ok` ile sar. `Message` alanına istisnanın kendi iletisi yazılır ve bu ileti dosya yolu ya da sunucu adı içerebilir. Sonuç istemciye gidecekse kendi mesajını ver: `Result.Try(..., ex => Result.Fail<string>("Dosya okunamadı", ex))`. Async işler için `Result.TryAsync` var. İptal edilen iş `OperationCancelled` (5002), zaman aşımından gelen iptal `Timeout` (4003) koduyla döner.

## Hata kodları ve dil

`ReturnErrorCode` içindeki her kodun Türkçe ve İngilizce hazır mesajı var:

| Aralık | Kodlar |
|---|---|
| 1xxx | `NotFound`, `AlreadyExists`, `DataIsNull` |
| 2xxx | `ValidationError`, `InvalidFormat`, `InvalidRange`, `RequiredFieldMissing` |
| 3xxx | `Unauthorized`, `Forbidden`, `TokenExpired` |
| 4xxx | `DatabaseError`, `ConnectionFailed`, `Timeout`, `ServiceUnavailable` |
| 5xxx | `BusinessRuleViolation`, `OperationCancelled`, `Conflict` |
| 9001 | `Unknown` |

Kendi kodlarını da eklersin. Dili sistemden almak istemiyorsan açılışta sabitle:

```csharp
using Return.Factory;
using Return.Localization;

ReturnLocalization.Language = ReturnLanguage.Turkish;
ReturnLocalization.Register(new Dictionary<int, (string en, string tr)>
{
    [6001] = ("Payment failed", "Ödeme alınamadı"),
    [6002] = ("Insufficient balance", "Bakiye yetersiz")
});

Console.WriteLine(Result.Fail(6002).Message); // Bakiye yetersiz
```

İstenen dilde mesaj yoksa İngilizcesi kullanılır. `InvariantGlobalization` açıksa (Alpine tabanlı .NET imajlarında varsayılan budur) hazır mesajlar Türkçe seçsen de İngilizce gelir; Türkçesi için ICU gerekir.

## ASP.NET Core

Sonucu `ReturnResult` ile döndürürsün, durum kodunu ve JSON gövdesini o yazar. Hem minimal API'de hem controller'da çalışır.

![VS Code görünümünde kod: minimal API, kullanıcıyı ReturnResult ile döndürüyor. Terminalde curl çıktısı var: var olan kullanıcı için 200, olmayan için 404 ve hata kodu 1001.](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/minimal-api.png)

```csharp
using Return.AspNetCore.Extensions;
using Return.AspNetCore.Results;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReturnAspNetCore(o => o.MapErrorCodeToStatusCode = true);

var app = builder.Build();
app.UseReturnExceptionHandler();

app.MapGet("/users/{id}", (int id) => new ReturnResult<User>(FindUser(id)));

app.Run();
```

```text
$ curl -w " %{http_code}\n" localhost:5000/users/1
{"status":true,"message":null,"errorCode":null,"severity":"Success","data":{"id":1,"name":"Ada"}} 200

$ curl -w " %{http_code}\n" localhost:5000/users/99
{"status":false,"message":"Kaynak bulunamad\u0131","errorCode":1001,"severity":"Error","data":null} 404
```

(`\u0131` JSON'da `ı` demektir, istemci doğru okur.)

Durum kodu şöyle seçilir:

| Sonuç | HTTP |
|---|---|
| `Ok`, `Warn` | 200 |
| `Fail` | 500. `MapErrorCodeToStatusCode` açıksa koda göre: 1001 için 404, 1002 ve 5003 için 409, 2001–2004 için 400, 3001 ve 3003 için 401, 3002 için 403, 4003 için 504, 4004 için 503 |
| `Critical` | 503 |
| `new ReturnResult<User>(result, 202)` | Verdiğin kod |

Controller'dan `IReturn` döndürmek istiyorsan `AddReturnResults` ekle, `ReturnResult` yazman gerekmez:

```csharp
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.AspNetCore.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddReturnResults();

var app = builder.Build();
app.MapControllers();
app.Run();

[ApiController, Route("users")]
public class UsersController : ControllerBase
{
    [HttpGet("{id}")]
    public IReturn<User> Get(int id) => FindUser(id);
}
```

Action'da `Ok(result)` ya da `NotFound(result)` yazarsan o kod kullanılır, sonucun başarısız olması kodu değiştirmez.

`WithContext` ile eklediğin bilgiler de yanıtın `context` alanında istemciye gider. IP adresi ya da SQL gibi yalnız içeride kalması gereken bir şeyi oraya koyma.

Gövdeyi kendin kurmak istersen `result.ToResponse()` aynı alanları bir sözlük olarak verir: `Ok(result.ToResponse())`.

`UseReturnExceptionHandler` yakalanmayan istisnayı loglar ve istemciye aynı biçimde, genel bir mesajla döndürür. İstisnanın iletisi sunucu adı ya da dosya yolu içerebildiği için yanıta girmez; geliştirirken görmek istersen `IncludeExceptionDetails = true` yaz. Başka mesaj ya da kod gerekiyorsa `CustomExceptionMapper` ve `StatusCodeMapper` seçeneklerine bak.

`UseReturnResponse` ise yalnız `HttpContext.Items[ReturnResponseMiddleware.ItemKey]` içine kendin koyduğun sonucu yazar. Action'dan dönen sonuç için ona ihtiyacın yok.

## Loglama

```csharp
using Return.Logging;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReturnLogging();
```

Bu satırdan sonra üretilen her `Fail` ve `Critical` loga düşer, servislere log kodu yazmazsın. `Ok` ve `Warn` varsayılan olarak yazılmaz. Kayıtlar `Microsoft.Extensions.Logging` üzerinden gider; Serilog ya da başka bir sağlayıcı kullanıyorsan ona ulaşır.

```csharp
using Return.Abstract;
using Return.Logging;

builder.Services.AddReturnLogging(o =>
{
    o.AutoLogMinSeverity = Severity.Warning;   // uyarılar da yazılsın
    o.Language = LogLanguage.Turkish;
    o.Template = "{Message} (kod: {ErrorCode})";
    o.Filter = result => result.ErrorCode != (int)ReturnErrorCode.NotFound;
});
```

Bu ayarla `Result.Fail(ReturnErrorCode.Timeout)` konsolda şöyle görünür:

```text
fail: Return[0]
      Return işlemi başarısız oldu. Tip: ErrorReturn, Mesaj: İşlem zaman aşımına uğradı (kod: 4003)
```

Bilmen iyi olacak üç şey:

- Loglama uygulama başlayınca devreye girer. `app.Run()` öncesinde ve host kullanmayan konsol uygulamalarında kayıt oluşmaz.
- Tek bir sonucu elle yazmak için `result.Log()` var (`using Return.Logging`).
- `IncludeData = true` ve kalıpta `{Data}` varsa verinin kendisi loga yazılır. Kişisel veri taşıyan bir projede açmadan önce iki kez düşün.

Log dışında bir iş yapacaksan, sayaç tutmak ya da hata izleme servisine göndermek gibi, aynı kancaya kendin de bağlanabilirsin:

```csharp
using Return.Factory;
using Return.Hooks;

var failures = 0;
ReturnHooks.OnCreated += result => { if (!result.Status) failures++; };

Result.Ok();
Result.Fail("Stok yok");
Console.WriteLine(failures); // 1
```

## Doğrulama

```csharp
using Return.Validation;

var result = Validation.Validate(new SignUp("", 15), v => v
    .RuleFor(x => x.Email.Contains('@'), "E-posta geçersiz")
    .RuleFor(x => x.Age >= 18, "Yaş en az 18 olmalı"));

Console.WriteLine($"{result.ErrorCode}: {result.Message}");

record SignUp(string Email, int Age);
```

```text
2001: E-posta geçersiz | Yaş en az 18 olmalı
```

Bütün kurallar çalışır, tutmayanların mesajı birleşir. Zincirin içinde de kullanılır: `FindOrder(1).Validate(v => v.RuleFor(...)).Map(...)`.

Kuralları sınıfın üstüne `[Required]` gibi özniteliklerle yazdıysan yalnız nesneyi ver. İç içe nesnelere ve listelere de insin istersen bunu ayrıca söylemen gerekir:

```csharp
using Return.Validation;

var flat = Validation.Validate(form);
var deep = new DataAnnotationsValidator<SignUpForm>(recursive: true).Validate(form);
```

Listede geçenlerle kalanlar ayrı ayrı gelir, yani hatalı satırları ayıklayıp gerisini kaydedebilirsin:

```csharp
using Return.Validation;

var list = Validation.ValidateList(new[] { 5, -2, 8 }, v => v.RuleFor(x => x > 0, "Sıfırdan büyük olmalı"));

Console.WriteLine(list.Status); // False
Console.WriteLine(string.Join(", ", list.Data!.ValidItems)); // 5, 8
Console.WriteLine(list.Data.InvalidItems[0]); // InvalidItem { Item = -2, Errors = Sıfırdan büyük olmalı }
```

Dışarıdan gelen bir enum değerinin gerçekten tanımlı olduğunu `Validation.ValidateEnum(value)` denetler.

## Dönüştürme

`Return.Map` başarılı sonucun içindeki nesneyi başka bir türe çevirir. Mesaj, uyarı, hata kodu ve bağlam yeni sonuca geçer; başarısız sonuç dönüştürülmeden ilerler.

```csharp
using Return.Abstract;
using Return.Map.Extensions;

IReturn<UserDto> dto = FindUser(1).Map<User, UserDto>();
IReturn<List<UserDto>> list = FindUsers().Map<List<User>, List<UserDto>>();
```

Üyeler ada göre eşleşir. Karşılığı olmayan ya da türü tutmayan üyeye (`int` -> `long`, `Address` -> `AddressDto`) dokunulmaz, başlangıç değeri neyse o kalır. Böyle bir üyenin sessizce kaçmasını istemiyorsan `Strict()` ekle; eksik üyeleri adıyla sayan bir hata alırsın.

Dönüşüm sırasında istisna çıkarsa `Map` onu fırlatmaz, `Exception` alanı dolu ve başarısız bir sonuç döndürür.

### Kurallar

```csharp
using Return.Map.DependencyInjection;

builder.Services.AddReturnMapper(c => c
    .For<Customer, CustomerDto>(m => m
        .Map(d => d.FullName, s => s.FirstName + " " + s.LastName)
        .Map(d => d.City, s => s.Address.City)
        .Default(d => d.Role, "Üye")
        .Ignore(d => d.InternalNote)));
```

`Default` verdiğin nesneyi bütün sonuçlarda paylaşır. Liste gibi sonradan değişebilen bir varsayılan için `.Map(d => d.Tags, s => new List<string>())` yaz.

### Kendi dönüşümün

Dönüşümü elle yazmayı seviyorsan kütüphane yolundan çekilir. Sınıfındaki `explicit` ya da `implicit` operatörü `Use` ile tanıtman yeter. Üstüne `WithLogging` eklersen her dönüşümün ne zaman başladığı, ne kadar sürdüğü ve patladıysa neden patladığı loga düşer.

![VS Code görünümünde kod: User sınıfındaki explicit operatör Use ile kaydediliyor, WithLogging dönüşümü logluyor. Terminalde dönüşümün başladığını ve kaç milisaniye sürdüğünü gösteren iki log kaydı, altında "Ada Lovelace" yazısı var.](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/kendi-donusumun.png)

```csharp
using Microsoft.Extensions.Logging;
using Return.Factory;
using Return.Map.Configuration;
using Return.Map.Extensions;
using Return.Map.Mapping;

using var logs = LoggerFactory.Create(b => b.AddConsole().SetMinimumLevel(LogLevel.Debug));

ReturnMappingExtensions.Configure(
    new ReturnMapper(new MapperConfiguration().Use<User, UserDto>(user => (UserDto)user))
        .WithLogging(logs.CreateLogger("Mapping")));

var dto = Result.Ok(new User("Ada", "Lovelace")).Map<User, UserDto>();
Console.WriteLine(dto.Data!.FullName);

record UserDto(string FullName);

record User(string First, string Last)
{
    public static explicit operator UserDto(User user) => new($"{user.First} {user.Last}");
}
```

```text
dbug: Mapping[0]
      Mapping User -> UserDto started
dbug: Mapping[0]
      Mapping User -> UserDto finished in 4.674 ms
Ada Lovelace
```

Web projesinde `AddConsole` hazır gelir, konsol uygulamasında `Microsoft.Extensions.Logging.Console` paketini eklersin. Süre uygulamanın ilk dönüşümüne ait, içinde .NET'in kodu ilk kez derlemesi de var; sonrakiler çok daha kısa sürer. Loga nesnenin içeriği değil türlerin adı yazılır; dönüşüm patlarsa istisna da iletisiyle birlikte yazılır, yani iletiye koyduğun veri loga girer. Başladı ve bitti satırları `Debug` düzeyindedir, hata her zaman `Error` düzeyinde yazılır.

Operatör kendiliğinden bulunmaz, `Use` satırı gerekir. Kaydettiğin dönüşüm liste öğelerinde ve türü tutmayan üyelerde de çalışır. Tek seferlik iş için kayda bile gerek yok: `result.Map(user => (UserDto)user!)` (`using Return.Extensions`). Bu kısa yol istisnayı yakalamaz ve loglamaz.

Operatörü sınıfa koymak istemiyorsan ya da dönüşümün başka bir servise ihtiyacı varsa ayrı bir sınıf yaz. ASP.NET Core'da kaydı şöyle:

```csharp
using Return.Map.Abstract;
using Return.Map.Configuration;
using Return.Map.DependencyInjection;
using Return.Map.Extensions;
using Return.Map.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<OrderConverter>();
builder.Services.AddSingleton<IReturnMapper>(sp =>
    new ReturnMapper(new MapperConfiguration().Use(sp.GetRequiredService<OrderConverter>()))
        .WithLogging(sp.GetRequiredService<ILogger<ReturnMapper>>()));

var app = builder.Build();
app.Services.UseReturnMapper();
app.Run();

public class OrderConverter : IReturnConverter<Order, OrderDto>
{
    public OrderDto Convert(Order order) => new() { Number = $"TR-{order.Id}" };
}
```

`result.Map<,>()` süreç genelinde tek eşleyici kullanır. Eşleyiciyi böyle DI'dan veriyorsan `UseReturnMapper()` satırını unutma, yoksa varsayılan eşleyici çalışır. `AddReturnMapper(c => ...)` kullandıysan bu satır gerekmez.

### Mapster

Bütün dönüşümü bir kütüphaneye bırakacaksan [Mapster](https://github.com/MapsterMapper/Mapster) iyi bir seçim. `Return.Map` ona bağımlı değil; paketi sen eklersin, arada şu kadar kod olur:

```csharp
using Mapster;
using Return.Map.Abstract;
using Return.Map.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReturnMapper<MapsterReturnMapper>();

var app = builder.Build();
app.Services.UseReturnMapper();
app.Run();

public sealed class MapsterReturnMapper : IReturnMapper
{
    public TDestination Map<TSource, TDestination>(TSource source) => source.Adapt<TDestination>();
}
```

AutoMapper da aynı yolla takılır (`_mapper.Map<TSource, TDestination>(source)`). 15.0 sürümünden beri MIT lisanslı değil, eklemeden önce lisansına bak.

## Return.Pure

Hata kodu, önem düzeyi, bağlam ve log istemiyorsan `Return.Pure` yalnız `Status`, `Message`, `Exception` ve `Data` taşır. Ana pakete bağlı değildir, ad alanları da ayrıdır (`Return.Pure.Factory`).

```csharp
using Return.Pure.Abstract;
using Return.Pure.Factory;

IReturn<int> Parse(string text) =>
    int.TryParse(text, out var number) ? Result.Ok(number) : Result.Fail<int>($"'{text}' sayı değil");

Console.WriteLine(Parse("42").Data); // 42
Console.WriteLine(Parse("abc").Message); // 'abc' sayı değil
```

Zincir metotları ve `Try` burada yok, `Result` yalnız `Ok` ve `Fail` sunar.

## Struct tipler

`Return.Structs` içinde aynı dört sonucun struct hâli var: `new SuccessReturnStruct<int>(5)` gibi. Çok sık çağrılan bir yerde heap'te nesne oluşmasın istersen kullanırsın. `IReturn` değişkenine atadığın anda kutulanır ve bu fark kaybolur. Struct sonuçlar kancayı tetiklemez, yani kendiliğinden loglanmaz.

## Örnekler ve ölçümler

[Test](https://github.com/tahamucasiroglu/Return/tree/main/Test) klasöründe aynı küçük blog uygulamasının 18 hâli var: AutoMapper, Mapster ya da yerleşik eşleyici; Serilog, Microsoft.Extensions.Logging ya da logsuz; Return ya da Return.Pure. Çalıştırmak için SQL Server LocalDB gerekir. AutoMapper kullanan örnekler, bilinen güvenlik açıkları olan 13.0.1 sürümünde duruyor; oradan kopyalarken sürümü kendin seç.

[Benchmark.md](https://github.com/tahamucasiroglu/Return/blob/main/Benchmark.md) içindeki süreler 2.0.0 ile ölçüldü. 2.1'de eşleyici, zincir metotları ve loglama değişti, ölçümler yinelenmedi. Fikir verir ama 2.1'in rakamı diye okuma.

Testler için .NET 10 SDK ve .NET 8 çalışma zamanı gerekir:

```bash
dotnet test Return.sln
```

## Lisans

[MIT](https://github.com/tahamucasiroglu/Return/blob/main/LICENSE)
