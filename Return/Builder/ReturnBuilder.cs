#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Concrete;
using Return.Context;

namespace Return.Builder;

/// <summary>
/// [TR] IReturn fluent builder. Result.Create() ile başlanır.
/// <para></para>
/// [EN] Fluent builder for IReturn. Starts with Result.Create().
/// </summary>
public class ReturnBuilder
{
	internal bool _status = true;
	internal string? _message;
	internal Exception? _exception;
	internal int? _errorCode;
	internal Severity _severity = Severity.Success;
	internal ReturnContext? _context;

	public ReturnBuilder WithSuccess(string? message = null)
	{
		_status = true;
		_severity = Severity.Success;
		_message = message;
		return this;
	}

	public ReturnBuilder WithError(string? message = null)
	{
		_status = false;
		_severity = Severity.Error;
		_message = message;
		return this;
	}

	public ReturnBuilder WithWarning(string? message = null)
	{
		_status = true;
		_severity = Severity.Warning;
		_message = message;
		return this;
	}

	public ReturnBuilder WithCritical(string? message = null)
	{
		_status = false;
		_severity = Severity.Critical;
		_message = message;
		return this;
	}

	public ReturnBuilder WithStatus(bool status)
	{
		_status = status;
		return this;
	}

	public ReturnBuilder WithMessage(string message)
	{
		_message = message;
		return this;
	}

	public ReturnBuilder WithException(Exception exception)
	{
		_exception = exception;
		return this;
	}

	public ReturnBuilder WithErrorCode(int code)
	{
		_errorCode = code;
		return this;
	}

	public ReturnBuilder WithErrorCode(ReturnErrorCode code)
	{
		_errorCode = (int)code;
		return this;
	}

	public ReturnBuilder WithSeverity(Severity severity)
	{
		_severity = severity;
		_status = severity is Severity.Success or Severity.Warning;
		return this;
	}

	public ReturnBuilder WithTraceId(string? traceId = null)
	{
		_context ??= new ReturnContext();
		_context = _context.WithTraceId(traceId);
		return this;
	}

	public ReturnBuilder WithTimestamp(DateTime? timestamp = null)
	{
		_context ??= new ReturnContext();
		_context = _context.WithTimestamp(timestamp);
		return this;
	}

	public ReturnBuilder WithContext(string key, object value)
	{
		_context ??= new ReturnContext();
		_context = _context.WithMetadata(key, value);
		return this;
	}

	public ReturnBuilder<T> WithData<T>(T? data)
	{
		return new ReturnBuilder<T>(this, data);
	}

	public IReturn Build()
	{
		return _severity switch
		{
			Severity.Warning => new WarningReturn(_errorCode, _message, _exception) { Context = _context },
			Severity.Critical => new CriticalReturn(_errorCode, _message, _exception) { Context = _context },
			Severity.Error => new ErrorReturn(_errorCode, _message, _exception) { Context = _context },
			_ => new SuccessReturn(_errorCode, _message, _exception) { Context = _context }
		};
	}
}

/// <summary>
/// [TR] IReturn&lt;T&gt; fluent builder. WithData() ile geçiş yapılır.
/// <para></para>
/// [EN] Fluent builder for IReturn&lt;T&gt;. Transition via WithData().
/// </summary>
public class ReturnBuilder<T>
{
	private readonly ReturnBuilder _inner;
	private T? _data;

	internal ReturnBuilder(ReturnBuilder inner, T? data)
	{
		_inner = inner;
		_data = data;
	}

	public ReturnBuilder<T> WithSuccess(string? message = null)
	{
		_inner.WithSuccess(message);
		return this;
	}

	public ReturnBuilder<T> WithError(string? message = null)
	{
		_inner.WithError(message);
		return this;
	}

	public ReturnBuilder<T> WithWarning(string? message = null)
	{
		_inner.WithWarning(message);
		return this;
	}

	public ReturnBuilder<T> WithCritical(string? message = null)
	{
		_inner.WithCritical(message);
		return this;
	}

	public ReturnBuilder<T> WithStatus(bool status)
	{
		_inner.WithStatus(status);
		return this;
	}

	public ReturnBuilder<T> WithMessage(string message)
	{
		_inner.WithMessage(message);
		return this;
	}

	public ReturnBuilder<T> WithException(Exception exception)
	{
		_inner.WithException(exception);
		return this;
	}

	public ReturnBuilder<T> WithErrorCode(int code)
	{
		_inner.WithErrorCode(code);
		return this;
	}

	public ReturnBuilder<T> WithErrorCode(ReturnErrorCode code)
	{
		_inner.WithErrorCode(code);
		return this;
	}

	public ReturnBuilder<T> WithSeverity(Severity severity)
	{
		_inner.WithSeverity(severity);
		return this;
	}

	public ReturnBuilder<T> WithTraceId(string? traceId = null)
	{
		_inner.WithTraceId(traceId);
		return this;
	}

	public ReturnBuilder<T> WithTimestamp(DateTime? timestamp = null)
	{
		_inner.WithTimestamp(timestamp);
		return this;
	}

	public ReturnBuilder<T> WithContext(string key, object value)
	{
		_inner.WithContext(key, value);
		return this;
	}

	public ReturnBuilder<T> WithData(T? data)
	{
		_data = data;
		return this;
	}

	public IReturn<T> Build()
	{
		return _inner._severity switch
		{
			Severity.Warning => new WarningReturn<T>(_data, _inner._message, _inner._exception) { ErrorCode = _inner._errorCode, Context = _inner._context },
			Severity.Critical => new CriticalReturn<T>(_data, _inner._message, _inner._exception) { ErrorCode = _inner._errorCode, Context = _inner._context },
			Severity.Error => new ErrorReturn<T>(_data, _inner._message, _inner._exception) { ErrorCode = _inner._errorCode, Context = _inner._context },
			_ => new SuccessReturn<T>(_data, _inner._message) { ErrorCode = _inner._errorCode, Context = _inner._context }
		};
	}
}
