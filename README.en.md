# Return

[![NuGet](https://img.shields.io/nuget/v/TahaMucasiroglu.Return.svg)](https://www.nuget.org/packages/TahaMucasiroglu.Return)
[![License](https://img.shields.io/github/license/tahamucasiroglu/Return.svg)](https://github.com/tahamucasiroglu/Return/blob/main/LICENSE)

[Türkçe](https://github.com/tahamucasiroglu/Return/blob/main/README.md) · [Release notes](https://github.com/tahamucasiroglu/Return/blob/main/CHANGELOG.md#release-notes) · [Roadmap](https://github.com/tahamucasiroglu/Return/blob/main/ROADMAP.md#roadmap)

A service method could not find the record it was asked for. What should it return?

If it returns `null`, the caller cannot tell why, and if they forget to check, the error shows up somewhere else entirely. If it throws, an ordinary "no such record" puts a `try/catch` everywhere. If it returns `(bool, string, User)`, sooner or later every method has its own version of that tuple.

With Return, a method always returns `IReturn` or `IReturn<T>`. Whether it worked, the data, the message, the error code and the exception, if there was one, are all on the same object. Your controller, your log and your tests look at one shape.

![Code in a VS Code style window: the Find method returns Result.Ok when the record exists and Result.Fail when it does not. The terminal shows two lines: "1: Ada" and "99: Resource not found (1001)".](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/ilk-ornek.en.png)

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
99: Resource not found (1001)
```

"Resource not found" is the built-in message of the `NotFound` code. On a Turkish system you get the Turkish text, on any other the English one.

## Installing

```bash
dotnet add package TahaMucasiroglu.Return
```

That is the core. Add the others when you need them:

| Package | What it is for |
|---|---|
| `TahaMucasiroglu.Return` | `IReturn`, `Result`, chaining, error codes |
| `TahaMucasiroglu.Return.AspNetCore` | Turns a result into an HTTP response, and unhandled exceptions into the same shape |
| `TahaMucasiroglu.Return.Logging` | Writes failed results to `ILogger` on its own |
| `TahaMucasiroglu.Return.Validation` | Validation rules that also give you an `IReturn<T>` |
| `TahaMucasiroglu.Return.Map` | Converts an object to a DTO; you can plug in your own conversion or Mapster |
| `TahaMucasiroglu.Return.Pure` | A small stand-alone version without error codes, logging or languages |

The packages are built for .NET 6, 7, 8, 9 and 10.

This page describes 2.1.0. If the badge at the top still says 2.0.0, then 2.1.0 is not on NuGet yet and some of what you read here is missing from the package you download. If you are coming from 2.0, read the [release notes](https://github.com/tahamucasiroglu/Return/blob/main/CHANGELOG.md#release-notes) first: the signatures are the same, but some behaviour changed.

## Creating a result

```csharp
using Return.Abstract;
using Return.Factory;

Result.Ok();
Result.Ok(user);
Result.Ok(user, "Account created");

Result.Warn(user, "Email is not verified");

Result.Fail("Out of stock");
Result.Fail<User>(ReturnErrorCode.NotFound);
Result.Fail<User>("Could not read the record", exception);

Result.Critical("Cannot reach the database", exception);
```

| Method | `Status` | `Severity` | When |
|---|---|---|---|
| `Ok` | `true` | `Success` | It worked |
| `Warn` | `true` | `Warning` | It worked, but there is something to know |
| `Fail` | `false` | `Error` | It did not work |
| `Critical` | `false` | `Critical` | Something on the system side is broken |

Watch out for two things. If you pass a single string, `Ok` takes it as the message, not the data. If you pass a number to a warning, it becomes the data, not the error code:

```csharp
using Return.Abstract;
using Return.Factory;

IReturn message = Result.Ok("abc");                    // Message = "abc", no data
IReturn<string> data = Result.Ok<string>("abc");       // Data = "abc"

IReturn<int> number = Result.Warn(6001, "Low stock");  // Data = 6001
IReturn code = Result.Warn((ReturnErrorCode)6001, "Low stock");   // ErrorCode = 6001
```

For a result you put together piece by piece there is `Result.Create()`:

```csharp
using Return.Abstract;
using Return.Factory;

IReturn<User> result = Result.Create()
    .WithError("You are not allowed to do this")
    .WithErrorCode(ReturnErrorCode.Forbidden)
    .WithTraceId("a1b2")
    .WithContext("page", "invoices")
    .WithData(user)
    .Build();
```

## Reading a result

| Member | Meaning |
|---|---|
| `Status` | Did it work |
| `Severity` | `Success`, `Warning`, `Error` or `Critical` |
| `Message`, `ErrorCode`, `Exception` | Details of the failure; any of them can be null |
| `Context` | Trace id, timestamp and whatever you attached |
| `Data` | Only on `IReturn<T>` |
| `CheckStatusAndData` | It worked and the data is there |

```csharp
using Return.Extensions;

var result = FindUser(1);

if (result.CheckStatusAndData)
    Console.WriteLine(result.Data.Name); // Ada

var age = FindAge(99).GetDataOrDefault(18);
Console.WriteLine(age); // 18
```

Once you have checked `CheckStatusAndData`, the compiler no longer warns that `Data` may be null.

## Chaining steps

Most work goes "find it, check it, charge it, return the number", and every step can fail. In a chain nothing runs after the first failed step, and its message, code and severity are carried to the end.

![Code in a VS Code style window: the Pay method finds the order, checks the total with Ensure, charges it with Bind and returns the receipt number with Map. The terminal shows the result of three orders: "1: R-1", "2: Cart is empty" and "3: Resource not found".](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/zincir.en.png)

```csharp
using Return.Abstract;
using Return.Extensions;

IReturn<string> Pay(int orderId) =>
    FindOrder(orderId)
        .Ensure(order => order!.Total > 0, "Cart is empty")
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
2: Cart is empty
3: Resource not found
```

`FindOrder` and `Charge` are ordinary methods that return `IReturn<T>` too. The lambda receives a `T?`, which is why the `!` is there; write it where you know a successful result always comes with data.

| Method | What it does |
|---|---|
| `Map` | Converts the data |
| `Bind` | Calls the next step, which returns an `IReturn` itself |
| `Ensure` | Ends the chain with an error when the condition does not hold |
| `Tap`, `OnSuccess`, `OnWarning`, `OnError`, `OnCritical` | Do something on the side and leave the result alone |
| `Match`, `Switch` | End the chain and return a value; `Switch` tells all four states apart |

All of them have an async counterpart such as `MapAsync`, `BindAsync` and `TapAsync`. One `await` at the front is enough:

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

When you already hold an `IReturn`, do not pass an async lambda to `OnSuccess`, `OnError` or `Tap`. They take an `Action`, so nobody waits for the lambda. Use `OnSuccessAsync`, `OnErrorAsync` and `TapAsync` instead.

To gather results that do not depend on each other, call `Result.Combine(a, b, c)`. If one of them failed the combined result is a failure, and the messages are joined.

## Turning an exception into a result

Files, databases and remote services throw. `Result.Try` catches the exception and puts it in a failed result:

```csharp
using Return.Abstract;
using Return.Factory;

IReturn<string> text = Result.Try(() => Result.Ok<string>(File.ReadAllText("missing.txt")));

Console.WriteLine(text.Status); // False
Console.WriteLine(text.Exception?.GetType().Name); // FileNotFoundException
```

The lambda has to return an `IReturn`. If your method returns a plain value, wrap it in `Result.Ok` as above. `Message` holds the exception's own message, which can contain a file path or a server name. If the result goes to a client, give your own: `Result.Try(..., ex => Result.Fail<string>("Could not read the file", ex))`. `Result.TryAsync` does the same for async work. A cancelled operation comes back with `OperationCancelled` (5002), and one cancelled by a timeout with `Timeout` (4003).

## Error codes and languages

Every code in `ReturnErrorCode` has a built-in message in English and Turkish:

| Range | Codes |
|---|---|
| 1xxx | `NotFound`, `AlreadyExists`, `DataIsNull` |
| 2xxx | `ValidationError`, `InvalidFormat`, `InvalidRange`, `RequiredFieldMissing` |
| 3xxx | `Unauthorized`, `Forbidden`, `TokenExpired` |
| 4xxx | `DatabaseError`, `ConnectionFailed`, `Timeout`, `ServiceUnavailable` |
| 5xxx | `BusinessRuleViolation`, `OperationCancelled`, `Conflict` |
| 9001 | `Unknown` |

You can add your own codes. If you do not want the language to come from the system, fix it at startup:

```csharp
using Return.Factory;
using Return.Localization;

ReturnLocalization.Language = ReturnLanguage.English;
ReturnLocalization.Register(new Dictionary<int, (string en, string tr)>
{
    [6001] = ("Payment failed", "Ödeme alınamadı"),
    [6002] = ("Insufficient balance", "Bakiye yetersiz")
});

Console.WriteLine(Result.Fail(6002).Message); // Insufficient balance
```

A message that does not exist in the requested language falls back to English. With `InvariantGlobalization` on, which is the default in the Alpine based .NET images, the built-in messages stay in English even if you ask for Turkish; Turkish needs ICU.

## ASP.NET Core

You return the result in a `ReturnResult` and it writes the status code and the JSON body. It works in minimal APIs and in controllers.

![Code in a VS Code style window: a minimal API returns the user with ReturnResult. The terminal shows curl output: 200 for an existing user, 404 with error code 1001 for a missing one.](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/minimal-api.en.png)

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
{"status":false,"message":"Resource not found","errorCode":1001,"severity":"Error","data":null} 404
```

This is how the status code is chosen:

| Result | HTTP |
|---|---|
| `Ok`, `Warn` | 200 |
| `Fail` | 500. With `MapErrorCodeToStatusCode` on it depends on the code: 404 for 1001, 409 for 1002 and 5003, 400 for 2001–2004, 401 for 3001 and 3003, 403 for 3002, 504 for 4003, 503 for 4004 |
| `Critical` | 503 |
| `new ReturnResult<User>(result, 202)` | The code you passed |

If you would rather return an `IReturn` straight from a controller, add `AddReturnResults` and skip `ReturnResult`:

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

If an action returns `Ok(result)` or `NotFound(result)`, that code is used; a failed result does not change it.

Whatever you attach with `WithContext` also goes to the client, in the `context` field of the response. Do not put anything there that should stay inside, such as an IP address or a SQL statement.

If you want to build the body yourself, `result.ToResponse()` gives you the same fields as a dictionary: `Ok(result.ToResponse())`.

`UseReturnExceptionHandler` logs an unhandled exception and answers the client in the same shape with a generic message. The exception's own message can contain a server name or a file path, so it is left out of the response; set `IncludeExceptionDetails = true` if you want to see it while developing. When you need another message or status code, look at the `CustomExceptionMapper` and `StatusCodeMapper` options.

`UseReturnResponse` only writes a result that you put in `HttpContext.Items[ReturnResponseMiddleware.ItemKey]` yourself. You do not need it for results returned from an action.

## Logging

```csharp
using Return.Logging;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReturnLogging();
```

From here on every `Fail` and `Critical` ends up in the log and your services contain no logging code. `Ok` and `Warn` are not written by default. The entries go through `Microsoft.Extensions.Logging`, so Serilog or any other provider you use receives them.

```csharp
using Return.Abstract;
using Return.Logging;

builder.Services.AddReturnLogging(o =>
{
    o.AutoLogMinSeverity = Severity.Warning;   // write warnings too
    o.Template = "{Message} (code: {ErrorCode})";
    o.Filter = result => result.ErrorCode != (int)ReturnErrorCode.NotFound;
});
```

With these settings `Result.Fail(ReturnErrorCode.Timeout)` looks like this on the console:

```text
fail: Return[0]
      Return operation failed. Type: ErrorReturn, Message: Operation timed out (code: 4003)
```

Three things worth knowing:

- Logging starts with the application. Nothing is written before `app.Run()`, or in a console app that does not use a host.
- To log a single result by hand, call `result.Log()` (`using Return.Logging`).
- With `IncludeData = true` and `{Data}` in the template, the data itself is written to the log. Think twice before you turn that on in a project that holds personal data.

If you want to do something other than logging, such as counting failures or sending them to an error tracker, you can attach to the same hook:

```csharp
using Return.Factory;
using Return.Hooks;

var failures = 0;
ReturnHooks.OnCreated += result => { if (!result.Status) failures++; };

Result.Ok();
Result.Fail("Out of stock");
Console.WriteLine(failures); // 1
```

## Validation

```csharp
using Return.Validation;

var result = Validation.Validate(new SignUp("", 15), v => v
    .RuleFor(x => x.Email.Contains('@'), "Email is not valid")
    .RuleFor(x => x.Age >= 18, "You must be at least 18"));

Console.WriteLine($"{result.ErrorCode}: {result.Message}");

record SignUp(string Email, int Age);
```

```text
2001: Email is not valid | You must be at least 18
```

Every rule runs and the messages of the failed ones are joined. It fits in a chain as well: `FindOrder(1).Validate(v => v.RuleFor(...)).Map(...)`.

If your rules are attributes such as `[Required]` on the class, pass only the object. To go into nested objects and lists as well, you have to say so:

```csharp
using Return.Validation;

var flat = Validation.Validate(form);
var deep = new DataAnnotationsValidator<SignUpForm>(recursive: true).Validate(form);
```

For a list you get the good and the bad items separately, so you can set the broken rows aside and save the rest:

```csharp
using Return.Validation;

var list = Validation.ValidateList(new[] { 5, -2, 8 }, v => v.RuleFor(x => x > 0, "Must be above zero"));

Console.WriteLine(list.Status); // False
Console.WriteLine(string.Join(", ", list.Data!.ValidItems)); // 5, 8
Console.WriteLine(list.Data.InvalidItems[0]); // InvalidItem { Item = -2, Errors = Must be above zero }
```

`Validation.ValidateEnum(value)` checks that an enum value coming from outside is really defined.

## Mapping

`Return.Map` converts the object inside a successful result to another type. The message, warning, error code and context move to the new result; a failed result passes through without being converted.

```csharp
using Return.Abstract;
using Return.Map.Extensions;

IReturn<UserDto> dto = FindUser(1).Map<User, UserDto>();
IReturn<List<UserDto>> list = FindUsers().Map<List<User>, List<UserDto>>();
```

Members are matched by name. A member with no counterpart, or with a different type (`int` -> `long`, `Address` -> `AddressDto`), is left alone and keeps its initial value. If you do not want such a member to slip by, add `Strict()` and you get an error that names the missing members.

When the conversion throws, `Map` does not. You get a failed result with `Exception` set.

### Rules

```csharp
using Return.Map.DependencyInjection;

builder.Services.AddReturnMapper(c => c
    .For<Customer, CustomerDto>(m => m
        .Map(d => d.FullName, s => s.FirstName + " " + s.LastName)
        .Map(d => d.City, s => s.Address.City)
        .Default(d => d.Role, "Member")
        .Ignore(d => d.InternalNote)));
```

`Default` shares the object you pass between all results. For a default that can change later, such as a list, write `.Map(d => d.Tags, s => new List<string>())`.

### Your own conversion

If you like writing conversions by hand, the library stays out of your way. Tell it about the `explicit` or `implicit` operator on your class with `Use`. Add `WithLogging` and the log shows when each conversion started, how long it took and, if it blew up, why.

![Code in a VS Code style window: the explicit operator on the User class is registered with Use, and WithLogging logs the conversion. The terminal shows two log entries, one for the start and one for the duration in milliseconds, followed by "Ada Lovelace".](https://raw.githubusercontent.com/tahamucasiroglu/Return/main/docs/gorsel/kendi-donusumun.png)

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

A web project already has `AddConsole`; a console app needs the `Microsoft.Extensions.Logging.Console` package. The time shown belongs to the first conversion of the application, so it includes .NET compiling the code for the first time; the ones after it are much shorter. The log gets the names of the types, not the content of the object. When a conversion throws, the exception is written with its message, so data you put in that message ends up in the log. The started and finished entries use the `Debug` level, failures always use `Error`.

An operator is not picked up by itself, the `Use` line is needed. A registered conversion also works for list items and for members whose types differ. For a one-off you do not need to register anything: `result.Map(user => (UserDto)user!)` (`using Return.Extensions`). That shortcut neither catches exceptions nor logs.

If you do not want the operator on your class, or the conversion needs another service, write a separate class. In ASP.NET Core you register it like this:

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

`result.Map<,>()` uses one mapper for the whole process. When you supply the mapper through DI like this, do not forget the `UseReturnMapper()` line, otherwise the default mapper runs. With `AddReturnMapper(c => ...)` you do not need it.

### Mapster

If you want a library to do all the mapping, [Mapster](https://github.com/MapsterMapper/Mapster) is a good choice. `Return.Map` does not depend on it; you add the package and this much code goes in between:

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

AutoMapper plugs in the same way (`_mapper.Map<TSource, TDestination>(source)`). It has not been MIT licensed since version 15.0, so check its license before you add it.

## Return.Pure

If you do not want error codes, severity, context or logging, `Return.Pure` carries only `Status`, `Message`, `Exception` and `Data`. It does not depend on the main package and has its own namespaces (`Return.Pure.Factory`).

```csharp
using Return.Pure.Abstract;
using Return.Pure.Factory;

IReturn<int> Parse(string text) =>
    int.TryParse(text, out var number) ? Result.Ok(number) : Result.Fail<int>($"'{text}' is not a number");

Console.WriteLine(Parse("42").Data); // 42
Console.WriteLine(Parse("abc").Message); // 'abc' is not a number
```

Chaining and `Try` are not part of it, and `Result` only has `Ok` and `Fail`.

## Struct types

`Return.Structs` has a struct version of all four results, for example `new SuccessReturnStruct<int>(5)`. They are for code that runs so often that you do not want an object on the heap. The moment you assign one to an `IReturn` variable it is boxed and the difference is gone. Struct results do not trigger the hook, so they are not logged automatically.

## Samples and measurements

The [Test](https://github.com/tahamucasiroglu/Return/tree/main/Test) folder has 18 versions of the same small blog application: AutoMapper, Mapster or the built-in mapper; Serilog, Microsoft.Extensions.Logging or no logging; Return or Return.Pure. Running them needs SQL Server LocalDB. The AutoMapper samples are still on 13.0.1, a version with known security issues, so choose your own version if you copy from them.

The times in [Benchmark.md](https://github.com/tahamucasiroglu/Return/blob/main/Benchmark.md) were measured with 2.0.0. The mapper, the chaining methods and logging changed in 2.1 and nothing has been measured again. They give you an idea, but do not read them as 2.1 figures.

The tests need the .NET 10 SDK and the .NET 8 runtime:

```bash
dotnet test Return.sln
```

## License

[MIT](https://github.com/tahamucasiroglu/Return/blob/main/LICENSE)
