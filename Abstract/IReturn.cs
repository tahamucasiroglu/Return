using System;

namespace Return.Abstract
{
    /// <summary>
    /// [TR] Temel status/message/exception bilgisini tutan interface.
    /// <para></para>
    /// [EN] Interface that holds basic status, message, and exception information.
    /// </summary>
    public interface IReturn
    {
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
