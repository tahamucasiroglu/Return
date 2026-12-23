# Yol Haritası

[English](#roadmap)

Neyin bittiği, sırada neyin düşünüldüğü ve neyin bilerek yapılmadığı. Tarih yok, çünkü tutulamayabilecek bir söz vermektense hiç vermemek daha doğru.

## Yapılanlar

**1.0** tek paketti: `IReturn`, `IReturn<T>` ve temel sonuç tipleri.

**2.0** kütüphaneyi altı pakete çıkardı: dört önem düzeyi, `Result` fabrikası, zincir metotları ve async karşılıkları, `Try`, hata kodları ile Türkçe ve İngilizce mesajlar, `Return.AspNetCore`, `Return.Logging`, `Return.Validation`, `Return.Map` ve `Return.Pure`.

**2.1** yeni özellikten çok onarım sürümü. 2.0'ın testleri birçok yere bakmıyordu; paketler tek tek gözden geçirilince epey hata çıktı. Öne çıkanlar:

- Zincirde kaybolan hata kodu, önem düzeyi ve bağlam artık taşınıyor.
- `AddReturnMapper` uygulamayı kilitlemiyor, verilen kurallar gerçekten uygulanıyor.
- Yakalanmayan istisnanın iletisi istemciye gitmiyor, loga yazılıyor.
- Kendi `explicit`/`implicit` operatörünü ya da dönüştürücü sınıfını `Return.Map`'e takabiliyor ve her dönüşümü loglayabiliyorsun.
- Test sayısı arttı, `Return.AspNetCore`'un ilk testleri yazıldı.
- Belgedeki örnekler derlenip çalıştırılarak yeniden yazıldı.

Tam liste [sürüm notlarında](CHANGELOG.md). 2.1.0 yayınlanana kadar NuGet'teki sürüm 2.0.0.

## Düşünülenler

Bunlar 2.x içinde, var olan kodu bozmadan eklenebilecek işler. Sıra kesin değil.

**Doğrulama**

- Veritabanına bakması gereken kurallar için async doğrulama ("bu e-posta kayıtlı mı").
- Hataları tek metin yerine alan alan veren bir liste. Şimdi mesajlar ` | ` ile birleşiyor, form ekranında ayırmak zor.

**ASP.NET Core**

- `application/problem+json` çıktısı isteyenler için bir seçenek.
- `ReturnResult`'ın OpenAPI (Swagger) belgesinde doğru görünmesi. Şu an yanıtın şekli belgeye yansımıyor.

**Loglama**

- Host kullanmayan konsol uygulamalarında elle başlatma. Bugün `AddReturnLogging` yalnız host ile çalışıyor.
- Async log kuyruğuna üst sınır. Log hedefi yavaşlarsa kuyruk bellekte büyüyor.

**Dönüştürme**

- `For` ile yazılan kuralın iç içe nesnelerde de geçerli olması. Şimdilik `Use` ya da `.Map(d => d.City, s => s.Address.City)` gerekiyor.
- `int` -> `long` gibi kayıpsız sayı dönüşümleri.

**Çekirdek**

- Düz değer döndüren metodu sarmadan çağırabilmek için `TryValue(() => GetUser(id))` benzeri bir metot.

**Projenin kendisi**

- Testlerin GitHub'da her değişiklikte kendiliğinden çalışması.
- README örneklerinin testlerle birlikte derlenmesi. Bu sürümde elle yapıldı; otomatik olmazsa bir gün yine bozulur.
- Ölçümlerin 2.1 ile ve BenchmarkDotNet kullanarak yinelenmesi.
- Eskiden listede duran komut satırı aracı fikri (`dotnet return init`). Ne işe yarayacağı netleşmedi, şimdilik fikir olarak duruyor.

## 3.0'a kalanlar

Var olan kodu kıracağı için 2.x'e girmeyecek işler:

- Desteği biten .NET sürümlerini bırakmak.
- `Result.Ok("metin")` yazınca metnin veri değil mesaj sayılması. Çok kişinin takılacağı bir yer ama değiştirmek çalışan kodu sessizce bozar.
- Hata kodundan HTTP durumuna geçişin (1001 için 404 gibi) varsayılan olarak açık gelmesi.

## Bilerek yapılmayanlar

- **AutoMapper ya da Mapster'a bağımlılık.** `IReturnMapper` ile kısa bir sınıf yazıp takabiliyorsun; sürümü ve lisansı sen seçiyorsun.
- **Operatörleri kendiliğinden bulmak.** `Return.Map` sınıfındaki `explicit` operatörü haber vermeden kullansaydı, 2.0'dan geçen birinin sonuçları sessizce değişirdi. Tek satırlık `Use` bilerek var.

Eksik ya da yanlış bir şey görürsen [issue aç](https://github.com/tahamucasiroglu/Return/issues).

---

# Roadmap

[Türkçe](#yol-haritası)

What is done, what is being considered next, and what is left out on purpose. There are no dates, because no promise is better than one that may not be kept.

## Done

**1.0** was a single package: `IReturn`, `IReturn<T>` and the basic result types.

**2.0** grew it into six packages: four severity levels, the `Result` factory, chaining with async counterparts, `Try`, error codes with English and Turkish messages, `Return.AspNetCore`, `Return.Logging`, `Return.Validation`, `Return.Map` and `Return.Pure`.

**2.1** is a repair release more than a feature release. The tests of 2.0 left many places unchecked, and going through the packages one by one turned up quite a few bugs. The main points:

- The error code, severity and context no longer get lost in a chain.
- `AddReturnMapper` no longer hangs the application, and the rules you give it are really applied.
- The message of an unhandled exception goes to the log and not to the client.
- You can plug your own `explicit`/`implicit` operator or converter class into `Return.Map` and log every conversion.
- There are more tests, including the first ones for `Return.AspNetCore`.
- The examples in the documentation were rewritten, compiled and run.

The full list is in the [release notes](CHANGELOG.md#release-notes). Until 2.1.0 is published, the version on NuGet is 2.0.0.

## Being considered

These can be added within 2.x without breaking existing code. The order is not fixed.

**Validation**

- Async validation for rules that have to ask the database ("is this email taken").
- A list of errors per field instead of one text. Messages are joined with ` | ` today, which is hard to take apart in a form.

**ASP.NET Core**

- An option for `application/problem+json` output.
- `ReturnResult` showing up correctly in the OpenAPI (Swagger) document. The shape of the response is not described there yet.

**Logging**

- A way to start it by hand in console apps without a host. `AddReturnLogging` only works with a host today.
- An upper limit for the async log queue. If the log target slows down, the queue grows in memory.

**Mapping**

- Rules written with `For` applying to nested objects too. For now you need `Use` or `.Map(d => d.City, s => s.Address.City)`.
- Lossless number conversions such as `int` -> `long`.

**Core**

- Something like `TryValue(() => GetUser(id))` for methods that return a plain value, so that you do not have to wrap it.

**The project itself**

- Tests running on GitHub for every change.
- README examples compiled together with the tests. It was done by hand for this release, and what is not automatic breaks again one day.
- Measuring again with 2.1, using BenchmarkDotNet.
- The command line tool from the old list (`dotnet return init`). It never became clear what it should do, so for now it stays an idea.

## Left for 3.0

These would break existing code, so they will not go into 2.x:

- Dropping .NET versions that are out of support.
- `Result.Ok("text")` treating the text as the message and not the data. Many people will trip over it, but changing it would silently break working code.
- Having the step from error code to HTTP status (404 for 1001 and so on) on by default.

## Left out on purpose

- **Depending on AutoMapper or Mapster.** You can plug either one in with a short class that implements `IReturnMapper`, and the version and the license stay your choice.
- **Finding operators automatically.** If `Return.Map` used the `explicit` operator on your class without being told, results would silently change for people coming from 2.0. The one-line `Use` is there on purpose.

If you see something missing or wrong, [open an issue](https://github.com/tahamucasiroglu/Return/issues).
