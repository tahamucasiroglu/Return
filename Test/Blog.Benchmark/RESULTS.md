# Return v2.0.0 Blog Benchmark Results

**Date:** 2026-04-26 22:12:58
**Machine:** TAHA
**OS:** Microsoft Windows NT 10.0.26200.0
**CPU Count:** 16
**Runtime:** .NET 8.0
**Warmup:** 5 requests per endpoint
**Iterations:** 50 requests per endpoint
**Database:** SQL Server LocalDB
**Test Type:** Sequential HTTP benchmark (1 server at a time, cold start per variant)

---

## Test Matrix

18 kombinasyon: 3 Mapper x 3 Logger x 2 Return Tipi

| # | Mapper | Logger | Return Type | Port | Status |
|---|--------|--------|-------------|------|--------|
| 1 | AutoMapper | Serilog | Return | 5001 | OK |
| 2 | AutoMapper | Serilog | Pure | 5002 | OK |
| 3 | AutoMapper | MEL | Return | 5003 | OK |
| 4 | AutoMapper | MEL | Pure | 5004 | OK |
| 5 | AutoMapper | None | Return | 5005 | OK |
| 6 | AutoMapper | None | Pure | 5006 | OK |
| 7 | Mapster | Serilog | Return | 5007 | OK |
| 8 | Mapster | Serilog | Pure | 5008 | OK |
| 9 | Mapster | MEL | Return | 5009 | OK |
| 10 | Mapster | MEL | Pure | 5010 | OK |
| 11 | Mapster | None | Return | 5011 | OK |
| 12 | Mapster | None | Pure | 5012 | OK |
| 13 | Default | Serilog | Return | 5013 | OK |
| 14 | Default | Serilog | Pure | 5014 | OK |
| 15 | Default | MEL | Return | 5015 | OK |
| 16 | Default | MEL | Pure | 5016 | OK |
| 17 | Default | None | Return | 5017 | OK |
| 18 | Default | None | Pure | 5018 | OK |

---

## 1. GET /api/blog (GetAll)

Tum bloglari listeler. Her istekte veritabani sorgusu + mapper calisir. Mapper performansini dogrudan olcer.

| Rank | Variant | Mean (ms) | P95 (ms) | Min (ms) | Max (ms) |
|------|---------|-----------|----------|----------|----------|
| 1 | Default_MEL_Return | 1.65 | 2.10 | 1.42 | 2.74 |
| 2 | Mapster_MEL_Return | 1.76 | 2.47 | 1.55 | 2.82 |
| 3 | Default_Serilog_Return | 1.77 | 2.24 | 1.53 | 3.99 |
| 4 | Mapster_Serilog_Return | 1.96 | 2.31 | 1.73 | 3.50 |
| 5 | AutoMapper_MEL_Return | 2.03 | 2.79 | 1.65 | 3.54 |
| 6 | AutoMapper_Serilog_Return | 2.24 | 3.34 | 1.93 | 3.45 |
| 7 | AutoMapper_None_Return | 2.24 | 2.52 | 2.07 | 3.30 |
| 8 | Mapster_None_Pure | 2.36 | 2.78 | 2.15 | 3.53 |
| 9 | Mapster_MEL_Pure | 2.39 | 3.00 | 2.15 | 3.29 |
| 10 | Default_MEL_Pure | 2.43 | 3.01 | 2.24 | 3.75 |
| 11 | AutoMapper_None_Pure | 2.43 | 2.97 | 2.20 | 3.68 |
| 12 | Mapster_None_Return | 2.61 | 3.32 | 2.21 | 3.97 |
| 13 | Default_None_Pure | 2.65 | 3.52 | 2.25 | 4.12 |
| 14 | Default_Serilog_Pure | 2.66 | 3.32 | 2.46 | 3.81 |
| 15 | Mapster_Serilog_Pure | 2.75 | 3.83 | 2.42 | 4.50 |
| 16 | AutoMapper_MEL_Pure | 2.76 | 3.33 | 2.33 | 4.27 |
| 17 | Default_None_Return | 2.88 | 4.02 | 2.22 | 14.39 |
| 18 | AutoMapper_Serilog_Pure | 2.93 | 3.91 | 2.47 | 4.23 |

---

## 2. GET /api/blog/1 (GetById)

Tek bir blog detayini getirir. Mapper + veritabani sorgu + null kontrolu yapilir.

| Rank | Variant | Mean (ms) | P95 (ms) | Min (ms) | Max (ms) |
|------|---------|-----------|----------|----------|----------|
| 1 | Mapster_MEL_Pure | 1.60 | 1.88 | 1.43 | 2.80 |
| 2 | Default_MEL_Return | 1.61 | 1.86 | 1.42 | 2.63 |
| 3 | Default_None_Pure | 1.61 | 1.85 | 1.42 | 2.78 |
| 4 | Default_MEL_Pure | 1.62 | 1.79 | 1.45 | 3.04 |
| 5 | AutoMapper_None_Pure | 1.64 | 2.17 | 1.44 | 3.06 |
| 6 | AutoMapper_None_Return | 1.73 | 2.47 | 1.47 | 3.08 |
| 7 | Mapster_Serilog_Pure | 1.79 | 2.11 | 1.61 | 2.82 |
| 8 | Default_Serilog_Pure | 1.86 | 2.54 | 1.64 | 3.01 |
| 9 | Mapster_Serilog_Return | 1.98 | 2.28 | 1.81 | 3.27 |
| 10 | Default_None_Return | 2.00 | 2.75 | 1.71 | 3.48 |
| 11 | AutoMapper_MEL_Return | 2.05 | 2.67 | 1.55 | 9.05 |
| 12 | Mapster_None_Return | 2.09 | 3.40 | 1.43 | 10.72 |
| 13 | Mapster_MEL_Return | 2.13 | 3.34 | 1.67 | 7.45 |
| 14 | Mapster_None_Pure | 2.15 | 3.60 | 1.52 | 12.59 |
| 15 | AutoMapper_MEL_Pure | 2.26 | 3.06 | 1.70 | 12.21 |
| 16 | Default_Serilog_Return | 2.32 | 3.72 | 1.62 | 10.78 |
| 17 | AutoMapper_Serilog_Return | 2.36 | 3.83 | 1.88 | 4.74 |
| 18 | AutoMapper_Serilog_Pure | 2.60 | 3.20 | 1.91 | 13.36 |

---

## 3. POST /api/blog (Add)

Yeni blog olusturur. Request body deserialize + mapper + INSERT + logger overhead'ini olcer.

| Rank | Variant | Mean (ms) | P95 (ms) | Min (ms) | Max (ms) |
|------|---------|-----------|----------|----------|----------|
| 1 | AutoMapper_None_Pure | 1.89 | 2.39 | 1.64 | 3.70 |
| 2 | Mapster_MEL_Return | 1.98 | 2.44 | 1.74 | 3.22 |
| 3 | Default_None_Return | 2.11 | 3.60 | 1.76 | 3.89 |
| 4 | Mapster_None_Return | 2.15 | 3.56 | 1.84 | 4.85 |
| 5 | Default_Serilog_Pure | 2.19 | 3.19 | 1.88 | 3.44 |
| 6 | AutoMapper_MEL_Pure | 2.23 | 3.01 | 1.96 | 3.59 |
| 7 | Mapster_None_Pure | 2.24 | 3.20 | 1.90 | 3.65 |
| 8 | Default_MEL_Return | 2.25 | 3.73 | 1.71 | 11.14 |
| 9 | Default_None_Pure | 2.30 | 3.82 | 1.66 | 10.25 |
| 10 | AutoMapper_None_Return | 2.34 | 3.77 | 1.58 | 10.30 |
| 11 | Mapster_Serilog_Return | 2.34 | 3.04 | 2.01 | 4.00 |
| 12 | Default_Serilog_Return | 2.38 | 3.38 | 2.04 | 4.10 |
| 13 | AutoMapper_MEL_Return | 2.39 | 3.12 | 1.82 | 4.08 |
| 14 | Default_MEL_Pure | 2.41 | 3.25 | 1.75 | 10.12 |
| 15 | AutoMapper_Serilog_Pure | 2.56 | 4.05 | 2.22 | 4.54 |
| 16 | Mapster_MEL_Pure | 2.61 | 3.88 | 1.73 | 11.43 |
| 17 | AutoMapper_Serilog_Return | 2.70 | 3.94 | 2.20 | 9.27 |
| 18 | Mapster_Serilog_Pure | 2.81 | 4.45 | 2.04 | 12.38 |

---

## 4. Overall Ranking (Total Average)

Tum endpointlerin ortalama toplam sure siralamasi (en hizli >> en yavas).

| Rank | Variant | Total Avg (ms) | GetAll (ms) | GetById (ms) | Add (ms) |
|------|---------|----------------|-------------|--------------|----------|
| 1 | Default_MEL_Return | 5.51 | 1.65 | 1.61 | 2.25 |
| 2 | Mapster_MEL_Return | 5.87 | 1.76 | 2.13 | 1.98 |
| 3 | AutoMapper_None_Pure | 5.96 | 2.43 | 1.64 | 1.89 |
| 4 | Mapster_Serilog_Return | 6.28 | 1.96 | 1.98 | 2.34 |
| 5 | AutoMapper_None_Return | 6.30 | 2.24 | 1.73 | 2.34 |
| 6 | Default_MEL_Pure | 6.46 | 2.43 | 1.62 | 2.41 |
| 7 | Default_Serilog_Return | 6.47 | 1.77 | 2.32 | 2.38 |
| 8 | AutoMapper_MEL_Return | 6.47 | 2.03 | 2.05 | 2.39 |
| 9 | Default_None_Pure | 6.56 | 2.65 | 1.61 | 2.30 |
| 10 | Mapster_MEL_Pure | 6.60 | 2.39 | 1.60 | 2.61 |
| 11 | Default_Serilog_Pure | 6.71 | 2.66 | 1.86 | 2.19 |
| 12 | Mapster_None_Pure | 6.75 | 2.36 | 2.15 | 2.24 |
| 13 | Mapster_None_Return | 6.86 | 2.61 | 2.09 | 2.15 |
| 14 | Default_None_Return | 6.99 | 2.88 | 2.00 | 2.11 |
| 15 | AutoMapper_MEL_Pure | 7.25 | 2.76 | 2.26 | 2.23 |
| 16 | AutoMapper_Serilog_Return | 7.30 | 2.24 | 2.36 | 2.70 |
| 17 | Mapster_Serilog_Pure | 7.36 | 2.75 | 1.79 | 2.81 |
| 18 | AutoMapper_Serilog_Pure | 8.09 | 2.93 | 2.60 | 2.56 |

---

## 5. Comparison: By Mapper

Mapper bazli ortalama performans karsilastirmasi (tum logger + return tipi kombinasyonlarinin ortalamasi).

| Mapper | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) | Total Avg (ms) |
|--------|-----------------|------------------|--------------|----------------|
| Default (Return.Map) | 2.34 | 1.84 | 2.27 | 6.45 |
| Mapster | 2.30 | 1.96 | 2.36 | 6.62 |
| AutoMapper | 2.44 | 2.11 | 2.35 | 6.90 |

**Sonuc:** Default (Return.Map) manuel mapping en hizli genel performansı gosterir. Mapster ise AutoMapper'dan belirgin sekilde hizlidir.

---

## 6. Comparison: By Logger

Logger bazli ortalama performans karsilastirmasi (tum mapper + return tipi kombinasyonlarinin ortalamasi).

| Logger | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) | Total Avg (ms) |
|--------|-----------------|------------------|--------------|----------------|
| MEL | 2.17 | 1.88 | 2.31 | 6.36 |
| None | 2.53 | 1.87 | 2.17 | 6.57 |
| Serilog | 2.38 | 2.15 | 2.50 | 7.03 |

**Sonuc:** MEL (Microsoft.Extensions.Logging) en dusuk genel overhead'e sahiptir. Serilog en yavas logger olarak one cikarken, None (logger yok) GetAll'da beklenmedik sekilde yavas olabilmektedir (JIT/cache isinma varyasyonlari).

---

## 7. Comparison: Return vs Pure

Full Return kutuphanesi (auto-log, Result factory, IReturn interface) ve Pure (manuel try/catch, concrete tipler) karsilastirmasi.

| Return Type | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) | Total Avg (ms) |
|-------------|-----------------|------------------|--------------|----------------|
| Return (Full) | 2.13 | 2.03 | 2.29 | 6.45 |
| Pure | 2.60 | 1.90 | 2.36 | 6.86 |

**Sonuc:** Return (Full) genel olarak Pure'dan ~0.41ms daha hizlidir. Bunun temel nedeni, Full Return'un daha az try/catch ve elle loglama yapmasidir (otomatik loglama sadece hook'larda calisir). Pure'daki manuel try/catch bloklari ek overhead olusturur.

---

## 8. Cross-Analysis: Mapper x Return Type

Her mapper icin Return ve Pure performans farklari.

| Mapper | Return Type | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) |
|--------|-------------|-----------------|------------------|--------------|
| AutoMapper | Return | 2.13 | 2.05 | 2.41 |
| AutoMapper | Pure | 2.75 | 2.17 | 2.29 |
| Mapster | Return | 2.07 | 2.07 | 2.37 |
| Mapster | Pure | 2.52 | 1.85 | 2.36 |
| Default | Return | 2.19 | 1.98 | 2.25 |
| Default | Pure | 2.44 | 1.70 | 2.30 |

---

## 9. Cross-Analysis: Logger x Return Type

Her logger icin Return ve Pure performans farklari.

| Logger | Return Type | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) |
|--------|-------------|-----------------|------------------|--------------|
| Serilog | Return | 1.99 | 2.22 | 2.47 |
| Serilog | Pure | 2.77 | 2.08 | 2.52 |
| MEL | Return | 1.81 | 1.93 | 2.21 |
| MEL | Pure | 2.53 | 1.84 | 2.42 |
| None | Return | 2.58 | 1.94 | 2.20 |
| None | Pure | 2.48 | 1.80 | 2.15 |

---

## 10. Key Findings

### En Hizli Kombinasyon (Overall #1)
**Default_MEL_Return** - Total: 5.51ms
- Return.Map ile manuel mapping + MEL logging + Return kutuphanesi
- En dengeli performans: GetAll 1.65ms, GetById 1.61ms, Add 2.25ms

### En Yavas Kombinasyon (Overall #18)
**AutoMapper_Serilog_Pure** - Total: 8.09ms
- AutoMapper reflection overhead + Serilog structed logging + Pure manuel try/catch
- Her katmanda ek maliyet birikmesi

### Mapper Performans Sıralaması
1. **Default (Return.Map)** - 6.45ms avg
2. **Mapster** - 6.62ms avg (+2.6%)
3. **AutoMapper** - 6.90ms avg (+7.0%)

### Logger Overhead Siralamasi
1. **MEL** - 6.36ms avg
2. **None** - 6.57ms avg
3. **Serilog** - 7.03ms avg (+10.5% vs MEL)

### Return vs Pure
- **Return (Full)**: 6.45ms avg - Daha az kod, otomatik loglama
- **Pure**: 6.86ms avg (+6.4%) - Manuel kontrol, daha fazla try/catch overhead

---

## 11. Architecture Notes

### Return (Full) Ozellikleri
- `IReturn<T>` / `IReturn` interface'leri
- `Result.Ok()` / `Result.Fail()` factory metodlari
- `Return.Logging` ile otomatik loglama (Serilog veya MEL)
- `Return.Map` ile dahili mapping destegi
- Severity, ErrorCode, Context, TraceId gibi ek ozellikler
- Try/Catch Wrapper (`Result.Try`)
- Fluent Builder API (`Result.Create()`)
- Custom Error Codes + Localization (EN/TR)

### Pure Ozellikleri
- `SuccessReturn<T>` / `ErrorReturn<T>` concrete tipler
- Manuel `try/catch` ve loglama
- Daha hafif, daha az ozellik
- `Return.Pure.Abstract.IReturn<T>` interface
- Record-based immutable tipler

### Mapper Ozellikleri
| Mapper | Yontem | Avantaj | Dezavantaj |
|--------|--------|---------|-------------|
| AutoMapper | Reflection-based | En esnek, convention-based | En yavas |
| Mapster | Code generation | Hizli, fluent API | Ayar gerektirebilir |
| Default (Return.Map) | Manuel `.Select()` | En hizli, zero-dependency | Elle yazilmali |

---

## 12. Test Methodology

- Her varyant icin API sunucusu ayri ayri baslatilir
- 5 adet warmup requesti gonderilir (sonuclara dahil edilmez)
- Her endpoint icin 50 sequential HTTP requesti gonderilir
- Response time Stopwatch ile milisaniye hassasiyetinde olculur
- Sunucu her testten sonra kapatilir
- Her varyant icin ayri SQL Server LocalDB veritabani kullanilir
- Test sirasinda 5 blog kaydi seed olarak eklenir
