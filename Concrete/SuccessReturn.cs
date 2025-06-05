using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Return.Concrete
{
    /// <summary>
    /// [TR] Başarılı durumları temsil eden temel record. Status her zaman true.
    /// <para></para>
    /// [EN] Base record representing success states. Status is always true.
    /// </summary>
    public record SuccessReturn : Return.Base.Return
    {
        /// <summary>
        /// [TR] Hem mesaj hem de exception içeren bir SuccessReturn oluşturur.
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing both a message and an exception.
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
            : base(true, message, exception)
        { }

        /// <summary>
        /// [TR] Sadece exception içeren bir SuccessReturn oluşturur (mesaj null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing only an exception (message is null).
        /// </summary>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public SuccessReturn(Exception? exception)
            : base(true, null, exception)
        { }

        /// <summary>
        /// [TR] Sadece mesaj içeren bir SuccessReturn oluşturur (exception null).
        /// <para></para>
        /// [EN] Creates a SuccessReturn containing only a message (exception is null).
        /// </summary>
        /// <param name="message">
        /// [TR] Bilgi veya başarı mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Informational or success message. Can be null.
        /// </param>
        public SuccessReturn(string? message)
            : base(true, message, null)
        { }

        /// <summary>
        /// [TR] Mesaj veya exception bilgisi olmadan, yalnızca status = true olarak bir SuccessReturn oluşturur.
        /// <para></para>
        /// [EN] Creates a SuccessReturn with status = true, without message or exception details.
        /// </summary>
        public SuccessReturn()
            : base(true, null, null)
        { }
    }
}
