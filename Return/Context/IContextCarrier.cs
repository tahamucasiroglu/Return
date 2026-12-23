using Return.Abstract;

namespace Return.Context;

/// <summary>
/// [TR] Bağlamı değiştirilmiş kopyasını üretebilen struct sonuçlar. Tip parametresi bilinmeden kopyalamak için.
/// <para></para>
/// [EN] Struct results that can produce a copy with a different context, without knowing the type parameter.
/// </summary>
internal interface IContextCarrier
{
	IReturn WithContextCore(ReturnContext context);
}
