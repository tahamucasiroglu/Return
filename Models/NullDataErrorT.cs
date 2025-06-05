using Return.Abstract;
using Return.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Return.Models
{
    /// <summary>
    /// [TR] Veri dönmesi gerekirken veri gelmedi. Hata statüsünde NullData senaryosu.
    /// <para></para>
    /// [EN] Scenario where data was expected but none was returned. Represents a null-data error state.
    /// </summary>
    /// <typeparam name="T">
    /// [TR] İlgili Data tipi.
    /// <para></para>
    /// [EN] The type of the data.
    /// </typeparam>
    public sealed record NullDataError<T> : ErrorReturn<T>
    {
        /// <summary>
        /// [TR] Mesaj ve/veya exception bilgisi belirterek NullDataError oluşturur.
        /// <para></para>
        /// [EN] Constructs a NullDataError with an optional message and/or exception.
        /// </summary>
        /// <param name="message">
        /// [TR] Hata mesajı. Varsayılan boş dizedir.
        /// <para></para>
        /// [EN] Error message. Defaults to an empty string.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir. Varsayılan olarak ArgumentNullException oluşturulur.
        /// <para></para>
        /// [EN] The related Exception instance. Can be null. Defaults to an ArgumentNullException if not provided.
        /// </param>
        public NullDataError(
            string message = "",
            Exception? exception = null)
            : base(default, message, exception ?? new ArgumentNullException(message))
        { }

        /// <summary>
        /// [TR] Mevcut bir IReturn nesnesinden mesaj ve exception bilgisi alarak NullDataError oluşturur.
        /// <para></para>
        /// [EN] Constructs a NullDataError using message and exception information from an existing IReturn instance.
        /// </summary>
        /// <param name="ret">
        /// [TR] Hata bilgilerini içeren IReturn nesnesi.
        /// <para></para>
        /// [EN] The IReturn instance containing error information.
        /// </param>
        public NullDataError(IReturn ret)
            : base(ret.Message, ret.Exception ?? new ArgumentNullException(ret.Message ?? "NullDataError"))
        { }
    }
}
