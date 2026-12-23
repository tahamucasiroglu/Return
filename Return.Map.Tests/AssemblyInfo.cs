using Xunit;

// ReturnMappingExtensions.Configure ve ReturnHooks süreç genelinde tek durum tutar.
// Sınıflar paralel koşarsa bir testin eşleyicisi başka testin sonucuna karışır.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
