using System;

namespace Return.Concrete
{
    /// <summary>
    /// [TR] Hatalı durumları temsil eden temel record. Status her zaman false.
    /// <para></para>
    /// [EN] Base record representing error states. Status is always false.
    /// </summary>
    public record ErrorReturn : Return.Base.Return
    {
        /// <summary>
        /// [TR] Hata mesajı ve/veya Exception içeren bir ErrorReturn oluşturur.
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing a message and/or an exception.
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
            : base(false, message, exception)
        { }

        /// <summary>
        /// [TR] Sadece Exception içeren bir ErrorReturn oluşturur.
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing only an exception.
        /// </summary>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.
        /// </param>
        public ErrorReturn(Exception? exception)
            : base(false, null, exception)
        { }

        /// <summary>
        /// [TR] Sadece mesaj içeren bir ErrorReturn oluşturur.
        /// <para></para>
        /// [EN] Creates an ErrorReturn containing only a message.
        /// </summary>
        /// <param name="message">
        /// [TR] Hata mesajı. Null geçirilebilir.
        /// <para></para>
        /// [EN] Error message. Can be null.
        /// </param>
        public ErrorReturn(string? message)
            : base(false, message, null)
        { }

        /// <summary>
        /// [TR] Mesaj veya Exception bilgisi olmadan, yalnızca status = false olarak bir ErrorReturn oluşturur.
        /// <para></para>
        /// [EN] Creates an ErrorReturn with status = false, without message or exception details.
        /// </summary>
        public ErrorReturn()
            : base(false, null, null)
        { }
    }
}
