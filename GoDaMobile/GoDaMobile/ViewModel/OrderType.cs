using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.ViewModel
{
    public enum OrderType
    {
        Invalid,

        /// <summary>
        ///     受注
        /// </summary>
        Received,

        /// <summary>
        ///     発注
        /// </summary>
        Purchase,

        /// <summary>
        ///     受注＆発注
        /// </summary>
        ReceivedAndPurchase,
    }
}
