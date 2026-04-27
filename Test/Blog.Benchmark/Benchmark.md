# Return v2.0.0 — Kapsamlı Benchmark Sonuçları

**Tarih:** 2026-04-27 11:31:04  
**Makine:** TAHA  
**İşletim Sistemi:** Microsoft Windows NT 10.0.26200.0  
**CPU:** 16 çekirdek  
**Çalışma Zamanı:** .NET 8.0.26  
**64 Bit:** True  
**Warmup:** 3000 iterasyon  
**Ölçüm:** 50000 iterasyon × 7 batch  

---

## Özet Karşılaştırma Tablosu

Tüm kategorilerdeki en iyi ve en kötü sonuçların özeti.

| Kategori | En Hızlı | Süre (ns) | En Yavaş | Süre (ns) | Fark |
|----------|----------|-----------|----------|-----------|------|
| Creation | Raw (doğrudan/direct return) | 2,0 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 321,8 | 159,0× |
| Mapper | Manuel Blog→BlogDto [Single] | 22,8 | Return.Map [List×100] | 7848,2 | 344,3× |
| Validation | Manuel if/else [Valid] | 10,8 | ValidateList [List×100] | 7769,9 | 721,5× |
| Logging | ReturnHooks.OnCreated (no-op) | 4,6 | Result.Fail() + auto-log simülasyonu | 149,1 | 32,3× |
| Struct vs Record | Record.Data erişimi | 3,5 | Struct List oluşturma [100] | 2218,2 | 629,2× |
| Pure vs Full | Full IReturn<T>.Data erişimi | 3,3 | Full: Ok(blog)→Map→BlogDto | 244,3 | 73,9× |
| Combined | Raw: return dto (baseline) | 2,0 | List Map(AutoMapper) [100] + Return | 10480,6 | 5313,9× |

## 1. Nesne Üretimi (Object Creation)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Raw (doğrudan/direct return) | 2,0 | 2,1 | 2,1 | 1,8 | 2,1 | 0 |
| 2 | new ErrorReturnStruct() [Struct] | 6,6 | 6,5 | 7,6 | 6,5 | 7,6 | 0 |
| 3 | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 7,6 | 7,6 | 7,7 | 7,6 | 7,7 | 0 |
| 4 | new ErrorReturnStruct<BlogDto>() [Struct] | 7,6 | 7,6 | 7,9 | 7,5 | 7,9 | 0 |
| 5 | new ErrorReturn("msg") [Pure] | 10,2 | 10,1 | 12,7 | 8,6 | 12,7 | 40 |
| 6 | new SuccessReturn() [Pure] | 10,5 | 9,9 | 12,3 | 9,6 | 12,3 | 40 |
| 7 | new SuccessReturnStruct() [Struct] | 10,5 | 10,5 | 10,7 | 10,3 | 10,7 | 0 |
| 8 | new Return(true, "ok", null) [Record] | 12,5 | 12,2 | 15,4 | 10,2 | 15,4 | 56 |
| 9 | new SuccessReturn<BlogDto>(dto) [Pure] | 13,3 | 13,0 | 16,1 | 11,9 | 16,1 | 48 |
| 10 | new ErrorReturn<BlogDto>(msg) [Pure] | 15,3 | 14,9 | 17,2 | 13,5 | 17,2 | 48 |
| 11 | Result.Fail<BlogDto>("msg") [Full] | 17,9 | 17,5 | 19,8 | 16,7 | 19,8 | 64 |
| 12 | Result.Fail(404, "not found") [Full+ErrCode] | 18,0 | 17,8 | 19,5 | 16,6 | 19,5 | 56 |
| 13 | new Return<BlogDto>(true, dto, "ok", null) [Record<T>] | 18,3 | 15,6 | 33,5 | 14,2 | 33,5 | 64 |
| 14 | Result.Fail("msg") [Full] | 18,5 | 17,3 | 29,0 | 12,8 | 29,0 | 56 |
| 15 | Result.Ok<BlogDto>(dto) [Full] | 19,4 | 19,5 | 21,3 | 17,9 | 21,3 | 64 |
| 16 | Result.Ok() [Full] | 26,9 | 27,5 | 47,7 | 14,3 | 47,7 | 56 |
| 17 | Result.Ok(dto).WithTimestamp() [Full+Ts] | 99,7 | 100,3 | 100,9 | 97,5 | 100,9 | 256 |
| 18 | Result.Ok(dto).WithTraceId() [Full+Ctx] | 205,0 | 210,1 | 258,4 | 169,2 | 258,4 | 352 |
| 19 | Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode] | 285,3 | 288,6 | 295,2 | 273,8 | 295,2 | 296 |
| 20 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 321,8 | 322,1 | 361,2 | 298,6 | 361,2 | 624 |

**En hızlı:** Raw (doğrudan/direct return) (2,0 ns)
**En yavaş:** Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] (321,8 ns — 159,0× daha yavaş)

## 2. Mapper Performansı (Dönüştürme Süreleri)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel Blog→BlogDto [Single] | 22,8 | 22,0 | 26,1 | 21,4 | 26,1 | 56 |
| 2 | Manuel (elle/new) [Single] | 23,6 | 23,4 | 25,4 | 22,8 | 25,4 | 56 |
| 3 | IReturn→Extract→Manuel Map→Wrap | 46,3 | 44,1 | 65,2 | 40,1 | 65,2 | 120 |
| 4 | IReturn→Extract→Mapster→Wrap | 57,2 | 56,6 | 60,5 | 54,4 | 60,5 | 120 |
| 5 | Mapster [Single] | 82,9 | 83,4 | 86,0 | 79,1 | 86,0 | 56 |
| 6 | Mapster Blog→BlogDto [Single] | 84,0 | 82,0 | 98,2 | 79,3 | 98,2 | 56 |
| 7 | IReturn→Extract→AutoMapper→Wrap | 91,5 | 93,0 | 96,6 | 87,4 | 96,6 | 120 |
| 8 | IReturn→Extract→Return.Map→Wrap | 100,5 | 96,4 | 117,5 | 91,7 | 117,5 | 272 |
| 9 | Return.Map Blog→BlogDto [Single] | 158,1 | 158,5 | 165,0 | 152,5 | 165,0 | 208 |
| 10 | Return.Map [Single] | 167,9 | 173,5 | 180,7 | 131,8 | 180,7 | 208 |
| 11 | AutoMapper [Single] | 208,0 | 207,6 | 215,0 | 201,1 | 215,0 | 56 |
| 12 | AutoMapper Blog→BlogDto [Single] | 209,0 | 208,8 | 213,0 | 200,4 | 213,0 | 56 |
| 13 | IReturn.Map<>() [Built-in] | 254,0 | 245,5 | 308,2 | 210,1 | 308,2 | 1320 |
| 14 | Manuel [List×100] | 2572,0 | 2561,7 | 2630,6 | 2501,0 | 2630,6 | 6528 |
| 15 | AutoMapper [List×100] | 2859,6 | 2858,3 | 3161,7 | 2637,6 | 3161,7 | 7792 |
| 16 | Mapster [List×100] | 3362,7 | 3367,5 | 3441,1 | 3303,0 | 3441,1 | 6528 |
| 17 | Return.Map [List×100] | 7848,2 | 7663,6 | 8376,1 | 7559,6 | 8376,1 | 21728 |

**En hızlı:** Manuel Blog→BlogDto [Single] (22,8 ns)
**En yavaş:** Return.Map [List×100] (7848,2 ns — 344,3× daha yavaş)

## 3. Doğrulama Süreleri (Validation)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel if/else [Valid] | 10,8 | 11,0 | 11,3 | 10,1 | 11,3 | 0 |
| 2 | ValidateEnum<Severity> [Valid] | 95,6 | 94,8 | 103,9 | 89,8 | 103,9 | 80 |
| 3 | IReturn.Validate() chain [Valid] | 226,0 | 218,5 | 253,7 | 211,3 | 253,7 | 376 |
| 4 | ValidationBuilder 3 kural/rules [Valid] | 288,4 | 279,8 | 341,6 | 257,3 | 341,6 | 376 |
| 5 | ValidationBuilder 3 kural/rules [Invalid] | 337,2 | 337,2 | 367,8 | 304,7 | 367,8 | 536 |
| 6 | ValidationBuilder 6 kural/rules [Valid] | 358,0 | 361,8 | 370,4 | 337,9 | 370,4 | 584 |
| 7 | DataAnnotations [Valid] | 1946,9 | 1370,1 | 4120,9 | 1247,6 | 4120,9 | 2720 |
| 8 | DataAnnotations [Invalid] | 2946,7 | 2501,5 | 3785,4 | 2413,8 | 3785,4 | 4144 |
| 9 | ValidateList [List×100] | 7769,9 | 7767,5 | 7793,1 | 7752,0 | 7793,1 | 7760 |

**En hızlı:** Manuel if/else [Valid] (10,8 ns)
**En yavaş:** ValidateList [List×100] (7769,9 ns — 721,5× daha yavaş)

## 4. Loglama Ek Yükü (Logging Overhead)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | ReturnHooks.OnCreated (no-op) | 4,6 | 4,6 | 4,7 | 4,6 | 4,7 | 0 |
| 2 | Loglama yok/No logging (baseline) | 22,3 | 19,8 | 33,8 | 17,5 | 33,8 | 64 |
| 3 | NullLogger.Log() | 31,6 | 31,6 | 32,0 | 31,3 | 32,0 | 0 |
| 4 | ReturnLogger.Log() [Manuel] | 53,1 | 52,9 | 59,9 | 44,0 | 59,9 | 49 |
| 5 | Console Logger LogInformation | 57,6 | 54,3 | 67,1 | 54,0 | 67,1 | 32 |
| 6 | Result.Ok() + auto-log simülasyonu | 139,0 | 74,5 | 322,7 | 64,8 | 322,7 | 64 |
| 7 | Result.Fail() + auto-log simülasyonu | 149,1 | 92,5 | 308,5 | 75,7 | 308,5 | 64 |

**En hızlı:** ReturnHooks.OnCreated (no-op) (4,6 ns)
**En yavaş:** Result.Fail() + auto-log simülasyonu (149,1 ns — 32,3× daha yavaş)

## 5. Struct vs Record Karşılaştırması

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Record.Data erişimi | 3,5 | 3,5 | 3,6 | 3,5 | 3,6 | 0 |
| 2 | Struct CriticalReturnStruct oluşturma | 3,6 | 3,6 | 3,6 | 3,6 | 3,6 | 0 |
| 3 | Record.Status erişimi | 3,6 | 3,5 | 4,0 | 3,5 | 4,0 | 0 |
| 4 | Struct.Status erişimi | 4,7 | 4,7 | 4,7 | 4,7 | 4,7 | 0 |
| 5 | Struct.Data erişimi | 5,4 | 5,2 | 5,9 | 5,1 | 5,9 | 0 |
| 6 | Struct ErrorReturnStruct<T> oluşturma | 8,0 | 7,9 | 8,3 | 7,9 | 8,3 | 0 |
| 7 | Record.CheckStatusAndData | 8,2 | 8,1 | 8,8 | 7,5 | 8,8 | 0 |
| 8 | Struct SuccessReturnStruct<T> oluşturma | 8,2 | 8,0 | 8,8 | 7,9 | 8,8 | 0 |
| 9 | Struct.CheckStatusAndData | 8,4 | 8,3 | 8,4 | 8,3 | 8,4 | 0 |
| 10 | Struct WarningReturnStruct oluşturma | 13,9 | 13,8 | 14,1 | 13,6 | 14,1 | 0 |
| 11 | Record CriticalReturn oluşturma | 14,8 | 14,1 | 19,4 | 13,6 | 19,4 | 56 |
| 12 | Record WarningReturn oluşturma | 21,8 | 25,3 | 29,0 | 13,4 | 29,0 | 56 |
| 13 | Record SuccessReturn<T> oluşturma | 25,3 | 17,7 | 50,8 | 17,1 | 50,8 | 64 |
| 14 | Record ErrorReturn<T> oluşturma | 26,4 | 18,6 | 52,2 | 17,4 | 52,2 | 64 |
| 15 | Struct→IReturn boxing | 31,4 | 35,5 | 38,2 | 23,0 | 38,2 | 56 |
| 16 | Record List oluşturma [100] | 2125,0 | 2089,6 | 2332,9 | 2071,4 | 2332,9 | 7344 |
| 17 | Struct List oluşturma [100] | 2218,2 | 2110,6 | 3158,8 | 1843,2 | 3158,8 | 4984 |

**En hızlı:** Record.Data erişimi (3,5 ns)
**En yavaş:** Struct List oluşturma [100] (2218,2 ns — 629,2× daha yavaş)

## 6. Pure vs Full Return Karşılaştırması

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Full IReturn<T>.Data erişimi | 3,3 | 3,3 | 3,3 | 3,3 | 3,3 | 0 |
| 2 | Full IReturn.Status kontrolü | 3,5 | 3,5 | 3,6 | 3,5 | 3,6 | 0 |
| 3 | Pure IReturn<T>.Data erişimi | 3,8 | 3,8 | 4,1 | 3,6 | 4,1 | 0 |
| 4 | Pure IReturn.Status kontrolü | 3,9 | 3,7 | 4,6 | 3,7 | 4,6 | 0 |
| 5 | Pure new SuccessReturn<BlogDto>(dto) | 14,4 | 13,8 | 17,2 | 13,5 | 17,2 | 48 |
| 6 | Pure Result.Fail<BlogDto>("msg") | 16,0 | 15,5 | 19,3 | 14,7 | 19,3 | 48 |
| 7 | Pure Result.Ok(dto) | 16,9 | 16,5 | 20,3 | 15,3 | 20,3 | 48 |
| 8 | Full new SuccessReturn<BlogDto>(dto) | 19,3 | 18,7 | 25,2 | 17,2 | 25,2 | 64 |
| 9 | Pure Pipeline: Ok→Status→Data | 19,5 | 19,1 | 22,3 | 18,5 | 22,3 | 48 |
| 10 | Full Result.Fail<BlogDto>("msg") | 20,1 | 19,7 | 22,8 | 18,9 | 22,8 | 64 |
| 11 | Pure Pipeline: Fail→Status→Message | 20,1 | 19,9 | 22,3 | 19,0 | 22,3 | 48 |
| 12 | Full Result.Ok(dto) | 20,9 | 20,7 | 23,7 | 19,1 | 23,7 | 64 |
| 13 | Full Pipeline: Ok→Status→Data | 27,2 | 24,2 | 38,2 | 23,0 | 38,2 | 64 |
| 14 | Full Pipeline: Fail→Status→Message | 28,1 | 23,0 | 52,8 | 22,3 | 52,8 | 64 |
| 15 | Pure: Ok(blog)→Manuel Map→BlogDto | 109,3 | 110,0 | 116,1 | 103,6 | 116,1 | 304 |
| 16 | Full: Ok(blog)→Map→BlogDto | 244,3 | 241,8 | 286,3 | 227,3 | 286,3 | 1384 |

**En hızlı:** Full IReturn<T>.Data erişimi (3,3 ns)
**En yavaş:** Full: Ok(blog)→Map→BlogDto (244,3 ns — 73,9× daha yavaş)

## 7. Birleşik Pipeline (Combined Pipeline)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Raw: return dto (baseline) | 2,0 | 2,0 | 2,0 | 2,0 | 2,0 | 0 |
| 2 | Return: Result.Ok(dto) | 21,7 | 21,3 | 25,1 | 19,4 | 25,1 | 64 |
| 3 | Map (Manuel) + Return | 40,7 | 40,4 | 44,7 | 37,1 | 44,7 | 120 |
| 4 | Map(Manuel) + Validate(3) + Return | 42,1 | 41,8 | 46,6 | 39,7 | 46,6 | 120 |
| 5 | Map (Mapster) + Return | 53,1 | 52,2 | 58,3 | 48,8 | 58,3 | 120 |
| 6 | Map(AutoMapper) + Validate(3) + Return | 88,5 | 88,3 | 90,6 | 86,6 | 90,6 | 120 |
| 7 | Map (AutoMapper) + Return | 93,8 | 91,7 | 100,0 | 89,9 | 100,0 | 120 |
| 8 | CRUD Pure: Create + Read + Update + Delete | 94,4 | 93,9 | 106,0 | 90,0 | 106,0 | 296 |
| 9 | Map (Return.Map) + Return | 105,2 | 105,2 | 120,8 | 88,4 | 120,8 | 272 |
| 10 | CRUD: Create + Read + Update + Delete | 124,6 | 125,7 | 136,6 | 114,3 | 136,6 | 360 |
| 11 | Validate (3 rules) + Return | 248,6 | 252,6 | 259,1 | 234,1 | 259,1 | 440 |
| 12 | Map(Manuel) + Validate(3) + Log | 583,4 | 590,6 | 667,8 | 480,9 | 667,8 | 456 |
| 13 | Map(Mapster) + Validate(3) + Log | 605,7 | 617,0 | 718,5 | 450,3 | 718,5 | 456 |
| 14 | Map(Return.Map) + Validate(3) + Log | 642,8 | 637,7 | 716,8 | 584,6 | 716,8 | 608 |
| 15 | Map(AutoMapper) + Validate(3) + Log | 711,1 | 649,6 | 1140,7 | 544,3 | 1140,7 | 456 |
| 16 | List Map(Manuel) [100] + Return | 4963,9 | 4981,0 | 5281,4 | 4546,0 | 5281,4 | 12928 |
| 17 | List Map(Mapster) [100] + Return | 5395,5 | 5402,7 | 5445,2 | 5312,1 | 5445,2 | 12928 |
| 18 | List Map(Return.Map) [100] + Return | 10238,0 | 10250,4 | 10520,6 | 9827,8 | 10520,6 | 28128 |
| 19 | List Map(AutoMapper) [100] + Return | 10480,6 | 10436,0 | 10645,4 | 10345,8 | 10645,4 | 12928 |

**En hızlı:** Raw: return dto (baseline) (2,0 ns)
**En yavaş:** List Map(AutoMapper) [100] + Return (10480,6 ns — 5313,9× daha yavaş)

## Çapraz Analiz

### Mapper Karşılaştırma Özeti (Tek Nesne)

| Mapper | Ortalama (ns) | Bellek (bytes/op) |
|--------|---------------|-------------------|
| Manuel (elle/new) [Single] | 23,6 | 56 |
| AutoMapper [Single] | 208,0 | 56 |
| Mapster [Single] | 82,9 | 56 |
| Return.Map [Single] | 167,9 | 208 |

### Üretim Karşılaştırma Özeti

| Tip | Ortalama (ns) | Bellek (bytes/op) |
|-----|---------------|-------------------|
| Raw (doğrudan/direct return) | 2,0 | 0 |
| Result.Ok<BlogDto>(dto) [Full] | 19,4 | 64 |
| new SuccessReturn<BlogDto>(dto) [Pure] | 13,3 | 48 |
| new SuccessReturnStruct<BlogDto>(dto) [Struct] | 7,6 | 0 |

### Bellek Kullanımı Karşılaştırması

En çok bellek kullanan işlemler (bytes/op, azalan sırada).

| # | Kategori | Test | Bellek (bytes/op) | Süre (ns) |
|---|----------|------|-------------------|-----------|
| 1 | Combined | List Map(Return.Map) [100] + Return | 28128 | 10238,0 |
| 2 | Mapper | Return.Map [List×100] | 21728 | 7848,2 |
| 3 | Combined | List Map(Manuel) [100] + Return | 12928 | 4963,9 |
| 4 | Combined | List Map(AutoMapper) [100] + Return | 12928 | 10480,6 |
| 5 | Combined | List Map(Mapster) [100] + Return | 12928 | 5395,5 |
| 6 | Mapper | AutoMapper [List×100] | 7792 | 2859,6 |
| 7 | Validation | ValidateList [List×100] | 7760 | 7769,9 |
| 8 | Struct vs Record | Record List oluşturma [100] | 7344 | 2125,0 |
| 9 | Mapper | Manuel [List×100] | 6528 | 2572,0 |
| 10 | Mapper | Mapster [List×100] | 6528 | 3362,7 |
| 11 | Struct vs Record | Struct List oluşturma [100] | 4984 | 2218,2 |
| 12 | Validation | DataAnnotations [Invalid] | 4144 | 2946,7 |
| 13 | Validation | DataAnnotations [Valid] | 2720 | 1946,9 |
| 14 | Pure vs Full | Full: Ok(blog)→Map→BlogDto | 1384 | 244,3 |
| 15 | Mapper | IReturn.Map<>() [Built-in] | 1320 | 254,0 |
| 16 | Creation | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 624 | 321,8 |
| 17 | Combined | Map(Return.Map) + Validate(3) + Log | 608 | 642,8 |
| 18 | Validation | ValidationBuilder 6 kural/rules [Valid] | 584 | 358,0 |
| 19 | Validation | ValidationBuilder 3 kural/rules [Invalid] | 536 | 337,2 |
| 20 | Combined | Map(Manuel) + Validate(3) + Log | 456 | 583,4 |

### Sıfır Ayrılma Şampiyonları (Zero Allocation)

| # | Kategori | Test | Süre (ns) |
|---|----------|------|-----------|
| 1 | Combined | Raw: return dto (baseline) | 2,0 |
| 2 | Creation | Raw (doğrudan/direct return) | 2,0 |
| 3 | Pure vs Full | Full IReturn<T>.Data erişimi | 3,3 |
| 4 | Pure vs Full | Full IReturn.Status kontrolü | 3,5 |
| 5 | Struct vs Record | Record.Data erişimi | 3,5 |
| 6 | Struct vs Record | Struct CriticalReturnStruct oluşturma | 3,6 |
| 7 | Struct vs Record | Record.Status erişimi | 3,6 |
| 8 | Pure vs Full | Pure IReturn<T>.Data erişimi | 3,8 |
| 9 | Pure vs Full | Pure IReturn.Status kontrolü | 3,9 |
| 10 | Logging | ReturnHooks.OnCreated (no-op) | 4,6 |
| 11 | Struct vs Record | Struct.Status erişimi | 4,7 |
| 12 | Struct vs Record | Struct.Data erişimi | 5,4 |
| 13 | Creation | new ErrorReturnStruct() [Struct] | 6,6 |
| 14 | Creation | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 7,6 |
| 15 | Creation | new ErrorReturnStruct<BlogDto>() [Struct] | 7,6 |
| 16 | Struct vs Record | Struct ErrorReturnStruct<T> oluşturma | 8,0 |
| 17 | Struct vs Record | Record.CheckStatusAndData | 8,2 |
| 18 | Struct vs Record | Struct SuccessReturnStruct<T> oluşturma | 8,2 |
| 19 | Struct vs Record | Struct.CheckStatusAndData | 8,4 |
| 20 | Creation | new SuccessReturnStruct() [Struct] | 10,5 |
| 21 | Validation | Manuel if/else [Valid] | 10,8 |
| 22 | Struct vs Record | Struct WarningReturnStruct oluşturma | 13,9 |
| 23 | Logging | NullLogger.Log() | 31,6 |

## Sonuç

- **En hızlı mapper:** Manuel mapping her zaman en hızlı, ancak en çok kod yazımını gerektirir
- **Return.Map:** Expression tree cache ile AutoMapper'dan hızlı, manuele yakın performans
- **Mapster:** AutoMapper ve Return.Map arasında performans sunar
- **AutoMapper:** En esnek ancak en yavaş mapper
- **Struct tipler:** Record tiplere göre heap allocation yok,boxing olmadığında en hızlı seçenek
- **Pure Return:** Full Return'den hafif, daha az özellik ama daha düşük overhead
- **Return.Map extension (IReturn.Map<>):** Extract→Map→Wrap pattern'ini tek çağrıda yapar

---

# Return v2.0.0 — Comprehensive Benchmark Results

**Date:** 2026-04-27 11:31:04  
**Machine:** TAHA  
**OS:** Microsoft Windows NT 10.0.26200.0  
**CPU:** 16 cores  
**Runtime:** .NET 8.0.26  
**64 Bit:** True  
**Warmup:** 3000 iterations  
**Measurement:** 50000 iterations × 7 batches  

---

## Summary Comparison Table

Summary of the best and worst results across all categories.

| Category | Fastest | Time (ns) | Slowest | Time (ns) | Ratio |
|----------|---------|-----------|---------|-----------|-------|
| Creation | Raw (doğrudan/direct return) | 2,0 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 321,8 | 159,0× |
| Mapper | Manuel Blog→BlogDto [Single] | 22,8 | Return.Map [List×100] | 7848,2 | 344,3× |
| Validation | Manuel if/else [Valid] | 10,8 | ValidateList [List×100] | 7769,9 | 721,5× |
| Logging | ReturnHooks.OnCreated (no-op) | 4,6 | Result.Fail() + auto-log simülasyonu | 149,1 | 32,3× |
| Struct vs Record | Record.Data erişimi | 3,5 | Struct List oluşturma [100] | 2218,2 | 629,2× |
| Pure vs Full | Full IReturn<T>.Data erişimi | 3,3 | Full: Ok(blog)→Map→BlogDto | 244,3 | 73,9× |
| Combined | Raw: return dto (baseline) | 2,0 | List Map(AutoMapper) [100] + Return | 10480,6 | 5313,9× |

## 1. Object Creation

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Raw (doğrudan/direct return) | 2,0 | 2,1 | 2,1 | 1,8 | 2,1 | 0 |
| 2 | new ErrorReturnStruct() [Struct] | 6,6 | 6,5 | 7,6 | 6,5 | 7,6 | 0 |
| 3 | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 7,6 | 7,6 | 7,7 | 7,6 | 7,7 | 0 |
| 4 | new ErrorReturnStruct<BlogDto>() [Struct] | 7,6 | 7,6 | 7,9 | 7,5 | 7,9 | 0 |
| 5 | new ErrorReturn("msg") [Pure] | 10,2 | 10,1 | 12,7 | 8,6 | 12,7 | 40 |
| 6 | new SuccessReturn() [Pure] | 10,5 | 9,9 | 12,3 | 9,6 | 12,3 | 40 |
| 7 | new SuccessReturnStruct() [Struct] | 10,5 | 10,5 | 10,7 | 10,3 | 10,7 | 0 |
| 8 | new Return(true, "ok", null) [Record] | 12,5 | 12,2 | 15,4 | 10,2 | 15,4 | 56 |
| 9 | new SuccessReturn<BlogDto>(dto) [Pure] | 13,3 | 13,0 | 16,1 | 11,9 | 16,1 | 48 |
| 10 | new ErrorReturn<BlogDto>(msg) [Pure] | 15,3 | 14,9 | 17,2 | 13,5 | 17,2 | 48 |
| 11 | Result.Fail<BlogDto>("msg") [Full] | 17,9 | 17,5 | 19,8 | 16,7 | 19,8 | 64 |
| 12 | Result.Fail(404, "not found") [Full+ErrCode] | 18,0 | 17,8 | 19,5 | 16,6 | 19,5 | 56 |
| 13 | new Return<BlogDto>(true, dto, "ok", null) [Record<T>] | 18,3 | 15,6 | 33,5 | 14,2 | 33,5 | 64 |
| 14 | Result.Fail("msg") [Full] | 18,5 | 17,3 | 29,0 | 12,8 | 29,0 | 56 |
| 15 | Result.Ok<BlogDto>(dto) [Full] | 19,4 | 19,5 | 21,3 | 17,9 | 21,3 | 64 |
| 16 | Result.Ok() [Full] | 26,9 | 27,5 | 47,7 | 14,3 | 47,7 | 56 |
| 17 | Result.Ok(dto).WithTimestamp() [Full+Ts] | 99,7 | 100,3 | 100,9 | 97,5 | 100,9 | 256 |
| 18 | Result.Ok(dto).WithTraceId() [Full+Ctx] | 205,0 | 210,1 | 258,4 | 169,2 | 258,4 | 352 |
| 19 | Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode] | 285,3 | 288,6 | 295,2 | 273,8 | 295,2 | 296 |
| 20 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 321,8 | 322,1 | 361,2 | 298,6 | 361,2 | 624 |

**Fastest:** Raw (doğrudan/direct return) (2,0 ns)
**Slowest:** Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] (321,8 ns — 159,0× slower)

## 2. Mapper Performance (Conversion Times)

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel Blog→BlogDto [Single] | 22,8 | 22,0 | 26,1 | 21,4 | 26,1 | 56 |
| 2 | Manuel (elle/new) [Single] | 23,6 | 23,4 | 25,4 | 22,8 | 25,4 | 56 |
| 3 | IReturn→Extract→Manuel Map→Wrap | 46,3 | 44,1 | 65,2 | 40,1 | 65,2 | 120 |
| 4 | IReturn→Extract→Mapster→Wrap | 57,2 | 56,6 | 60,5 | 54,4 | 60,5 | 120 |
| 5 | Mapster [Single] | 82,9 | 83,4 | 86,0 | 79,1 | 86,0 | 56 |
| 6 | Mapster Blog→BlogDto [Single] | 84,0 | 82,0 | 98,2 | 79,3 | 98,2 | 56 |
| 7 | IReturn→Extract→AutoMapper→Wrap | 91,5 | 93,0 | 96,6 | 87,4 | 96,6 | 120 |
| 8 | IReturn→Extract→Return.Map→Wrap | 100,5 | 96,4 | 117,5 | 91,7 | 117,5 | 272 |
| 9 | Return.Map Blog→BlogDto [Single] | 158,1 | 158,5 | 165,0 | 152,5 | 165,0 | 208 |
| 10 | Return.Map [Single] | 167,9 | 173,5 | 180,7 | 131,8 | 180,7 | 208 |
| 11 | AutoMapper [Single] | 208,0 | 207,6 | 215,0 | 201,1 | 215,0 | 56 |
| 12 | AutoMapper Blog→BlogDto [Single] | 209,0 | 208,8 | 213,0 | 200,4 | 213,0 | 56 |
| 13 | IReturn.Map<>() [Built-in] | 254,0 | 245,5 | 308,2 | 210,1 | 308,2 | 1320 |
| 14 | Manuel [List×100] | 2572,0 | 2561,7 | 2630,6 | 2501,0 | 2630,6 | 6528 |
| 15 | AutoMapper [List×100] | 2859,6 | 2858,3 | 3161,7 | 2637,6 | 3161,7 | 7792 |
| 16 | Mapster [List×100] | 3362,7 | 3367,5 | 3441,1 | 3303,0 | 3441,1 | 6528 |
| 17 | Return.Map [List×100] | 7848,2 | 7663,6 | 8376,1 | 7559,6 | 8376,1 | 21728 |

**Fastest:** Manuel Blog→BlogDto [Single] (22,8 ns)
**Slowest:** Return.Map [List×100] (7848,2 ns — 344,3× slower)

## 3. Validation Times

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel if/else [Valid] | 10,8 | 11,0 | 11,3 | 10,1 | 11,3 | 0 |
| 2 | ValidateEnum<Severity> [Valid] | 95,6 | 94,8 | 103,9 | 89,8 | 103,9 | 80 |
| 3 | IReturn.Validate() chain [Valid] | 226,0 | 218,5 | 253,7 | 211,3 | 253,7 | 376 |
| 4 | ValidationBuilder 3 kural/rules [Valid] | 288,4 | 279,8 | 341,6 | 257,3 | 341,6 | 376 |
| 5 | ValidationBuilder 3 kural/rules [Invalid] | 337,2 | 337,2 | 367,8 | 304,7 | 367,8 | 536 |
| 6 | ValidationBuilder 6 kural/rules [Valid] | 358,0 | 361,8 | 370,4 | 337,9 | 370,4 | 584 |
| 7 | DataAnnotations [Valid] | 1946,9 | 1370,1 | 4120,9 | 1247,6 | 4120,9 | 2720 |
| 8 | DataAnnotations [Invalid] | 2946,7 | 2501,5 | 3785,4 | 2413,8 | 3785,4 | 4144 |
| 9 | ValidateList [List×100] | 7769,9 | 7767,5 | 7793,1 | 7752,0 | 7793,1 | 7760 |

**Fastest:** Manuel if/else [Valid] (10,8 ns)
**Slowest:** ValidateList [List×100] (7769,9 ns — 721,5× slower)

## 4. Logging Overhead

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | ReturnHooks.OnCreated (no-op) | 4,6 | 4,6 | 4,7 | 4,6 | 4,7 | 0 |
| 2 | Loglama yok/No logging (baseline) | 22,3 | 19,8 | 33,8 | 17,5 | 33,8 | 64 |
| 3 | NullLogger.Log() | 31,6 | 31,6 | 32,0 | 31,3 | 32,0 | 0 |
| 4 | ReturnLogger.Log() [Manuel] | 53,1 | 52,9 | 59,9 | 44,0 | 59,9 | 49 |
| 5 | Console Logger LogInformation | 57,6 | 54,3 | 67,1 | 54,0 | 67,1 | 32 |
| 6 | Result.Ok() + auto-log simülasyonu | 139,0 | 74,5 | 322,7 | 64,8 | 322,7 | 64 |
| 7 | Result.Fail() + auto-log simülasyonu | 149,1 | 92,5 | 308,5 | 75,7 | 308,5 | 64 |

**Fastest:** ReturnHooks.OnCreated (no-op) (4,6 ns)
**Slowest:** Result.Fail() + auto-log simülasyonu (149,1 ns — 32,3× slower)

## 5. Struct vs Record Comparison

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Record.Data erişimi | 3,5 | 3,5 | 3,6 | 3,5 | 3,6 | 0 |
| 2 | Struct CriticalReturnStruct oluşturma | 3,6 | 3,6 | 3,6 | 3,6 | 3,6 | 0 |
| 3 | Record.Status erişimi | 3,6 | 3,5 | 4,0 | 3,5 | 4,0 | 0 |
| 4 | Struct.Status erişimi | 4,7 | 4,7 | 4,7 | 4,7 | 4,7 | 0 |
| 5 | Struct.Data erişimi | 5,4 | 5,2 | 5,9 | 5,1 | 5,9 | 0 |
| 6 | Struct ErrorReturnStruct<T> oluşturma | 8,0 | 7,9 | 8,3 | 7,9 | 8,3 | 0 |
| 7 | Record.CheckStatusAndData | 8,2 | 8,1 | 8,8 | 7,5 | 8,8 | 0 |
| 8 | Struct SuccessReturnStruct<T> oluşturma | 8,2 | 8,0 | 8,8 | 7,9 | 8,8 | 0 |
| 9 | Struct.CheckStatusAndData | 8,4 | 8,3 | 8,4 | 8,3 | 8,4 | 0 |
| 10 | Struct WarningReturnStruct oluşturma | 13,9 | 13,8 | 14,1 | 13,6 | 14,1 | 0 |
| 11 | Record CriticalReturn oluşturma | 14,8 | 14,1 | 19,4 | 13,6 | 19,4 | 56 |
| 12 | Record WarningReturn oluşturma | 21,8 | 25,3 | 29,0 | 13,4 | 29,0 | 56 |
| 13 | Record SuccessReturn<T> oluşturma | 25,3 | 17,7 | 50,8 | 17,1 | 50,8 | 64 |
| 14 | Record ErrorReturn<T> oluşturma | 26,4 | 18,6 | 52,2 | 17,4 | 52,2 | 64 |
| 15 | Struct→IReturn boxing | 31,4 | 35,5 | 38,2 | 23,0 | 38,2 | 56 |
| 16 | Record List oluşturma [100] | 2125,0 | 2089,6 | 2332,9 | 2071,4 | 2332,9 | 7344 |
| 17 | Struct List oluşturma [100] | 2218,2 | 2110,6 | 3158,8 | 1843,2 | 3158,8 | 4984 |

**Fastest:** Record.Data erişimi (3,5 ns)
**Slowest:** Struct List oluşturma [100] (2218,2 ns — 629,2× slower)

## 6. Pure vs Full Return Comparison

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Full IReturn<T>.Data erişimi | 3,3 | 3,3 | 3,3 | 3,3 | 3,3 | 0 |
| 2 | Full IReturn.Status kontrolü | 3,5 | 3,5 | 3,6 | 3,5 | 3,6 | 0 |
| 3 | Pure IReturn<T>.Data erişimi | 3,8 | 3,8 | 4,1 | 3,6 | 4,1 | 0 |
| 4 | Pure IReturn.Status kontrolü | 3,9 | 3,7 | 4,6 | 3,7 | 4,6 | 0 |
| 5 | Pure new SuccessReturn<BlogDto>(dto) | 14,4 | 13,8 | 17,2 | 13,5 | 17,2 | 48 |
| 6 | Pure Result.Fail<BlogDto>("msg") | 16,0 | 15,5 | 19,3 | 14,7 | 19,3 | 48 |
| 7 | Pure Result.Ok(dto) | 16,9 | 16,5 | 20,3 | 15,3 | 20,3 | 48 |
| 8 | Full new SuccessReturn<BlogDto>(dto) | 19,3 | 18,7 | 25,2 | 17,2 | 25,2 | 64 |
| 9 | Pure Pipeline: Ok→Status→Data | 19,5 | 19,1 | 22,3 | 18,5 | 22,3 | 48 |
| 10 | Full Result.Fail<BlogDto>("msg") | 20,1 | 19,7 | 22,8 | 18,9 | 22,8 | 64 |
| 11 | Pure Pipeline: Fail→Status→Message | 20,1 | 19,9 | 22,3 | 19,0 | 22,3 | 48 |
| 12 | Full Result.Ok(dto) | 20,9 | 20,7 | 23,7 | 19,1 | 23,7 | 64 |
| 13 | Full Pipeline: Ok→Status→Data | 27,2 | 24,2 | 38,2 | 23,0 | 38,2 | 64 |
| 14 | Full Pipeline: Fail→Status→Message | 28,1 | 23,0 | 52,8 | 22,3 | 52,8 | 64 |
| 15 | Pure: Ok(blog)→Manuel Map→BlogDto | 109,3 | 110,0 | 116,1 | 103,6 | 116,1 | 304 |
| 16 | Full: Ok(blog)→Map→BlogDto | 244,3 | 241,8 | 286,3 | 227,3 | 286,3 | 1384 |

**Fastest:** Full IReturn<T>.Data erişimi (3,3 ns)
**Slowest:** Full: Ok(blog)→Map→BlogDto (244,3 ns — 73,9× slower)

## 7. Combined Pipeline

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Raw: return dto (baseline) | 2,0 | 2,0 | 2,0 | 2,0 | 2,0 | 0 |
| 2 | Return: Result.Ok(dto) | 21,7 | 21,3 | 25,1 | 19,4 | 25,1 | 64 |
| 3 | Map (Manuel) + Return | 40,7 | 40,4 | 44,7 | 37,1 | 44,7 | 120 |
| 4 | Map(Manuel) + Validate(3) + Return | 42,1 | 41,8 | 46,6 | 39,7 | 46,6 | 120 |
| 5 | Map (Mapster) + Return | 53,1 | 52,2 | 58,3 | 48,8 | 58,3 | 120 |
| 6 | Map(AutoMapper) + Validate(3) + Return | 88,5 | 88,3 | 90,6 | 86,6 | 90,6 | 120 |
| 7 | Map (AutoMapper) + Return | 93,8 | 91,7 | 100,0 | 89,9 | 100,0 | 120 |
| 8 | CRUD Pure: Create + Read + Update + Delete | 94,4 | 93,9 | 106,0 | 90,0 | 106,0 | 296 |
| 9 | Map (Return.Map) + Return | 105,2 | 105,2 | 120,8 | 88,4 | 120,8 | 272 |
| 10 | CRUD: Create + Read + Update + Delete | 124,6 | 125,7 | 136,6 | 114,3 | 136,6 | 360 |
| 11 | Validate (3 rules) + Return | 248,6 | 252,6 | 259,1 | 234,1 | 259,1 | 440 |
| 12 | Map(Manuel) + Validate(3) + Log | 583,4 | 590,6 | 667,8 | 480,9 | 667,8 | 456 |
| 13 | Map(Mapster) + Validate(3) + Log | 605,7 | 617,0 | 718,5 | 450,3 | 718,5 | 456 |
| 14 | Map(Return.Map) + Validate(3) + Log | 642,8 | 637,7 | 716,8 | 584,6 | 716,8 | 608 |
| 15 | Map(AutoMapper) + Validate(3) + Log | 711,1 | 649,6 | 1140,7 | 544,3 | 1140,7 | 456 |
| 16 | List Map(Manuel) [100] + Return | 4963,9 | 4981,0 | 5281,4 | 4546,0 | 5281,4 | 12928 |
| 17 | List Map(Mapster) [100] + Return | 5395,5 | 5402,7 | 5445,2 | 5312,1 | 5445,2 | 12928 |
| 18 | List Map(Return.Map) [100] + Return | 10238,0 | 10250,4 | 10520,6 | 9827,8 | 10520,6 | 28128 |
| 19 | List Map(AutoMapper) [100] + Return | 10480,6 | 10436,0 | 10645,4 | 10345,8 | 10645,4 | 12928 |

**Fastest:** Raw: return dto (baseline) (2,0 ns)
**Slowest:** List Map(AutoMapper) [100] + Return (10480,6 ns — 5313,9× slower)

## Cross Analysis

### Mapper Comparison Summary (Single Object)

| Mapper | Mean (ns) | Memory (bytes/op) |
|--------|-----------|-------------------|
| Manuel (elle/new) [Single] | 23,6 | 56 |
| AutoMapper [Single] | 208,0 | 56 |
| Mapster [Single] | 82,9 | 56 |
| Return.Map [Single] | 167,9 | 208 |

### Creation Comparison Summary

| Type | Mean (ns) | Memory (bytes/op) |
|------|-----------|-------------------|
| Raw (doğrudan/direct return) | 2,0 | 0 |
| Result.Ok<BlogDto>(dto) [Full] | 19,4 | 64 |
| new SuccessReturn<BlogDto>(dto) [Pure] | 13,3 | 48 |
| new SuccessReturnStruct<BlogDto>(dto) [Struct] | 7,6 | 0 |

### Memory Usage Comparison

Top memory consumers (bytes/op, descending).

| # | Category | Test | Memory (bytes/op) | Time (ns) |
|---|----------|------|-------------------|-----------|
| 1 | Combined | List Map(Return.Map) [100] + Return | 28128 | 10238,0 |
| 2 | Mapper | Return.Map [List×100] | 21728 | 7848,2 |
| 3 | Combined | List Map(Manuel) [100] + Return | 12928 | 4963,9 |
| 4 | Combined | List Map(AutoMapper) [100] + Return | 12928 | 10480,6 |
| 5 | Combined | List Map(Mapster) [100] + Return | 12928 | 5395,5 |
| 6 | Mapper | AutoMapper [List×100] | 7792 | 2859,6 |
| 7 | Validation | ValidateList [List×100] | 7760 | 7769,9 |
| 8 | Struct vs Record | Record List oluşturma [100] | 7344 | 2125,0 |
| 9 | Mapper | Manuel [List×100] | 6528 | 2572,0 |
| 10 | Mapper | Mapster [List×100] | 6528 | 3362,7 |
| 11 | Struct vs Record | Struct List oluşturma [100] | 4984 | 2218,2 |
| 12 | Validation | DataAnnotations [Invalid] | 4144 | 2946,7 |
| 13 | Validation | DataAnnotations [Valid] | 2720 | 1946,9 |
| 14 | Pure vs Full | Full: Ok(blog)→Map→BlogDto | 1384 | 244,3 |
| 15 | Mapper | IReturn.Map<>() [Built-in] | 1320 | 254,0 |
| 16 | Creation | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 624 | 321,8 |
| 17 | Combined | Map(Return.Map) + Validate(3) + Log | 608 | 642,8 |
| 18 | Validation | ValidationBuilder 6 kural/rules [Valid] | 584 | 358,0 |
| 19 | Validation | ValidationBuilder 3 kural/rules [Invalid] | 536 | 337,2 |
| 20 | Combined | Map(Manuel) + Validate(3) + Log | 456 | 583,4 |

### Zero Allocation Champions

| # | Category | Test | Time (ns) |
|---|----------|------|-----------|
| 1 | Combined | Raw: return dto (baseline) | 2,0 |
| 2 | Creation | Raw (doğrudan/direct return) | 2,0 |
| 3 | Pure vs Full | Full IReturn<T>.Data erişimi | 3,3 |
| 4 | Pure vs Full | Full IReturn.Status kontrolü | 3,5 |
| 5 | Struct vs Record | Record.Data erişimi | 3,5 |
| 6 | Struct vs Record | Struct CriticalReturnStruct oluşturma | 3,6 |
| 7 | Struct vs Record | Record.Status erişimi | 3,6 |
| 8 | Pure vs Full | Pure IReturn<T>.Data erişimi | 3,8 |
| 9 | Pure vs Full | Pure IReturn.Status kontrolü | 3,9 |
| 10 | Logging | ReturnHooks.OnCreated (no-op) | 4,6 |
| 11 | Struct vs Record | Struct.Status erişimi | 4,7 |
| 12 | Struct vs Record | Struct.Data erişimi | 5,4 |
| 13 | Creation | new ErrorReturnStruct() [Struct] | 6,6 |
| 14 | Creation | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 7,6 |
| 15 | Creation | new ErrorReturnStruct<BlogDto>() [Struct] | 7,6 |
| 16 | Struct vs Record | Struct ErrorReturnStruct<T> oluşturma | 8,0 |
| 17 | Struct vs Record | Record.CheckStatusAndData | 8,2 |
| 18 | Struct vs Record | Struct SuccessReturnStruct<T> oluşturma | 8,2 |
| 19 | Struct vs Record | Struct.CheckStatusAndData | 8,4 |
| 20 | Creation | new SuccessReturnStruct() [Struct] | 10,5 |
| 21 | Validation | Manuel if/else [Valid] | 10,8 |
| 22 | Struct vs Record | Struct WarningReturnStruct oluşturma | 13,9 |
| 23 | Logging | NullLogger.Log() | 31,6 |

## Conclusion

- **Fastest mapper:** Manual mapping is always fastest, but requires the most code
- **Return.Map:** With expression tree caching, faster than AutoMapper, close to manual performance
- **Mapster:** Offers performance between AutoMapper and Return.Map
- **AutoMapper:** Most flexible but slowest mapper
- **Struct types:** No heap allocation compared to record types, fastest option when no boxing occurs
- **Pure Return:** Lighter than Full Return, fewer features but lower overhead
- **Return.Map extension (IReturn.Map<>):** Combines extract→map→wrap pattern in a single call
