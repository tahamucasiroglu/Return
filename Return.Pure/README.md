# Return.Pure

[English](https://github.com/tahamucasiroglu/Return/blob/main/README.en.md#returnpure) · [Ana paket](https://github.com/tahamucasiroglu/Return) · [Sürüm notları](https://github.com/tahamucasiroglu/Return/blob/main/CHANGELOG.md)

Bir metodun "oldu" ya da "olmadı" dediğini istisna fırlatmadan döndürmek için dört alan: `Status`, `Message`, `Exception` ve `Data`. Başka paket istemez. .NET 6, 7, 8, 9 ve 10 için derlenir.

```bash
dotnet add package TahaMucasiroglu.Return.Pure
```

```csharp
using Return.Pure.Abstract;
using Return.Pure.Factory;

IReturn<int> Parse(string text) =>
    int.TryParse(text, out var number) ? Result.Ok(number) : Result.Fail<int>($"'{text}' sayı değil");

foreach (var text in new[] { "42", "abc" })
{
    var result = Parse(text);
    Console.WriteLine(result.Status ? $"Sayı: {result.Data}" : $"Hata: {result.Message}");
}
```

```text
Sayı: 42
Hata: 'abc' sayı değil
```

Bir yerde dikkat et: tek bir metin verirsen `Ok` onu veri değil mesaj sayar. Metni veri olarak döndürmek için tipi yaz:

```csharp
using Return.Pure.Factory;

Console.WriteLine(Result.Ok("abc").Message);        // abc
Console.WriteLine(Result.Ok<string>("abc").Data);   // abc
```

Hata kodu, önem düzeyi, zincir metotları, `Try`, loglama ve ASP.NET Core desteği burada yok; hepsi [TahaMucasiroglu.Return](https://github.com/tahamucasiroglu/Return) paketinde. Tip adları aynı ama ad alanları ayrı (`Return.Pure.*`), iki paketin sonuçları birbirinin yerine geçmez.

---

## English

Four fields to say "it worked" or "it did not" without throwing: `Status`, `Message`, `Exception` and `Data`. It needs no other package and is built for .NET 6, 7, 8, 9 and 10.

```csharp
using Return.Pure.Abstract;
using Return.Pure.Factory;

IReturn<int> Parse(string text) =>
    int.TryParse(text, out var number) ? Result.Ok(number) : Result.Fail<int>($"'{text}' is not a number");

foreach (var text in new[] { "42", "abc" })
{
    var result = Parse(text);
    Console.WriteLine(result.Status ? $"Number: {result.Data}" : $"Error: {result.Message}");
}
```

```text
Number: 42
Error: 'abc' is not a number
```

One thing to watch: with a single text, `Ok` treats it as the message and not as the data. Write the type to return the text as data: `Result.Ok<string>("abc")`.

Error codes, severity, chaining, `Try`, logging and ASP.NET Core support are not here; they are in [TahaMucasiroglu.Return](https://github.com/tahamucasiroglu/Return). The type names are the same but the namespaces differ (`Return.Pure.*`), so results of the two packages are not interchangeable.
