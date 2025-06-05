using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Return.Abstract
{
    /// <summary>
    /// [TR] Veri taşıyan IReturn yapısı. T tipi Data içerir.
    /// <para></para>
    /// [EN] IReturn structure that carries data. Contains Data of type T.
    /// </summary>
    public interface IReturn<T> : IReturn
    {
        /// <summary>
        /// [TR] Dönülen veri. Eğer null ise IsDataNull/IsDataNotNull kullanarak kontrol edin.
        /// <para></para>
        /// [EN] The returned data. If null, use IsDataNull/IsDataNotNull to check.
        /// </summary>
        public T? Data { get; init; }

        /// <summary>
        /// [TR] Data null ise true döner.
        /// <para></para>
        /// [EN] Returns true if Data is null.
        /// </summary>
        bool IsDataNull();

        /// <summary>
        /// [TR] Data null değilse true döner.
        /// <para></para>
        /// [EN] Returns true if Data is not null.
        /// </summary>
        bool IsDataNotNull();

        /// <summary>
        /// [TR] Hem Status true hem de Data null değilse true döner.
        /// <para></para>
        /// [EN] Returns true if both Status is true and Data is not null.
        /// </summary>
        bool CheckStatusAndData();
    }
}
