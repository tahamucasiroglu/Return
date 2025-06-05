using Return.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Return.Models
{
    /// <summary>
    /// [TR] Filtre sonucu “hata değil, fakat veri null” durumu.  
    /// Hata olarak değil, “Data boş ama hata değil” senaryosu.  
    /// <para></para>
    /// [EN] Scenario where the filter did not produce an error, but the data is null.  
    /// Not an error per se, but “Data is empty yet not an error” scenario.
    /// </summary>
    /// <typeparam name="T">
    /// [TR] İlgili Data tipi.  
    /// <para></para>
    /// [EN] The type of the data.
    /// </typeparam>
    public sealed record NullDataSuccess<T> : SuccessReturn<T>
    {
        /// <summary>
        /// [TR] Mesaj ve/veya exception bilgisi belirterek NullDataSuccess oluşturur.  
        /// Varsayılan olarak boş dize ve ArgumentNullException kullanılır.  
        /// <para></para>
        /// [EN] Constructs a NullDataSuccess with an optional message and/or exception.  
        /// Defaults to an empty string and ArgumentNullException if not provided.
        /// </summary>
        /// <param name="message">
        /// [TR] Bilgi mesajı. Varsayılan boş dizedir.  
        /// <para></para>
        /// [EN] Informational message. Defaults to an empty string.
        /// </param>
        /// <param name="exception">
        /// [TR] İlgili Exception örneği. Null geçirilebilir.  
        /// Varsayılan olarak ArgumentNullException oluşturulur.  
        /// <para></para>
        /// [EN] The related Exception instance. Can be null.  
        /// Defaults to an ArgumentNullException if not provided.
        /// </param>
        public NullDataSuccess(
            string message = "",
            Exception? exception = null)
            : base(default, message, exception ?? new ArgumentNullException(message))
        { }
    }
}
