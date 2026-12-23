using Xunit;

// ReturnHooks, ReturnLocalization ve ReturnLogExtensions süreç genelinde tek durum tutar.
// Sınıflar paralel koşarsa bir testin ürettiği sonuç başka testin hook'una ya da mesaj kaydına karışır.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
