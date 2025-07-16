namespace Return.Enums;

/// <summary>
/// Log seviyeleri / Log levels
/// </summary>
public enum LogLevel
{
    /// <summary>
    /// Loglama kapalı / Logging disabled
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Hata ayıklama / Debug information
    /// </summary>
    Debug = 1,
    
    /// <summary>
    /// Bilgi / Information
    /// </summary>
    Information = 2,
    
    /// <summary>
    /// Uyarı / Warning
    /// </summary>
    Warning = 3,
    
    /// <summary>
    /// Hata / Error
    /// </summary>
    Error = 4,
    
    /// <summary>
    /// Kritik hata / Critical error
    /// </summary>
    Critical = 5
}