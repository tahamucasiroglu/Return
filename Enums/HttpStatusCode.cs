namespace Return.Enums;

/// <summary>
/// HTTP durum kodları / HTTP status codes
/// </summary>
public enum HttpStatusCode
{
    /// <summary>
    /// İstek başarılı / The request has succeeded
    /// </summary>
    OK = 200,
    
    /// <summary>
    /// Yeni kaynak oluşturuldu / A new resource has been created
    /// </summary>
    Created = 201,
    
    /// <summary>
    /// İstek kabul edildi ancak işlem devam ediyor / The request has been accepted for processing
    /// </summary>
    Accepted = 202,
    
    /// <summary>
    /// İçerik yok / No content to return
    /// </summary>
    NoContent = 204,
    
    /// <summary>
    /// Hatalı istek / The request is invalid
    /// </summary>
    BadRequest = 400,
    
    /// <summary>
    /// Yetkilendirme gerekli / Authentication is required
    /// </summary>
    Unauthorized = 401,
    
    /// <summary>
    /// Erişim reddedildi / Access is forbidden
    /// </summary>
    Forbidden = 403,
    
    /// <summary>
    /// Kaynak bulunamadı / The requested resource was not found
    /// </summary>
    NotFound = 404,
    
    /// <summary>
    /// İzin verilmeyen metod / The method is not allowed
    /// </summary>
    MethodNotAllowed = 405,
    
    /// <summary>
    /// Çakışma / The request conflicts with the current state
    /// </summary>
    Conflict = 409,
    
    /// <summary>
    /// Doğrulama hatası / Validation error
    /// </summary>
    UnprocessableEntity = 422,
    
    /// <summary>
    /// Çok fazla istek / Too many requests
    /// </summary>
    TooManyRequests = 429,
    
    /// <summary>
    /// Sunucu hatası / Internal server error
    /// </summary>
    InternalServerError = 500,
    
    /// <summary>
    /// Uygulanmadı / Not implemented
    /// </summary>
    NotImplemented = 501,
    
    /// <summary>
    /// Hatalı ağ geçidi / Bad gateway
    /// </summary>
    BadGateway = 502,
    
    /// <summary>
    /// Servis kullanılamıyor / Service unavailable
    /// </summary>
    ServiceUnavailable = 503,
    
    /// <summary>
    /// Ağ geçidi zaman aşımı / Gateway timeout
    /// </summary>
    GatewayTimeout = 504
}