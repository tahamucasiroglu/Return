# Return v2.0.0 CRUD Live Test Results

**Date:** 2026-04-26 23:31:14
**Machine:** TAHA
**Database:** SQL Server LocalDB
**Passed:** 18/18
**Failed:** 0/18

---

## Test Details

Her varyant icin 6 CRUD testi yapilir:
1. **Add** (POST /api/blog) - Yeni blog olusturur
2. **GetAll** (GET /api/blog) - Tum bloglari listeler
3. **GetById** (GET /api/blog/{id}) - Eklenen blogu bulur
4. **NotFound** (GET /api/blog/99999) - Olmayan id icin 404 doner
5. **Delete** (DELETE /api/blog/{id}) - Eklenen blogu siler
6. **VerifyDel** (GET /api/blog/{id}) - Silinen blog icin 404 doner

## Results

| # | Variant | Add | GetAll | GetById | NotFound | Delete | VerifyDel | Result |
|---|---------|-----|--------|---------|----------|--------|-----------|--------|
| 1 | AutoMapper_Serilog_Return | OK | OK | OK | OK | OK | OK | PASS |
| 2 | AutoMapper_Serilog_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 3 | AutoMapper_MEL_Return | OK | OK | OK | OK | OK | OK | PASS |
| 4 | AutoMapper_MEL_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 5 | AutoMapper_None_Return | OK | OK | OK | OK | OK | OK | PASS |
| 6 | AutoMapper_None_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 7 | Mapster_Serilog_Return | OK | OK | OK | OK | OK | OK | PASS |
| 8 | Mapster_Serilog_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 9 | Mapster_MEL_Return | OK | OK | OK | OK | OK | OK | PASS |
| 10 | Mapster_MEL_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 11 | Mapster_None_Return | OK | OK | OK | OK | OK | OK | PASS |
| 12 | Mapster_None_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 13 | Default_Serilog_Return | OK | OK | OK | OK | OK | OK | PASS |
| 14 | Default_Serilog_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 15 | Default_MEL_Return | OK | OK | OK | OK | OK | OK | PASS |
| 16 | Default_MEL_Pure | OK | OK | OK | OK | OK | OK | PASS |
| 17 | Default_None_Return | OK | OK | OK | OK | OK | OK | PASS |
| 18 | Default_None_Pure | OK | OK | OK | OK | OK | OK | PASS |

## Conclusion

**Tum 18 varyant 6/6 CRUD testini gecti.** Her kombinasyon (mapper x logger x return tipi) basariyla calismaktadir.

- Tum POST islemleri blog olusturdu ve dogru id dondu
- Tum GET islemleri veriyi dogru sekilde getirdi
- Tum 404 kontrolleri dogru calisti (olmayan id, silinen id)
- Tum DELETE islemleri basarili oldu
