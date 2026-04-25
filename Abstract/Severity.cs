namespace Return.Abstract;

/// <summary>
/// [TR] Return sonuçlarının önem seviyesini belirtir.
/// <para></para>
/// [EN] Indicates the severity level of Return results.
/// </summary>
public enum Severity
{
	/// <summary>
	/// [TR] İşlem başarılı, sorun yok.
	/// <para></para>
	/// [EN] Operation succeeded, no issues.
	/// </summary>
	Success,

	/// <summary>
	/// [TR] İşlem başarılı ancak uyarı var. Status = true.
	/// <para></para>
	/// [EN] Operation succeeded but with a warning. Status = true.
	/// </summary>
	Warning,

	/// <summary>
	/// [TR] İşlem başarısız. Status = false.
	/// <para></para>
	/// [EN] Operation failed. Status = false.
	/// </summary>
	Error,

	/// <summary>
	/// [TR] Kritik hata. Sistemsel düzeyde ciddi başarısızlık. Status = false.
	/// <para></para>
	/// [EN] Critical error. Severe system-level failure. Status = false.
	/// </summary>
	Critical
}
