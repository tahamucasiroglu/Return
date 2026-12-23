using System.Reflection;
using Return.Map.Extensions;

namespace Return.Map.Tests;

internal static class StaticMapper
{
	// Configure null kabul etmiyor; "hiç yapılandırılmamış" duruma yalnız testler döner.
	public static void Reset() =>
		typeof(ReturnMappingExtensions)
			.GetField("_mapper", BindingFlags.NonPublic | BindingFlags.Static)!
			.SetValue(null, null);
}
