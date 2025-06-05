using Return.Base;
using System;

namespace Return.Concrete
{
    /// <summary>
    /// [TR] Hata içeren, Data taşıyan IReturn&lt;T&gt; uygulaması. Status her zaman false.
    /// <para></para>
    /// [EN] IReturn&lt;T&gt; implementation that carries data with an error. Status is always false.
    /// </summary>
    /// <typeparam name="T">
    /// [TR] Data tipi.
    /// <para></para>
    /// [EN] The type of the data.
    /// </typeparam>
    public record ErrorReturn<T> : Return<T>
    {
        /// <summary>
        /// [TR] Hem data hem mesaj hem de exception içeren bir ErrorReturn oluşturur.
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing data, message, and exception.
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        /// <param name="message">
        /// [TR] Hata mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Error message. Can be null.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public ErrorReturn(T? data, string? message, Exception? exception)
            : base(false, data, message, exception)
        { }

        /// <summary>
        /// [TR] Sadece mesaj ve exception içeren bir ErrorReturn oluşturur (data varsayılan değerde).
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing only message and exception (data is default).
        /// </summary>
        /// <param name="message">
        /// [TR] Hata mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Error message. Can be null.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public ErrorReturn(string? message, Exception? exception)
            : base(false, default, message, exception)
        { }

        /// <summary>
        /// [TR] Hem data hem exception içeren bir ErrorReturn oluşturur (mesaj null).
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing data and exception (message is null).
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public ErrorReturn(T? data, Exception? exception)
            : base(false, data, null, exception)
        { }

        /// <summary>
        /// [TR] Hem data hem mesaj içeren bir ErrorReturn oluşturur (exception null).
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing data and message (exception is null).
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        /// <param name="message">
        /// [TR] Hata mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Error message. Can be null.
        /// </param>
        public ErrorReturn(T? data, string? message)
            : base(false, data, message, null)
        { }

        /// <summary>
        /// [TR] Sadece data içeren bir ErrorReturn oluşturur (mesaj ve exception null).
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing only data (message and exception are null).
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        public ErrorReturn(T? data)
            : base(false, data, null, null)
        { }

        /// <summary>
        /// [TR] Sadece exception içeren bir ErrorReturn oluşturur (data ve mesaj null).
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing only an exception (data and message are null).
        /// </summary>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public ErrorReturn(Exception? exception)
            : base(false, default, null, exception)
        { }

        /// <summary>
        /// [TR] Sadece mesaj içeren bir ErrorReturn oluşturur (data ve exception default/null).
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing only a message (data and exception are default/null).
        /// </summary>
        /// <param name="message">
        /// [TR] Hata mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Error message. Can be null.
        /// </param>
        public ErrorReturn(string? message)
            : base(false, default, message, null)
        { }

        /// <summary>
        /// [TR] Mesaj ve exception bilgisi olmadan, yalnızca status = false olarak bir ErrorReturn oluşturur.
        /// <para></para>
        /// [EN] Creates an ErrorReturn with status = false, without message or exception details.
        /// </summary>
        public ErrorReturn()
            : base(false, default, null, null)
        { }
    }
}
