using Return.Abstract;
using Return.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Return.Concrete
{
    /// <summary>
    /// [TR] Başarılı durumları taşıyan, Data içeren IReturn&lt;T&gt; uygulaması. Status her zaman true.
    /// <para></para>
    /// [EN] IReturn&lt;T&gt; implementation that carries data for success states. Status is always true.
    /// </summary>
    /// <typeparam name="T">
    /// [TR] Data tipi.
    /// <para></para>
    /// [EN] The type of the data.
    /// </typeparam>
    public record SuccessReturn<T> : Return<T>
    {
        /// <summary>
        /// [TR] Hem data hem mesaj hem de exception içeren bir SuccessReturn oluşturur.
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing data, message, and exception.
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        /// <param name="message">
        /// [TR] Bilgi veya başarı mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Informational or success message. Can be null.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public SuccessReturn(T? data, string? message, Exception? exception)
            : base(true, data, message, exception)
        { }

        /// <summary>
        /// [TR] Sadece mesaj ve exception içeren bir SuccessReturn oluşturur (data varsayılan değerde).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing only message and exception (data is default).
        /// </summary>
        /// <param name="message">
        /// [TR] Bilgi veya başarı mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Informational or success message. Can be null.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public SuccessReturn(string? message, Exception? exception)
            : base(true, default, message, exception)
        { }

        /// <summary>
        /// [TR] Hem data hem exception içeren bir SuccessReturn oluşturur (mesaj null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing data and exception (message is null).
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
        public SuccessReturn(T? data, Exception? exception)
            : base(true, data, null, exception)
        { }

        /// <summary>
        /// [TR] Hem data hem mesaj içeren bir SuccessReturn oluşturur (exception null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing data and message (exception is null).
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        /// <param name="message">
        /// [TR] Bilgi veya başarı mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Informational or success message. Can be null.
        /// </param>
        public SuccessReturn(T? data, string? message)
            : base(true, data, message, null)
        { }

        /// <summary>
        /// [TR] Sadece data içeren bir SuccessReturn oluşturur (mesaj ve exception null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing only data (message and exception are null).
        /// </summary>
        /// <param name="data">
        /// [TR] Dönülen data. Null geçirilebilir.
        /// <para></para>
        /// [EN] The returned data. Can be null.
        /// </param>
        public SuccessReturn(T? data)
            : base(true, data, null, null)
        { }

        /// <summary>
        /// [TR] Sadece exception içeren bir SuccessReturn oluşturur (data ve mesaj null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing only an exception (data and message are null).
        /// </summary>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public SuccessReturn(Exception? exception)
            : base(true, default, null, exception)
        { }

        /// <summary>
        /// [TR] Sadece mesaj içeren bir SuccessReturn oluşturur (data ve exception default/null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing only a message (data and exception are default/null).
        /// </summary>
        /// <param name="message">
        /// [TR] Bilgi veya başarı mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Informational or success message. Can be null.
        /// </param>
        public SuccessReturn(string? message)
            : base(true, default, message, null)
        { }

        /// <summary>
        /// [TR] Mesaj ve exception bilgisi olmadan, yalnızca status = true olarak bir SuccessReturn oluşturur.
        /// <para></para>
        /// [EN] Creates a SuccessReturn with status = true, without message or exception details.
        /// </summary>
        public SuccessReturn()
            : base(true, default, null, null)
        { }
    }
}
