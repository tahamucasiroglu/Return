using Return.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Return.Base
{
    /// <summary>
    /// [TR] IReturn temel uygulaması. Status/Message/Exception içerir.
    /// <para></para>
    /// [EN] Base implementation of IReturn. Contains Status, Message, and Exception.
    /// </summary>
    public record Return : IReturn
    {
        /// <summary>
        /// [TR] Yeni bir Return nesnesi oluşturur.
        /// <para></para>
        /// [EN] Creates a new Return instance.
        /// </summary>
        /// <param name="status">
        /// [TR] İşlemin başarılı olup olmadığını belirtir.
        /// <para></para>
        /// [EN] Indicates whether the operation was successful.
        /// </param>
        /// <param name="message">
        /// [TR] Hata mesajı. İşlem başarılıysa null olabilir.
        /// <para></para>
        /// [EN] Error message. Can be null if the operation succeeded.
        /// </param>
        /// <param name="exception">
        /// [TR] Hata oluştuysa ilgili Exception; aksi halde null olabilir.
        /// <para></para>
        /// [EN] Exception instance if an error occurred; otherwise null.
        /// </param>
        public Return(bool status, string? message, Exception? exception)
        {
            Status = status;
            Message = message;
            Exception = exception;
        }

        /// <summary>
        /// [TR] İşlemin başarılı olup olmadığını belirtir.
        /// <para></para>
        /// [EN] Indicates whether the operation was successful.
        /// </summary>
        public bool Status { get; init; }

        /// <summary>
        /// [TR] Başarısızsa hata mesajı; başarılıysa null olabilir.
        /// <para></para>
        /// [EN] Error message when the operation fails; can be null when successful.
        /// </summary>
        public string? Message { get; init; }

        /// <summary>
        /// [TR] Hata oluştuysa ilgili Exception; aksi halde null olabilir.
        /// <para></para>
        /// [EN] Exception instance if an error occurred; otherwise null.
        /// </summary>
        public Exception? Exception { get; init; }
    }
}
