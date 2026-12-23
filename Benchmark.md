# Return v2.0.0 — Benchmark Sonuçları

Bu ölçümler 2.0.0 ile, tek bir makinede ve `Test/Blog.Benchmark` içindeki `Stopwatch` döngüsüyle alındı. 2.1.0'da eşleyici, zincir metotları, doğrulama ve loglama değişti; ölçüm yinelenmedi. Rakamları birbirine oranlamak için kullan, 2.1.0'ın süresi diye okuma.

These figures were taken with 2.0.0, on one machine, with the `Stopwatch` loop in `Test/Blog.Benchmark`. The mapper, the chaining methods, validation and logging changed in 2.1.0 and nothing was measured again. Use them to compare one row with another, not as 2.1.0 timings.

## İçindekiler / Table of Contents

- [Türkçe](#türkçe)
  - [Özet Karşılaştırma Tablosu](#özet-karşılaştırma-tablosu)
  - [1. Nesne Üretimi](#1-nesne-üretimi-object-creation)
  - [2. Mapper Performansı](#2-mapper-performansı-dönüştürme-süreleri)
  - [3. Doğrulama Süreleri](#3-doğrulama-süreleri-validation)
  - [4. Loglama Ek Yükü](#4-loglama-ek-yükü-logging-overhead)
  - [5. Struct vs Record](#5-struct-vs-record-karşılaştırması)
  - [6. Pure vs Full Return](#6-pure-vs-full-return-karşılaştırması)
  - [7. Birleşik Pipeline](#7-birleşik-pipeline-combined-pipeline)
  - [Çapraz Analiz](#çapraz-analiz)
  - [Sonuç](#sonuç)
- [English](#english)
  - [Summary Comparison](#summary-comparison-table)
  - [Object Creation](#1-object-creation)
  - [Mapper Performance](#2-mapper-performance-conversion-times)
  - [Validation Times](#3-validation-times)
  - [Logging Overhead](#4-logging-overhead)
  - [Struct vs Record](#5-struct-vs-record-comparison)
  - [Pure vs Full Return](#6-pure-vs-full-return-comparison)
  - [Combined Pipeline](#7-combined-pipeline)
  - [Cross Analysis](#cross-analysis)
  - [Conclusion](#conclusion)


---

# Türkçe

**Tarih:** 2026-04-27 11:56:58  
**Makine:** TAHA  
**İşletim Sistemi:** Microsoft Windows NT 10.0.26200.0  
**CPU:** 16 çekirdek  
**Çalışma Zamanı:** .NET 8.0.26  
**64 Bit:** True  
**Warmup:** 3000 iterasyon  
**Ölçüm:** 50000 iterasyon × 7 batch  

---

## Özet Karşılaştırma Tablosu

Her kategoride aynı kapsamdaki (tek nesne tek nesneyle, liste listeyle) adil karşılaştırmalar.

### Mapper — Tek Nesne (Single Object)

| # | Mapper | Süre (ns) | Bellek (bytes/op) |
|---|--------|-----------|-------------------|
| 1 | Manuel Blog→BlogDto [Single] | 23,0 | 56 |
| 2 | Manuel (elle/new) [Single] | 25,9 | 56 |
| 3 | Mapster Blog→BlogDto [Single] | 78,6 | 56 |
| 4 | Mapster [Single] | 85,1 | 56 |
| 5 | Return.Map [Single] | 130,1 | 208 |
| 6 | Return.Map Blog→BlogDto [Single] | 141,2 | 208 |
| 7 | AutoMapper [Single] | 211,8 | 56 |
| 8 | AutoMapper Blog→BlogDto [Single] | 237,4 | 56 |

### Mapper — Liste (List×100)

| # | Mapper | Süre (ns) | Bellek (bytes/op) |
|---|--------|-----------|-------------------|
| 1 | Manuel [List×100] | 2650,7 | 6528 |
| 2 | AutoMapper [List×100] | 2876,5 | 7792 |
| 3 | Mapster [List×100] | 3982,4 | 6528 |
| 4 | Return.Map [List×100] | 7973,9 | 21728 |

### Mapper — IReturn Üzerinden (Extract→Map→Wrap)

| # | Pattern | Süre (ns) | Bellek (bytes/op) |
|---|---------|-----------|-------------------|
| 1 | IReturn→Extract→Manuel Map→Wrap | 44,4 | 120 |
| 2 | IReturn→Extract→Mapster→Wrap | 52,9 | 120 |
| 3 | IReturn→Extract→AutoMapper→Wrap | 94,5 | 120 |
| 4 | IReturn→Extract→Return.Map→Wrap | 97,4 | 272 |
| 5 | IReturn.Map<>() [Built-in] | 216,0 | 1320 |

### Nesne Üretimi (Object Creation)

| # | Tip | Süre (ns) | Bellek (bytes/op) |
|---|-----|-----------|-------------------|
| 1 | Raw (doğrudan/direct return) | 1,9 | 0 |
| 2 | new ErrorReturnStruct() [Struct] | 7,0 | 0 |
| 3 | new ErrorReturnStruct<BlogDto>() [Struct] | 8,3 | 0 |
| 4 | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 | 0 |
| 5 | new ErrorReturn("msg") [Pure] | 9,5 | 40 |
| 6 | new SuccessReturn() [Pure] | 9,5 | 40 |
| 7 | new Return(true, "ok", null) [Record] | 12,6 | 56 |
| 8 | new SuccessReturnStruct() [Struct] | 12,7 | 0 |
| 9 | new ErrorReturn<BlogDto>(msg) [Pure] | 13,2 | 48 |
| 10 | new SuccessReturn<BlogDto>(dto) [Pure] | 13,4 | 48 |
| 11 | new Return<BlogDto>(true, dto, "ok", null) [Record<T>] | 17,6 | 64 |
| 12 | Result.Fail("msg") [Full] | 17,9 | 56 |
| 13 | Result.Fail(404, "not found") [Full+ErrCode] | 18,7 | 56 |
| 14 | Result.Ok<BlogDto>(dto) [Full] | 19,6 | 64 |
| 15 | Result.Fail<BlogDto>("msg") [Full] | 20,1 | 64 |
| 16 | Result.Ok() [Full] | 26,1 | 56 |
| 17 | Result.Ok(dto).WithTimestamp() [Full+Ts] | 112,4 | 256 |
| 18 | Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode] | 230,5 | 296 |
| 19 | Result.Ok(dto).WithTraceId() [Full+Ctx] | 236,2 | 352 |
| 20 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 353,4 | 624 |

### Doğrulama — Tek Nesne (Single Object)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Manuel if/else [Valid] | 10,3 | 0 |
| 2 | ValidateEnum<Severity> [Valid] | 96,9 | 80 |
| 3 | IReturn.Validate() chain [Valid] | 228,2 | 376 |
| 4 | ValidationBuilder 3 kural/rules [Valid] | 279,4 | 376 |
| 5 | ValidationBuilder 3 kural/rules [Invalid] | 302,3 | 536 |
| 6 | ValidationBuilder 6 kural/rules [Valid] | 378,7 | 584 |
| 7 | DataAnnotations [Valid] | 1883,4 | 2720 |
| 8 | DataAnnotations [Invalid] | 2929,6 | 4144 |

### Doğrulama — Liste (List×100)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | ValidateList [List×100] | 8460,5 | 7760 |

### Loglama Ek Yükü (Logging Overhead)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | ReturnHooks.OnCreated (no-op) | 4,6 | 0 |
| 2 | Loglama yok/No logging (baseline) | 23,5 | 64 |
| 3 | NullLogger.Log() | 33,4 | 0 |
| 4 | ReturnLogger.Log() [Manuel] | 51,0 | 49 |
| 5 | Console Logger LogInformation | 62,1 | 32 |
| 6 | Result.Fail() + auto-log simülasyonu | 150,2 | 64 |
| 7 | Result.Ok() + auto-log simülasyonu | 169,5 | 64 |

### Pure vs Full — Üretim (Creation)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Pure new SuccessReturn<BlogDto>(dto) | 13,8 | 48 |
| 2 | Pure Result.Fail<BlogDto>("msg") | 16,7 | 48 |
| 3 | Full new SuccessReturn<BlogDto>(dto) | 17,9 | 64 |
| 4 | Pure Result.Ok(dto) | 18,0 | 48 |
| 5 | Full Result.Fail<BlogDto>("msg") | 20,5 | 64 |
| 6 | Full Result.Ok(dto) | 22,8 | 64 |

### Pure vs Full — Pipeline (Ok→Status→Data/Fail→Status→Message)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Pure Pipeline: Ok→Status→Data | 18,3 | 48 |
| 2 | Pure Pipeline: Fail→Status→Message | 22,3 | 48 |
| 3 | Full Pipeline: Fail→Status→Message | 25,0 | 64 |
| 4 | Full Pipeline: Ok→Status→Data | 27,6 | 64 |

### Birleşik Pipeline — Tek Nesne (Single)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Raw: return dto (baseline) | 2,1 | 0 |
| 2 | Return: Result.Ok(dto) | 20,3 | 64 |
| 3 | Map (Manuel) + Return | 40,4 | 120 |
| 4 | Map(Manuel) + Validate(3) + Return | 41,9 | 120 |
| 5 | Map (Mapster) + Return | 50,6 | 120 |
| 6 | Map(AutoMapper) + Validate(3) + Return | 90,1 | 120 |
| 7 | CRUD Pure: Create + Read + Update + Delete | 93,3 | 296 |
| 8 | Map (AutoMapper) + Return | 97,1 | 120 |
| 9 | Map (Return.Map) + Return | 98,3 | 272 |
| 10 | CRUD: Create + Read + Update + Delete | 118,1 | 360 |
| 11 | Validate (3 rules) + Return | 240,8 | 440 |
| 12 | Map(Manuel) + Validate(3) + Log | 593,8 | 456 |
| 13 | Map(Mapster) + Validate(3) + Log | 595,2 | 456 |
| 14 | Map(Return.Map) + Validate(3) + Log | 643,1 | 608 |
| 15 | Map(AutoMapper) + Validate(3) + Log | 743,2 | 456 |

### Birleşik Pipeline — Liste (List×100)

| # | Test | Süre (ns) | Bellek (bytes/op) |
|---|------|-----------|-------------------|
| 1 | List Map(Manuel) [100] + Return | 4805,6 | 12928 |
| 2 | List Map(Mapster) [100] + Return | 5514,5 | 12928 |
| 3 | List Map(AutoMapper) [100] + Return | 9722,9 | 12928 |
| 4 | List Map(Return.Map) [100] + Return | 10334,0 | 28128 |

## 1. Nesne Üretimi (Object Creation)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Raw (doğrudan/direct return) | 1,9 | 1,9 | 2,0 | 1,9 | 2,0 | 0 |
| 2 | new ErrorReturnStruct() [Struct] | 7,0 | 6,9 | 7,1 | 6,9 | 7,1 | 0 |
| 3 | new ErrorReturnStruct<BlogDto>() [Struct] | 8,3 | 8,3 | 8,3 | 8,1 | 8,3 | 0 |
| 4 | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 | 8,4 | 8,9 | 8,2 | 8,9 | 0 |
| 5 | new ErrorReturn("msg") [Pure] | 9,5 | 9,1 | 11,1 | 8,9 | 11,1 | 40 |
| 6 | new SuccessReturn() [Pure] | 9,5 | 9,5 | 11,0 | 8,6 | 11,0 | 40 |
| 7 | new Return(true, "ok", null) [Record] | 12,6 | 12,1 | 14,8 | 11,1 | 14,8 | 56 |
| 8 | new SuccessReturnStruct() [Struct] | 12,7 | 12,5 | 15,5 | 11,0 | 15,5 | 0 |
| 9 | new ErrorReturn<BlogDto>(msg) [Pure] | 13,2 | 13,1 | 14,1 | 12,6 | 14,1 | 48 |
| 10 | new SuccessReturn<BlogDto>(dto) [Pure] | 13,4 | 13,4 | 14,3 | 12,9 | 14,3 | 48 |
| 11 | new Return<BlogDto>(true, dto, "ok", null) [Record<T>] | 17,6 | 17,0 | 23,6 | 14,5 | 23,6 | 64 |
| 12 | Result.Fail("msg") [Full] | 17,9 | 15,2 | 27,3 | 12,8 | 27,3 | 56 |
| 13 | Result.Fail(404, "not found") [Full+ErrCode] | 18,7 | 18,6 | 20,3 | 17,3 | 20,3 | 56 |
| 14 | Result.Ok<BlogDto>(dto) [Full] | 19,6 | 20,0 | 21,1 | 18,1 | 21,1 | 64 |
| 15 | Result.Fail<BlogDto>("msg") [Full] | 20,1 | 20,0 | 21,9 | 18,7 | 21,9 | 64 |
| 16 | Result.Ok() [Full] | 26,1 | 29,2 | 30,4 | 19,5 | 30,4 | 56 |
| 17 | Result.Ok(dto).WithTimestamp() [Full+Ts] | 112,4 | 110,2 | 122,7 | 107,8 | 122,7 | 256 |
| 18 | Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode] | 230,5 | 227,5 | 246,1 | 221,8 | 246,1 | 296 |
| 19 | Result.Ok(dto).WithTraceId() [Full+Ctx] | 236,2 | 235,4 | 280,6 | 205,7 | 280,6 | 352 |
| 20 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 353,4 | 347,3 | 396,3 | 340,2 | 396,3 | 624 |

**En hızlı:** Raw (doğrudan/direct return) (1,9 ns)
**En yavaş:** Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] (353,4 ns — 183,9× daha yavaş)

## 2. Mapper Performansı (Dönüştürme Süreleri)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel Blog→BlogDto [Single] | 23,0 | 22,4 | 25,5 | 21,6 | 25,5 | 56 |
| 2 | Manuel (elle/new) [Single] | 25,9 | 24,9 | 29,9 | 23,9 | 29,9 | 56 |
| 3 | IReturn→Extract→Manuel Map→Wrap | 44,4 | 42,7 | 60,4 | 40,2 | 60,4 | 120 |
| 4 | IReturn→Extract→Mapster→Wrap | 52,9 | 53,6 | 55,2 | 48,8 | 55,2 | 120 |
| 5 | Mapster Blog→BlogDto [Single] | 78,6 | 77,6 | 87,6 | 75,3 | 87,6 | 56 |
| 6 | Mapster [Single] | 85,1 | 85,0 | 88,0 | 82,2 | 88,0 | 56 |
| 7 | IReturn→Extract→AutoMapper→Wrap | 94,5 | 94,3 | 105,9 | 87,8 | 105,9 | 120 |
| 8 | IReturn→Extract→Return.Map→Wrap | 97,4 | 97,2 | 111,4 | 89,1 | 111,4 | 272 |
| 9 | Return.Map [Single] | 130,1 | 128,5 | 143,4 | 122,6 | 143,4 | 208 |
| 10 | Return.Map Blog→BlogDto [Single] | 141,2 | 140,5 | 154,0 | 133,7 | 154,0 | 208 |
| 11 | AutoMapper [Single] | 211,8 | 204,7 | 248,1 | 198,8 | 248,1 | 56 |
| 12 | IReturn.Map<>() [Built-in] | 216,0 | 214,1 | 233,6 | 204,2 | 233,6 | 1320 |
| 13 | AutoMapper Blog→BlogDto [Single] | 237,4 | 224,7 | 380,0 | 185,2 | 380,0 | 56 |
| 14 | Manuel [List×100] | 2650,7 | 2668,5 | 2726,5 | 2562,3 | 2726,5 | 6528 |
| 15 | AutoMapper [List×100] | 2876,5 | 2867,6 | 3243,9 | 2737,8 | 3243,9 | 7792 |
| 16 | Mapster [List×100] | 3982,4 | 4036,3 | 4680,0 | 3461,4 | 4680,0 | 6528 |
| 17 | Return.Map [List×100] | 7973,9 | 7908,0 | 8229,2 | 7740,3 | 8229,2 | 21728 |

**En hızlı:** Manuel Blog→BlogDto [Single] (23,0 ns)
**En yavaş:** Return.Map [List×100] (7973,9 ns — 346,7× daha yavaş)

## 3. Doğrulama Süreleri (Validation)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel if/else [Valid] | 10,3 | 10,4 | 10,8 | 9,0 | 10,8 | 0 |
| 2 | ValidateEnum<Severity> [Valid] | 96,9 | 99,0 | 103,3 | 89,7 | 103,3 | 80 |
| 3 | IReturn.Validate() chain [Valid] | 228,2 | 227,2 | 247,4 | 216,3 | 247,4 | 376 |
| 4 | ValidationBuilder 3 kural/rules [Valid] | 279,4 | 275,6 | 293,9 | 263,7 | 293,9 | 376 |
| 5 | ValidationBuilder 3 kural/rules [Invalid] | 302,3 | 304,7 | 313,2 | 289,8 | 313,2 | 536 |
| 6 | ValidationBuilder 6 kural/rules [Valid] | 378,7 | 374,8 | 416,8 | 354,0 | 416,8 | 584 |
| 7 | DataAnnotations [Valid] | 1883,4 | 1249,3 | 3906,5 | 1234,5 | 3906,5 | 2720 |
| 8 | DataAnnotations [Invalid] | 2929,6 | 2420,1 | 3844,7 | 2375,5 | 3844,7 | 4144 |
| 9 | ValidateList [List×100] | 8460,5 | 8460,2 | 8629,9 | 8280,5 | 8629,9 | 7760 |

**En hızlı:** Manuel if/else [Valid] (10,3 ns)
**En yavaş:** ValidateList [List×100] (8460,5 ns — 822,4× daha yavaş)

## 4. Loglama Ek Yükü (Logging Overhead)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | ReturnHooks.OnCreated (no-op) | 4,6 | 4,6 | 4,7 | 4,6 | 4,7 | 0 |
| 2 | Loglama yok/No logging (baseline) | 23,5 | 21,6 | 32,0 | 20,0 | 32,0 | 64 |
| 3 | NullLogger.Log() | 33,4 | 33,5 | 33,9 | 32,7 | 33,9 | 0 |
| 4 | ReturnLogger.Log() [Manuel] | 51,0 | 50,2 | 56,8 | 44,2 | 56,8 | 49 |
| 5 | Console Logger LogInformation | 62,1 | 61,5 | 65,0 | 59,6 | 65,0 | 32 |
| 6 | Result.Fail() + auto-log simülasyonu | 150,2 | 88,8 | 333,0 | 75,7 | 333,0 | 64 |
| 7 | Result.Ok() + auto-log simülasyonu | 169,5 | 68,3 | 453,4 | 65,4 | 453,4 | 64 |

**En hızlı:** ReturnHooks.OnCreated (no-op) (4,6 ns)
**En yavaş:** Result.Ok() + auto-log simülasyonu (169,5 ns — 36,8× daha yavaş)

## 5. Struct vs Record Karşılaştırması

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Struct CriticalReturnStruct oluşturma | 3,6 | 3,6 | 3,8 | 3,6 | 3,8 | 0 |
| 2 | Record.Data erişimi | 3,7 | 3,7 | 3,8 | 3,7 | 3,8 | 0 |
| 3 | Record.Status erişimi | 4,1 | 4,1 | 4,2 | 4,1 | 4,2 | 0 |
| 4 | Struct.Status erişimi | 5,2 | 5,0 | 5,8 | 5,0 | 5,8 | 0 |
| 5 | Struct.Data erişimi | 5,2 | 5,2 | 5,3 | 5,1 | 5,3 | 0 |
| 6 | Struct ErrorReturnStruct<T> oluşturma | 7,5 | 7,5 | 7,5 | 7,4 | 7,5 | 0 |
| 7 | Struct SuccessReturnStruct<T> oluşturma | 7,9 | 7,8 | 7,9 | 7,8 | 7,9 | 0 |
| 8 | Record.CheckStatusAndData | 7,9 | 7,9 | 8,1 | 7,7 | 8,1 | 0 |
| 9 | Struct.CheckStatusAndData | 8,5 | 8,5 | 8,6 | 8,5 | 8,6 | 0 |
| 10 | Struct WarningReturnStruct oluşturma | 14,8 | 14,4 | 16,4 | 14,2 | 16,4 | 0 |
| 11 | Record CriticalReturn oluşturma | 15,2 | 15,0 | 18,2 | 13,5 | 18,2 | 56 |
| 12 | Record WarningReturn oluşturma | 19,0 | 13,5 | 27,8 | 12,7 | 27,8 | 56 |
| 13 | Record ErrorReturn<T> oluşturma | 25,0 | 19,6 | 43,0 | 17,6 | 43,0 | 64 |
| 14 | Record SuccessReturn<T> oluşturma | 26,7 | 20,5 | 50,1 | 19,0 | 50,1 | 64 |
| 15 | Struct→IReturn boxing | 35,0 | 38,8 | 45,2 | 22,8 | 45,2 | 56 |
| 16 | Record List oluşturma [100] | 2157,8 | 2170,6 | 2237,8 | 2064,3 | 2237,8 | 7344 |
| 17 | Struct List oluşturma [100] | 2316,0 | 2203,1 | 3037,4 | 2141,3 | 3037,4 | 4984 |

**En hızlı:** Struct CriticalReturnStruct oluşturma (3,6 ns)
**En yavaş:** Struct List oluşturma [100] (2316,0 ns — 637,0× daha yavaş)

## 6. Pure vs Full Return Karşılaştırması

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Pure IReturn.Status kontrolü | 3,3 | 3,3 | 3,4 | 3,3 | 3,4 | 0 |
| 2 | Full IReturn<T>.Data erişimi | 3,6 | 3,6 | 3,6 | 3,6 | 3,6 | 0 |
| 3 | Full IReturn.Status kontrolü | 3,7 | 3,7 | 3,8 | 3,7 | 3,8 | 0 |
| 4 | Pure IReturn<T>.Data erişimi | 3,8 | 3,6 | 4,8 | 3,6 | 4,8 | 0 |
| 5 | Pure new SuccessReturn<BlogDto>(dto) | 13,8 | 13,2 | 17,5 | 13,0 | 17,5 | 48 |
| 6 | Pure Result.Fail<BlogDto>("msg") | 16,7 | 16,5 | 19,2 | 15,8 | 19,2 | 48 |
| 7 | Full new SuccessReturn<BlogDto>(dto) | 17,9 | 17,4 | 21,1 | 16,8 | 21,1 | 64 |
| 8 | Pure Result.Ok(dto) | 18,0 | 15,4 | 34,0 | 15,3 | 34,0 | 48 |
| 9 | Pure Pipeline: Ok→Status→Data | 18,3 | 18,1 | 20,3 | 16,6 | 20,3 | 48 |
| 10 | Full Result.Fail<BlogDto>("msg") | 20,5 | 20,3 | 22,6 | 19,1 | 22,6 | 64 |
| 11 | Pure Pipeline: Fail→Status→Message | 22,3 | 20,4 | 27,6 | 19,4 | 27,6 | 48 |
| 12 | Full Result.Ok(dto) | 22,8 | 22,1 | 27,4 | 20,5 | 27,4 | 64 |
| 13 | Full Pipeline: Fail→Status→Message | 25,0 | 24,5 | 27,9 | 23,1 | 27,9 | 64 |
| 14 | Full Pipeline: Ok→Status→Data | 27,6 | 25,4 | 37,6 | 23,1 | 37,6 | 64 |
| 15 | Pure: Ok(blog)→Manuel Map→BlogDto | 108,1 | 107,4 | 115,6 | 104,1 | 115,6 | 304 |
| 16 | Full: Ok(blog)→Map→BlogDto | 249,3 | 242,5 | 289,7 | 239,6 | 289,7 | 1384 |

**En hızlı:** Pure IReturn.Status kontrolü (3,3 ns)
**En yavaş:** Full: Ok(blog)→Map→BlogDto (249,3 ns — 75,5× daha yavaş)

## 7. Birleşik Pipeline (Combined Pipeline)

| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |
|---|------|---------------|-------------|----------|----------|----------|-------------------|
| 1 | Raw: return dto (baseline) | 2,1 | 2,1 | 2,2 | 2,0 | 2,2 | 0 |
| 2 | Return: Result.Ok(dto) | 20,3 | 20,0 | 23,4 | 19,2 | 23,4 | 64 |
| 3 | Map (Manuel) + Return | 40,4 | 39,4 | 45,1 | 37,3 | 45,1 | 120 |
| 4 | Map(Manuel) + Validate(3) + Return | 41,9 | 42,7 | 47,7 | 37,4 | 47,7 | 120 |
| 5 | Map (Mapster) + Return | 50,6 | 51,0 | 53,8 | 47,8 | 53,8 | 120 |
| 6 | Map(AutoMapper) + Validate(3) + Return | 90,1 | 89,3 | 95,9 | 86,8 | 95,9 | 120 |
| 7 | CRUD Pure: Create + Read + Update + Delete | 93,3 | 96,3 | 98,1 | 86,4 | 98,1 | 296 |
| 8 | Map (AutoMapper) + Return | 97,1 | 92,0 | 119,3 | 85,8 | 119,3 | 120 |
| 9 | Map (Return.Map) + Return | 98,3 | 97,6 | 109,5 | 91,4 | 109,5 | 272 |
| 10 | CRUD: Create + Read + Update + Delete | 118,1 | 115,7 | 135,6 | 109,7 | 135,6 | 360 |
| 11 | Validate (3 rules) + Return | 240,8 | 240,3 | 251,5 | 231,9 | 251,5 | 440 |
| 12 | Map(Manuel) + Validate(3) + Log | 593,8 | 611,2 | 652,7 | 507,5 | 652,7 | 456 |
| 13 | Map(Mapster) + Validate(3) + Log | 595,2 | 614,2 | 644,1 | 495,5 | 644,1 | 456 |
| 14 | Map(Return.Map) + Validate(3) + Log | 643,1 | 645,6 | 720,1 | 586,2 | 720,1 | 608 |
| 15 | Map(AutoMapper) + Validate(3) + Log | 743,2 | 670,2 | 1329,5 | 541,7 | 1329,5 | 456 |
| 16 | List Map(Manuel) [100] + Return | 4805,6 | 4880,1 | 4910,3 | 4569,8 | 4910,3 | 12928 |
| 17 | List Map(Mapster) [100] + Return | 5514,5 | 5508,3 | 5611,4 | 5445,3 | 5611,4 | 12928 |
| 18 | List Map(AutoMapper) [100] + Return | 9722,9 | 9749,6 | 9884,4 | 9445,1 | 9884,4 | 12928 |
| 19 | List Map(Return.Map) [100] + Return | 10334,0 | 10252,0 | 10935,1 | 9917,4 | 10935,1 | 28128 |

**En hızlı:** Raw: return dto (baseline) (2,1 ns)
**En yavaş:** List Map(Return.Map) [100] + Return (10334,0 ns — 4920,3× daha yavaş)

## Çapraz Analiz

### Mapper Karşılaştırma Özeti (Tek Nesne / Single Object)

| Mapper | Ortalama (ns) | Bellek (bytes/op) |
|--------|---------------|-------------------|
| Manuel (elle/new) [Single] | 25,9 | 56 |
| AutoMapper [Single] | 211,8 | 56 |
| Mapster [Single] | 85,1 | 56 |
| Return.Map [Single] | 130,1 | 208 |

### Mapper Karşılaştırma Özeti (Liste / List×100)

| Mapper | Ortalama (ns) | Bellek (bytes/op) |
|--------|---------------|-------------------|
| Manuel [List×100] | 2650,7 | 6528 |
| AutoMapper [List×100] | 2876,5 | 7792 |
| Mapster [List×100] | 3982,4 | 6528 |
| Return.Map [List×100] | 7973,9 | 21728 |

### IReturn Üzerinden Mapper Karşılaştırması

IReturn<T> içindeki veriyi çıkarıp, mapper ile dönüştürüp tekrar IReturn<T> ile sarma süresi.

| Pattern | Ortalama (ns) | Bellek (bytes/op) |
|---------|---------------|-------------------|
| IReturn→Extract→Manuel Map→Wrap | 44,4 | 120 |
| IReturn→Extract→Mapster→Wrap | 52,9 | 120 |
| IReturn→Extract→AutoMapper→Wrap | 94,5 | 120 |
| IReturn→Extract→Return.Map→Wrap | 97,4 | 272 |
| IReturn.Map<>() [Built-in] | 216,0 | 1320 |

### Üretim Karşılaştırma Özeti

| Tip | Ortalama (ns) | Bellek (bytes/op) |
|-----|---------------|-------------------|
| Raw (doğrudan/direct return) | 1,9 | 0 |
| Result.Ok<BlogDto>(dto) [Full] | 19,6 | 64 |
| new SuccessReturn<BlogDto>(dto) [Pure] | 13,4 | 48 |
| new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 | 0 |

### Bellek Kullanımı Karşılaştırması

En çok bellek kullanan işlemler (bytes/op, azalan sırada).

| # | Kategori | Test | Bellek (bytes/op) | Süre (ns) |
|---|----------|------|-------------------|-----------|
| 1 | Combined | List Map(Return.Map) [100] + Return | 28128 | 10334,0 |
| 2 | Mapper | Return.Map [List×100] | 21728 | 7973,9 |
| 3 | Combined | List Map(Manuel) [100] + Return | 12928 | 4805,6 |
| 4 | Combined | List Map(AutoMapper) [100] + Return | 12928 | 9722,9 |
| 5 | Combined | List Map(Mapster) [100] + Return | 12928 | 5514,5 |
| 6 | Mapper | AutoMapper [List×100] | 7792 | 2876,5 |
| 7 | Validation | ValidateList [List×100] | 7760 | 8460,5 |
| 8 | Struct vs Record | Record List oluşturma [100] | 7344 | 2157,8 |
| 9 | Mapper | Manuel [List×100] | 6528 | 2650,7 |
| 10 | Mapper | Mapster [List×100] | 6528 | 3982,4 |
| 11 | Struct vs Record | Struct List oluşturma [100] | 4984 | 2316,0 |
| 12 | Validation | DataAnnotations [Invalid] | 4144 | 2929,6 |
| 13 | Validation | DataAnnotations [Valid] | 2720 | 1883,4 |
| 14 | Pure vs Full | Full: Ok(blog)→Map→BlogDto | 1384 | 249,3 |
| 15 | Mapper | IReturn.Map<>() [Built-in] | 1320 | 216,0 |
| 16 | Creation | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 624 | 353,4 |
| 17 | Combined | Map(Return.Map) + Validate(3) + Log | 608 | 643,1 |
| 18 | Validation | ValidationBuilder 6 kural/rules [Valid] | 584 | 378,7 |
| 19 | Validation | ValidationBuilder 3 kural/rules [Invalid] | 536 | 302,3 |
| 20 | Combined | Map(Manuel) + Validate(3) + Log | 456 | 593,8 |

### Sıfır Ayrılma Şampiyonları (Zero Allocation)

| # | Kategori | Test | Süre (ns) |
|---|----------|------|-----------|
| 1 | Creation | Raw (doğrudan/direct return) | 1,9 |
| 2 | Combined | Raw: return dto (baseline) | 2,1 |
| 3 | Pure vs Full | Pure IReturn.Status kontrolü | 3,3 |
| 4 | Pure vs Full | Full IReturn<T>.Data erişimi | 3,6 |
| 5 | Struct vs Record | Struct CriticalReturnStruct oluşturma | 3,6 |
| 6 | Pure vs Full | Full IReturn.Status kontrolü | 3,7 |
| 7 | Struct vs Record | Record.Data erişimi | 3,7 |
| 8 | Pure vs Full | Pure IReturn<T>.Data erişimi | 3,8 |
| 9 | Struct vs Record | Record.Status erişimi | 4,1 |
| 10 | Logging | ReturnHooks.OnCreated (no-op) | 4,6 |
| 11 | Struct vs Record | Struct.Status erişimi | 5,2 |
| 12 | Struct vs Record | Struct.Data erişimi | 5,2 |
| 13 | Creation | new ErrorReturnStruct() [Struct] | 7,0 |
| 14 | Struct vs Record | Struct ErrorReturnStruct<T> oluşturma | 7,5 |
| 15 | Struct vs Record | Struct SuccessReturnStruct<T> oluşturma | 7,9 |
| 16 | Struct vs Record | Record.CheckStatusAndData | 7,9 |
| 17 | Creation | new ErrorReturnStruct<BlogDto>() [Struct] | 8,3 |
| 18 | Creation | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 |
| 19 | Struct vs Record | Struct.CheckStatusAndData | 8,5 |
| 20 | Validation | Manuel if/else [Valid] | 10,3 |
| 21 | Creation | new SuccessReturnStruct() [Struct] | 12,7 |
| 22 | Struct vs Record | Struct WarningReturnStruct oluşturma | 14,8 |
| 23 | Logging | NullLogger.Log() | 33,4 |

## Sonuç

- **Tek nesne eşleme:** Elle yazılan en hızlısı (25,9 ns). Sonra Mapster (85,1), Return.Map (130,1) ve AutoMapper (211,8) geliyor.
- **100 öğelik liste:** Sıra değişiyor: elle 2650,7 ns, AutoMapper 2876,5, Mapster 3982,4, Return.Map 7973,9. Return.Map burada hem en yavaşı hem en çok bellek ayıranı (21728 bayt).
- **`IReturn.Map<>()`:** Veriyi çıkarıp eşleyip yeniden sarmaktan yavaş: 97,4 ns yerine 216,0 ns ve 272 bayt yerine 1320 bayt. 2.0.0 ayar verilmemişken her çağrıda yeni bir eşleyici kuruyordu, 2.1.0 tek bir tane kullanıyor; yeni rakam ölçülmedi.
- **Struct tipler:** `SuccessReturnStruct<T>` 7,9 ns ve sıfır bayt, `SuccessReturn<T>` 26,7 ns ve 64 bayt. `IReturn`'e atanan struct kutulanıyor: 35,0 ns ve 56 bayt.
- **Return.Pure:** `Result.Ok(dto)` 18,0 ns ve 48 bayt, ana pakette 22,8 ns ve 64 bayt.

---


# English

# Return v2.0.0 — Benchmark Results

**Date:** 2026-04-27 11:56:58  
**Machine:** TAHA  
**OS:** Microsoft Windows NT 10.0.26200.0  
**CPU:** 16 cores  
**Runtime:** .NET 8.0.26  
**64 Bit:** True  
**Warmup:** 3000 iterations  
**Measurement:** 50000 iterations × 7 batches  

---

## Summary Comparison Table

Fair comparisons within the same scope (single vs single, list vs list) for each category.

### Mapper — Single Object

| # | Mapper | Time (ns) | Memory (bytes/op) |
|---|--------|-----------|-------------------|
| 1 | Manuel Blog→BlogDto [Single] | 23,0 | 56 |
| 2 | Manuel (elle/new) [Single] | 25,9 | 56 |
| 3 | Mapster Blog→BlogDto [Single] | 78,6 | 56 |
| 4 | Mapster [Single] | 85,1 | 56 |
| 5 | Return.Map [Single] | 130,1 | 208 |
| 6 | Return.Map Blog→BlogDto [Single] | 141,2 | 208 |
| 7 | AutoMapper [Single] | 211,8 | 56 |
| 8 | AutoMapper Blog→BlogDto [Single] | 237,4 | 56 |

### Mapper — List (List×100)

| # | Mapper | Time (ns) | Memory (bytes/op) |
|---|--------|-----------|-------------------|
| 1 | Manuel [List×100] | 2650,7 | 6528 |
| 2 | AutoMapper [List×100] | 2876,5 | 7792 |
| 3 | Mapster [List×100] | 3982,4 | 6528 |
| 4 | Return.Map [List×100] | 7973,9 | 21728 |

### Mapper — IReturn Extract→Map→Wrap

| # | Pattern | Time (ns) | Memory (bytes/op) |
|---|---------|-----------|-------------------|
| 1 | IReturn→Extract→Manuel Map→Wrap | 44,4 | 120 |
| 2 | IReturn→Extract→Mapster→Wrap | 52,9 | 120 |
| 3 | IReturn→Extract→AutoMapper→Wrap | 94,5 | 120 |
| 4 | IReturn→Extract→Return.Map→Wrap | 97,4 | 272 |
| 5 | IReturn.Map<>() [Built-in] | 216,0 | 1320 |

### Object Creation

| # | Type | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Raw (doğrudan/direct return) | 1,9 | 0 |
| 2 | new ErrorReturnStruct() [Struct] | 7,0 | 0 |
| 3 | new ErrorReturnStruct<BlogDto>() [Struct] | 8,3 | 0 |
| 4 | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 | 0 |
| 5 | new ErrorReturn("msg") [Pure] | 9,5 | 40 |
| 6 | new SuccessReturn() [Pure] | 9,5 | 40 |
| 7 | new Return(true, "ok", null) [Record] | 12,6 | 56 |
| 8 | new SuccessReturnStruct() [Struct] | 12,7 | 0 |
| 9 | new ErrorReturn<BlogDto>(msg) [Pure] | 13,2 | 48 |
| 10 | new SuccessReturn<BlogDto>(dto) [Pure] | 13,4 | 48 |
| 11 | new Return<BlogDto>(true, dto, "ok", null) [Record<T>] | 17,6 | 64 |
| 12 | Result.Fail("msg") [Full] | 17,9 | 56 |
| 13 | Result.Fail(404, "not found") [Full+ErrCode] | 18,7 | 56 |
| 14 | Result.Ok<BlogDto>(dto) [Full] | 19,6 | 64 |
| 15 | Result.Fail<BlogDto>("msg") [Full] | 20,1 | 64 |
| 16 | Result.Ok() [Full] | 26,1 | 56 |
| 17 | Result.Ok(dto).WithTimestamp() [Full+Ts] | 112,4 | 256 |
| 18 | Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode] | 230,5 | 296 |
| 19 | Result.Ok(dto).WithTraceId() [Full+Ctx] | 236,2 | 352 |
| 20 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 353,4 | 624 |

### Validation — Single Object

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Manuel if/else [Valid] | 10,3 | 0 |
| 2 | ValidateEnum<Severity> [Valid] | 96,9 | 80 |
| 3 | IReturn.Validate() chain [Valid] | 228,2 | 376 |
| 4 | ValidationBuilder 3 kural/rules [Valid] | 279,4 | 376 |
| 5 | ValidationBuilder 3 kural/rules [Invalid] | 302,3 | 536 |
| 6 | ValidationBuilder 6 kural/rules [Valid] | 378,7 | 584 |
| 7 | DataAnnotations [Valid] | 1883,4 | 2720 |
| 8 | DataAnnotations [Invalid] | 2929,6 | 4144 |

### Validation — List (List×100)

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | ValidateList [List×100] | 8460,5 | 7760 |

### Logging Overhead

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | ReturnHooks.OnCreated (no-op) | 4,6 | 0 |
| 2 | Loglama yok/No logging (baseline) | 23,5 | 64 |
| 3 | NullLogger.Log() | 33,4 | 0 |
| 4 | ReturnLogger.Log() [Manuel] | 51,0 | 49 |
| 5 | Console Logger LogInformation | 62,1 | 32 |
| 6 | Result.Fail() + auto-log simülasyonu | 150,2 | 64 |
| 7 | Result.Ok() + auto-log simülasyonu | 169,5 | 64 |

### Pure vs Full — Creation

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Pure new SuccessReturn<BlogDto>(dto) | 13,8 | 48 |
| 2 | Pure Result.Fail<BlogDto>("msg") | 16,7 | 48 |
| 3 | Full new SuccessReturn<BlogDto>(dto) | 17,9 | 64 |
| 4 | Pure Result.Ok(dto) | 18,0 | 48 |
| 5 | Full Result.Fail<BlogDto>("msg") | 20,5 | 64 |
| 6 | Full Result.Ok(dto) | 22,8 | 64 |

### Pure vs Full — Pipeline

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Pure Pipeline: Ok→Status→Data | 18,3 | 48 |
| 2 | Pure Pipeline: Fail→Status→Message | 22,3 | 48 |
| 3 | Full Pipeline: Fail→Status→Message | 25,0 | 64 |
| 4 | Full Pipeline: Ok→Status→Data | 27,6 | 64 |

### Combined Pipeline — Single

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | Raw: return dto (baseline) | 2,1 | 0 |
| 2 | Return: Result.Ok(dto) | 20,3 | 64 |
| 3 | Map (Manuel) + Return | 40,4 | 120 |
| 4 | Map(Manuel) + Validate(3) + Return | 41,9 | 120 |
| 5 | Map (Mapster) + Return | 50,6 | 120 |
| 6 | Map(AutoMapper) + Validate(3) + Return | 90,1 | 120 |
| 7 | CRUD Pure: Create + Read + Update + Delete | 93,3 | 296 |
| 8 | Map (AutoMapper) + Return | 97,1 | 120 |
| 9 | Map (Return.Map) + Return | 98,3 | 272 |
| 10 | CRUD: Create + Read + Update + Delete | 118,1 | 360 |
| 11 | Validate (3 rules) + Return | 240,8 | 440 |
| 12 | Map(Manuel) + Validate(3) + Log | 593,8 | 456 |
| 13 | Map(Mapster) + Validate(3) + Log | 595,2 | 456 |
| 14 | Map(Return.Map) + Validate(3) + Log | 643,1 | 608 |
| 15 | Map(AutoMapper) + Validate(3) + Log | 743,2 | 456 |

### Combined Pipeline — List (List×100)

| # | Test | Time (ns) | Memory (bytes/op) |
|---|------|-----------|-------------------|
| 1 | List Map(Manuel) [100] + Return | 4805,6 | 12928 |
| 2 | List Map(Mapster) [100] + Return | 5514,5 | 12928 |
| 3 | List Map(AutoMapper) [100] + Return | 9722,9 | 12928 |
| 4 | List Map(Return.Map) [100] + Return | 10334,0 | 28128 |

## 1. Object Creation

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Raw (doğrudan/direct return) | 1,9 | 1,9 | 2,0 | 1,9 | 2,0 | 0 |
| 2 | new ErrorReturnStruct() [Struct] | 7,0 | 6,9 | 7,1 | 6,9 | 7,1 | 0 |
| 3 | new ErrorReturnStruct<BlogDto>() [Struct] | 8,3 | 8,3 | 8,3 | 8,1 | 8,3 | 0 |
| 4 | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 | 8,4 | 8,9 | 8,2 | 8,9 | 0 |
| 5 | new ErrorReturn("msg") [Pure] | 9,5 | 9,1 | 11,1 | 8,9 | 11,1 | 40 |
| 6 | new SuccessReturn() [Pure] | 9,5 | 9,5 | 11,0 | 8,6 | 11,0 | 40 |
| 7 | new Return(true, "ok", null) [Record] | 12,6 | 12,1 | 14,8 | 11,1 | 14,8 | 56 |
| 8 | new SuccessReturnStruct() [Struct] | 12,7 | 12,5 | 15,5 | 11,0 | 15,5 | 0 |
| 9 | new ErrorReturn<BlogDto>(msg) [Pure] | 13,2 | 13,1 | 14,1 | 12,6 | 14,1 | 48 |
| 10 | new SuccessReturn<BlogDto>(dto) [Pure] | 13,4 | 13,4 | 14,3 | 12,9 | 14,3 | 48 |
| 11 | new Return<BlogDto>(true, dto, "ok", null) [Record<T>] | 17,6 | 17,0 | 23,6 | 14,5 | 23,6 | 64 |
| 12 | Result.Fail("msg") [Full] | 17,9 | 15,2 | 27,3 | 12,8 | 27,3 | 56 |
| 13 | Result.Fail(404, "not found") [Full+ErrCode] | 18,7 | 18,6 | 20,3 | 17,3 | 20,3 | 56 |
| 14 | Result.Ok<BlogDto>(dto) [Full] | 19,6 | 20,0 | 21,1 | 18,1 | 21,1 | 64 |
| 15 | Result.Fail<BlogDto>("msg") [Full] | 20,1 | 20,0 | 21,9 | 18,7 | 21,9 | 64 |
| 16 | Result.Ok() [Full] | 26,1 | 29,2 | 30,4 | 19,5 | 30,4 | 56 |
| 17 | Result.Ok(dto).WithTimestamp() [Full+Ts] | 112,4 | 110,2 | 122,7 | 107,8 | 122,7 | 256 |
| 18 | Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode] | 230,5 | 227,5 | 246,1 | 221,8 | 246,1 | 296 |
| 19 | Result.Ok(dto).WithTraceId() [Full+Ctx] | 236,2 | 235,4 | 280,6 | 205,7 | 280,6 | 352 |
| 20 | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 353,4 | 347,3 | 396,3 | 340,2 | 396,3 | 624 |

**Fastest:** Raw (doğrudan/direct return) (1,9 ns)
**Slowest:** Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] (353,4 ns — 183,9× slower)

## 2. Mapper Performance (Conversion Times)

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel Blog→BlogDto [Single] | 23,0 | 22,4 | 25,5 | 21,6 | 25,5 | 56 |
| 2 | Manuel (elle/new) [Single] | 25,9 | 24,9 | 29,9 | 23,9 | 29,9 | 56 |
| 3 | IReturn→Extract→Manuel Map→Wrap | 44,4 | 42,7 | 60,4 | 40,2 | 60,4 | 120 |
| 4 | IReturn→Extract→Mapster→Wrap | 52,9 | 53,6 | 55,2 | 48,8 | 55,2 | 120 |
| 5 | Mapster Blog→BlogDto [Single] | 78,6 | 77,6 | 87,6 | 75,3 | 87,6 | 56 |
| 6 | Mapster [Single] | 85,1 | 85,0 | 88,0 | 82,2 | 88,0 | 56 |
| 7 | IReturn→Extract→AutoMapper→Wrap | 94,5 | 94,3 | 105,9 | 87,8 | 105,9 | 120 |
| 8 | IReturn→Extract→Return.Map→Wrap | 97,4 | 97,2 | 111,4 | 89,1 | 111,4 | 272 |
| 9 | Return.Map [Single] | 130,1 | 128,5 | 143,4 | 122,6 | 143,4 | 208 |
| 10 | Return.Map Blog→BlogDto [Single] | 141,2 | 140,5 | 154,0 | 133,7 | 154,0 | 208 |
| 11 | AutoMapper [Single] | 211,8 | 204,7 | 248,1 | 198,8 | 248,1 | 56 |
| 12 | IReturn.Map<>() [Built-in] | 216,0 | 214,1 | 233,6 | 204,2 | 233,6 | 1320 |
| 13 | AutoMapper Blog→BlogDto [Single] | 237,4 | 224,7 | 380,0 | 185,2 | 380,0 | 56 |
| 14 | Manuel [List×100] | 2650,7 | 2668,5 | 2726,5 | 2562,3 | 2726,5 | 6528 |
| 15 | AutoMapper [List×100] | 2876,5 | 2867,6 | 3243,9 | 2737,8 | 3243,9 | 7792 |
| 16 | Mapster [List×100] | 3982,4 | 4036,3 | 4680,0 | 3461,4 | 4680,0 | 6528 |
| 17 | Return.Map [List×100] | 7973,9 | 7908,0 | 8229,2 | 7740,3 | 8229,2 | 21728 |

**Fastest:** Manuel Blog→BlogDto [Single] (23,0 ns)
**Slowest:** Return.Map [List×100] (7973,9 ns — 346,7× slower)

## 3. Validation Times

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Manuel if/else [Valid] | 10,3 | 10,4 | 10,8 | 9,0 | 10,8 | 0 |
| 2 | ValidateEnum<Severity> [Valid] | 96,9 | 99,0 | 103,3 | 89,7 | 103,3 | 80 |
| 3 | IReturn.Validate() chain [Valid] | 228,2 | 227,2 | 247,4 | 216,3 | 247,4 | 376 |
| 4 | ValidationBuilder 3 kural/rules [Valid] | 279,4 | 275,6 | 293,9 | 263,7 | 293,9 | 376 |
| 5 | ValidationBuilder 3 kural/rules [Invalid] | 302,3 | 304,7 | 313,2 | 289,8 | 313,2 | 536 |
| 6 | ValidationBuilder 6 kural/rules [Valid] | 378,7 | 374,8 | 416,8 | 354,0 | 416,8 | 584 |
| 7 | DataAnnotations [Valid] | 1883,4 | 1249,3 | 3906,5 | 1234,5 | 3906,5 | 2720 |
| 8 | DataAnnotations [Invalid] | 2929,6 | 2420,1 | 3844,7 | 2375,5 | 3844,7 | 4144 |
| 9 | ValidateList [List×100] | 8460,5 | 8460,2 | 8629,9 | 8280,5 | 8629,9 | 7760 |

**Fastest:** Manuel if/else [Valid] (10,3 ns)
**Slowest:** ValidateList [List×100] (8460,5 ns — 822,4× slower)

## 4. Logging Overhead

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | ReturnHooks.OnCreated (no-op) | 4,6 | 4,6 | 4,7 | 4,6 | 4,7 | 0 |
| 2 | Loglama yok/No logging (baseline) | 23,5 | 21,6 | 32,0 | 20,0 | 32,0 | 64 |
| 3 | NullLogger.Log() | 33,4 | 33,5 | 33,9 | 32,7 | 33,9 | 0 |
| 4 | ReturnLogger.Log() [Manuel] | 51,0 | 50,2 | 56,8 | 44,2 | 56,8 | 49 |
| 5 | Console Logger LogInformation | 62,1 | 61,5 | 65,0 | 59,6 | 65,0 | 32 |
| 6 | Result.Fail() + auto-log simülasyonu | 150,2 | 88,8 | 333,0 | 75,7 | 333,0 | 64 |
| 7 | Result.Ok() + auto-log simülasyonu | 169,5 | 68,3 | 453,4 | 65,4 | 453,4 | 64 |

**Fastest:** ReturnHooks.OnCreated (no-op) (4,6 ns)
**Slowest:** Result.Ok() + auto-log simülasyonu (169,5 ns — 36,8× slower)

## 5. Struct vs Record Comparison

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Struct CriticalReturnStruct oluşturma | 3,6 | 3,6 | 3,8 | 3,6 | 3,8 | 0 |
| 2 | Record.Data erişimi | 3,7 | 3,7 | 3,8 | 3,7 | 3,8 | 0 |
| 3 | Record.Status erişimi | 4,1 | 4,1 | 4,2 | 4,1 | 4,2 | 0 |
| 4 | Struct.Status erişimi | 5,2 | 5,0 | 5,8 | 5,0 | 5,8 | 0 |
| 5 | Struct.Data erişimi | 5,2 | 5,2 | 5,3 | 5,1 | 5,3 | 0 |
| 6 | Struct ErrorReturnStruct<T> oluşturma | 7,5 | 7,5 | 7,5 | 7,4 | 7,5 | 0 |
| 7 | Struct SuccessReturnStruct<T> oluşturma | 7,9 | 7,8 | 7,9 | 7,8 | 7,9 | 0 |
| 8 | Record.CheckStatusAndData | 7,9 | 7,9 | 8,1 | 7,7 | 8,1 | 0 |
| 9 | Struct.CheckStatusAndData | 8,5 | 8,5 | 8,6 | 8,5 | 8,6 | 0 |
| 10 | Struct WarningReturnStruct oluşturma | 14,8 | 14,4 | 16,4 | 14,2 | 16,4 | 0 |
| 11 | Record CriticalReturn oluşturma | 15,2 | 15,0 | 18,2 | 13,5 | 18,2 | 56 |
| 12 | Record WarningReturn oluşturma | 19,0 | 13,5 | 27,8 | 12,7 | 27,8 | 56 |
| 13 | Record ErrorReturn<T> oluşturma | 25,0 | 19,6 | 43,0 | 17,6 | 43,0 | 64 |
| 14 | Record SuccessReturn<T> oluşturma | 26,7 | 20,5 | 50,1 | 19,0 | 50,1 | 64 |
| 15 | Struct→IReturn boxing | 35,0 | 38,8 | 45,2 | 22,8 | 45,2 | 56 |
| 16 | Record List oluşturma [100] | 2157,8 | 2170,6 | 2237,8 | 2064,3 | 2237,8 | 7344 |
| 17 | Struct List oluşturma [100] | 2316,0 | 2203,1 | 3037,4 | 2141,3 | 3037,4 | 4984 |

**Fastest:** Struct CriticalReturnStruct oluşturma (3,6 ns)
**Slowest:** Struct List oluşturma [100] (2316,0 ns — 637,0× slower)

## 6. Pure vs Full Return Comparison

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Pure IReturn.Status kontrolü | 3,3 | 3,3 | 3,4 | 3,3 | 3,4 | 0 |
| 2 | Full IReturn<T>.Data erişimi | 3,6 | 3,6 | 3,6 | 3,6 | 3,6 | 0 |
| 3 | Full IReturn.Status kontrolü | 3,7 | 3,7 | 3,8 | 3,7 | 3,8 | 0 |
| 4 | Pure IReturn<T>.Data erişimi | 3,8 | 3,6 | 4,8 | 3,6 | 4,8 | 0 |
| 5 | Pure new SuccessReturn<BlogDto>(dto) | 13,8 | 13,2 | 17,5 | 13,0 | 17,5 | 48 |
| 6 | Pure Result.Fail<BlogDto>("msg") | 16,7 | 16,5 | 19,2 | 15,8 | 19,2 | 48 |
| 7 | Full new SuccessReturn<BlogDto>(dto) | 17,9 | 17,4 | 21,1 | 16,8 | 21,1 | 64 |
| 8 | Pure Result.Ok(dto) | 18,0 | 15,4 | 34,0 | 15,3 | 34,0 | 48 |
| 9 | Pure Pipeline: Ok→Status→Data | 18,3 | 18,1 | 20,3 | 16,6 | 20,3 | 48 |
| 10 | Full Result.Fail<BlogDto>("msg") | 20,5 | 20,3 | 22,6 | 19,1 | 22,6 | 64 |
| 11 | Pure Pipeline: Fail→Status→Message | 22,3 | 20,4 | 27,6 | 19,4 | 27,6 | 48 |
| 12 | Full Result.Ok(dto) | 22,8 | 22,1 | 27,4 | 20,5 | 27,4 | 64 |
| 13 | Full Pipeline: Fail→Status→Message | 25,0 | 24,5 | 27,9 | 23,1 | 27,9 | 64 |
| 14 | Full Pipeline: Ok→Status→Data | 27,6 | 25,4 | 37,6 | 23,1 | 37,6 | 64 |
| 15 | Pure: Ok(blog)→Manuel Map→BlogDto | 108,1 | 107,4 | 115,6 | 104,1 | 115,6 | 304 |
| 16 | Full: Ok(blog)→Map→BlogDto | 249,3 | 242,5 | 289,7 | 239,6 | 289,7 | 1384 |

**Fastest:** Pure IReturn.Status kontrolü (3,3 ns)
**Slowest:** Full: Ok(blog)→Map→BlogDto (249,3 ns — 75,5× slower)

## 7. Combined Pipeline

| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |
|---|------|-----------|-------------|----------|----------|----------|-------------------|
| 1 | Raw: return dto (baseline) | 2,1 | 2,1 | 2,2 | 2,0 | 2,2 | 0 |
| 2 | Return: Result.Ok(dto) | 20,3 | 20,0 | 23,4 | 19,2 | 23,4 | 64 |
| 3 | Map (Manuel) + Return | 40,4 | 39,4 | 45,1 | 37,3 | 45,1 | 120 |
| 4 | Map(Manuel) + Validate(3) + Return | 41,9 | 42,7 | 47,7 | 37,4 | 47,7 | 120 |
| 5 | Map (Mapster) + Return | 50,6 | 51,0 | 53,8 | 47,8 | 53,8 | 120 |
| 6 | Map(AutoMapper) + Validate(3) + Return | 90,1 | 89,3 | 95,9 | 86,8 | 95,9 | 120 |
| 7 | CRUD Pure: Create + Read + Update + Delete | 93,3 | 96,3 | 98,1 | 86,4 | 98,1 | 296 |
| 8 | Map (AutoMapper) + Return | 97,1 | 92,0 | 119,3 | 85,8 | 119,3 | 120 |
| 9 | Map (Return.Map) + Return | 98,3 | 97,6 | 109,5 | 91,4 | 109,5 | 272 |
| 10 | CRUD: Create + Read + Update + Delete | 118,1 | 115,7 | 135,6 | 109,7 | 135,6 | 360 |
| 11 | Validate (3 rules) + Return | 240,8 | 240,3 | 251,5 | 231,9 | 251,5 | 440 |
| 12 | Map(Manuel) + Validate(3) + Log | 593,8 | 611,2 | 652,7 | 507,5 | 652,7 | 456 |
| 13 | Map(Mapster) + Validate(3) + Log | 595,2 | 614,2 | 644,1 | 495,5 | 644,1 | 456 |
| 14 | Map(Return.Map) + Validate(3) + Log | 643,1 | 645,6 | 720,1 | 586,2 | 720,1 | 608 |
| 15 | Map(AutoMapper) + Validate(3) + Log | 743,2 | 670,2 | 1329,5 | 541,7 | 1329,5 | 456 |
| 16 | List Map(Manuel) [100] + Return | 4805,6 | 4880,1 | 4910,3 | 4569,8 | 4910,3 | 12928 |
| 17 | List Map(Mapster) [100] + Return | 5514,5 | 5508,3 | 5611,4 | 5445,3 | 5611,4 | 12928 |
| 18 | List Map(AutoMapper) [100] + Return | 9722,9 | 9749,6 | 9884,4 | 9445,1 | 9884,4 | 12928 |
| 19 | List Map(Return.Map) [100] + Return | 10334,0 | 10252,0 | 10935,1 | 9917,4 | 10935,1 | 28128 |

**Fastest:** Raw: return dto (baseline) (2,1 ns)
**Slowest:** List Map(Return.Map) [100] + Return (10334,0 ns — 4920,3× slower)

## Cross Analysis

### Mapper Comparison Summary (Single Object)

| Mapper | Mean (ns) | Memory (bytes/op) |
|--------|-----------|-------------------|
| Manuel (elle/new) [Single] | 25,9 | 56 |
| AutoMapper [Single] | 211,8 | 56 |
| Mapster [Single] | 85,1 | 56 |
| Return.Map [Single] | 130,1 | 208 |

### Mapper Comparison Summary (List / List×100)

| Mapper | Mean (ns) | Memory (bytes/op) |
|--------|-----------|-------------------|
| Manuel [List×100] | 2650,7 | 6528 |
| AutoMapper [List×100] | 2876,5 | 7792 |
| Mapster [List×100] | 3982,4 | 6528 |
| Return.Map [List×100] | 7973,9 | 21728 |

### IReturn Mapper Comparison

Extract data from IReturn<T>, map with external mapper, wrap back in IReturn<T>.

| Pattern | Mean (ns) | Memory (bytes/op) |
|---------|-----------|-------------------|
| IReturn→Extract→Manuel Map→Wrap | 44,4 | 120 |
| IReturn→Extract→Mapster→Wrap | 52,9 | 120 |
| IReturn→Extract→AutoMapper→Wrap | 94,5 | 120 |
| IReturn→Extract→Return.Map→Wrap | 97,4 | 272 |
| IReturn.Map<>() [Built-in] | 216,0 | 1320 |

### Creation Comparison Summary

| Type | Mean (ns) | Memory (bytes/op) |
|------|-----------|-------------------|
| Raw (doğrudan/direct return) | 1,9 | 0 |
| Result.Ok<BlogDto>(dto) [Full] | 19,6 | 64 |
| new SuccessReturn<BlogDto>(dto) [Pure] | 13,4 | 48 |
| new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 | 0 |

### Memory Usage Comparison

Top memory consumers (bytes/op, descending).

| # | Category | Test | Memory (bytes/op) | Time (ns) |
|---|----------|------|-------------------|-----------|
| 1 | Combined | List Map(Return.Map) [100] + Return | 28128 | 10334,0 |
| 2 | Mapper | Return.Map [List×100] | 21728 | 7973,9 |
| 3 | Combined | List Map(Manuel) [100] + Return | 12928 | 4805,6 |
| 4 | Combined | List Map(AutoMapper) [100] + Return | 12928 | 9722,9 |
| 5 | Combined | List Map(Mapster) [100] + Return | 12928 | 5514,5 |
| 6 | Mapper | AutoMapper [List×100] | 7792 | 2876,5 |
| 7 | Validation | ValidateList [List×100] | 7760 | 8460,5 |
| 8 | Struct vs Record | Record List oluşturma [100] | 7344 | 2157,8 |
| 9 | Mapper | Manuel [List×100] | 6528 | 2650,7 |
| 10 | Mapper | Mapster [List×100] | 6528 | 3982,4 |
| 11 | Struct vs Record | Struct List oluşturma [100] | 4984 | 2316,0 |
| 12 | Validation | DataAnnotations [Invalid] | 4144 | 2929,6 |
| 13 | Validation | DataAnnotations [Valid] | 2720 | 1883,4 |
| 14 | Pure vs Full | Full: Ok(blog)→Map→BlogDto | 1384 | 249,3 |
| 15 | Mapper | IReturn.Map<>() [Built-in] | 1320 | 216,0 |
| 16 | Creation | Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts] | 624 | 353,4 |
| 17 | Combined | Map(Return.Map) + Validate(3) + Log | 608 | 643,1 |
| 18 | Validation | ValidationBuilder 6 kural/rules [Valid] | 584 | 378,7 |
| 19 | Validation | ValidationBuilder 3 kural/rules [Invalid] | 536 | 302,3 |
| 20 | Combined | Map(Manuel) + Validate(3) + Log | 456 | 593,8 |

### Zero Allocation Champions

| # | Category | Test | Time (ns) |
|---|----------|------|-----------|
| 1 | Creation | Raw (doğrudan/direct return) | 1,9 |
| 2 | Combined | Raw: return dto (baseline) | 2,1 |
| 3 | Pure vs Full | Pure IReturn.Status kontrolü | 3,3 |
| 4 | Pure vs Full | Full IReturn<T>.Data erişimi | 3,6 |
| 5 | Struct vs Record | Struct CriticalReturnStruct oluşturma | 3,6 |
| 6 | Pure vs Full | Full IReturn.Status kontrolü | 3,7 |
| 7 | Struct vs Record | Record.Data erişimi | 3,7 |
| 8 | Pure vs Full | Pure IReturn<T>.Data erişimi | 3,8 |
| 9 | Struct vs Record | Record.Status erişimi | 4,1 |
| 10 | Logging | ReturnHooks.OnCreated (no-op) | 4,6 |
| 11 | Struct vs Record | Struct.Status erişimi | 5,2 |
| 12 | Struct vs Record | Struct.Data erişimi | 5,2 |
| 13 | Creation | new ErrorReturnStruct() [Struct] | 7,0 |
| 14 | Struct vs Record | Struct ErrorReturnStruct<T> oluşturma | 7,5 |
| 15 | Struct vs Record | Struct SuccessReturnStruct<T> oluşturma | 7,9 |
| 16 | Struct vs Record | Record.CheckStatusAndData | 7,9 |
| 17 | Creation | new ErrorReturnStruct<BlogDto>() [Struct] | 8,3 |
| 18 | Creation | new SuccessReturnStruct<BlogDto>(dto) [Struct] | 8,5 |
| 19 | Struct vs Record | Struct.CheckStatusAndData | 8,5 |
| 20 | Validation | Manuel if/else [Valid] | 10,3 |
| 21 | Creation | new SuccessReturnStruct() [Struct] | 12,7 |
| 22 | Struct vs Record | Struct WarningReturnStruct oluşturma | 14,8 |
| 23 | Logging | NullLogger.Log() | 33,4 |

## Conclusion

- **Mapping one object:** Code written by hand is the fastest (25.9 ns), followed by Mapster (85.1), Return.Map (130.1) and AutoMapper (211.8).
- **A list of 100 items:** The order changes: by hand 2650.7 ns, AutoMapper 2876.5, Mapster 3982.4, Return.Map 7973.9. Here Return.Map is both the slowest and the one that allocates the most (21728 bytes).
- **`IReturn.Map<>()`:** Slower than taking the data out, mapping it and wrapping it again: 216.0 ns instead of 97.4 ns, and 1320 bytes instead of 272. Without a configuration 2.0.0 created a new mapper on every call, 2.1.0 uses a single one; there is no new measurement.
- **Struct types:** `SuccessReturnStruct<T>` takes 7.9 ns and no memory, `SuccessReturn<T>` 26.7 ns and 64 bytes. A struct assigned to an `IReturn` is boxed: 35.0 ns and 56 bytes.
- **Return.Pure:** `Result.Ok(dto)` takes 18.0 ns and 48 bytes, 22.8 ns and 64 bytes in the main package.
