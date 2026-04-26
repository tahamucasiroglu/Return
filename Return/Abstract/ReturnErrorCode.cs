#pragma warning disable CS1591
namespace Return.Abstract;

/// <summary>
/// [TR] Standart hata kodları. Kullanıcı kendi int kodunu da geçebilir.
/// <para></para>
/// [EN] Standard error codes. Users can also pass their own int codes.
/// </summary>
public enum ReturnErrorCode
{
	None = 0,

	// 1xxx — Not Found
	NotFound = 1001,
	AlreadyExists = 1002,
	DataIsNull = 1003,

	// 2xxx — Validation
	ValidationError = 2001,
	InvalidFormat = 2002,
	InvalidRange = 2003,
	RequiredFieldMissing = 2004,

	// 3xxx — Auth
	Unauthorized = 3001,
	Forbidden = 3002,
	TokenExpired = 3003,

	// 4xxx — System
	DatabaseError = 4001,
	ConnectionFailed = 4002,
	Timeout = 4003,
	ServiceUnavailable = 4004,

	// 5xxx — Business
	BusinessRuleViolation = 5001,
	OperationCancelled = 5002,
	Conflict = 5003,

	// 9xxx — General
	Unknown = 9001
}
