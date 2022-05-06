using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Barcode
{
    /// <summary>
    ///     バーコードの入力種別を表します。
    /// </summary>
    public enum BarcodeInputType
    {
        /// <summary>
        ///     不明
        /// </summary>
        Unknown = 0,

        /// <summary>
        ///     プログラムからの入力
        /// </summary>
        Programatically = 1,

        /// <summary>
        ///     キーボード入力
        /// </summary>
        Keyboard = 2,

        /// <summary>
        ///     カメラからの入力
        /// </summary>
        Camera = 3,

        /// <summary>
        ///     ハードウェア入力(レーザーなど)
        /// </summary>
        Hardware = 4,
    }
}
