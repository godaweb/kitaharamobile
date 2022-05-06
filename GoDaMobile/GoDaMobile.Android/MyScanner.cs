using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

using Android.Device;
using Android.Device.Scanner.Configuration;

namespace GoDaMobile.Droid
{
    class MyScanner
    {
        ScanManager manager = null;

        int[] id_mode_buffer = new int[] { PropertyID.WedgeKeyboardEnable, PropertyID.SendGoodReadBeepEnable };
        int[] value_mode_buffer = new int[3];

        int[] id_qr_buffer = new int[] { PropertyID.QrcodeEnable };
        int[] value_qr_buffer = new int[1];

        int[] id_coding_buffer = new int[] { PropertyID.CodingFormat };
        int[] value_coding_buffer = new int[1];

        public MyScanner()
        {
            if(manager == null)
                manager = new ScanManager();
        }

        /// <summary>
        /// スキャナエンジンを初期化し、各パラメータをセットします。
        /// </summary>
        /// <param name="mode">Keyboard Output Mode: 0=Intent, 1=Keyboard(default)</param>
        /// <param name="beep">Sounds: 0=None(default), 1=Short, 2=Sharp</param>
        public void ScannerInitialize(int mode, int beep)
        {
            // スキャナ電源ON
            manager.OpenScanner();

            // スキャナの送信モードを設定
            value_mode_buffer[0] = mode;
            value_mode_buffer[1] = beep;
            manager.SetPropertyInts(id_mode_buffer, value_mode_buffer);

            // QRコード
            value_qr_buffer[0] = 0;
            manager.SetParameterInts(id_qr_buffer, value_qr_buffer);
            value_qr_buffer[0] = 1;
            manager.SetParameterInts(id_qr_buffer, value_qr_buffer);
        }

        /// <summary>
        /// デコード形式を指定します。
        /// 全角混じりのQRコードの文字化け対策。
        /// </summary>
        /// <param name="format">0=UTF-8(default), 3=SHIFT-JIS</param>
        public void SetCodingFormat(int format)
        {
            value_coding_buffer[0] = format;
            manager.SetParameterInts(id_coding_buffer, value_coding_buffer);
        }

        /// <summary>
        /// 現在のデコード形式を取得。
        /// </summary>
        /// <returns></returns>
        public int GetCodingFormat()
        {
            return manager.GetParameterInts(id_coding_buffer)[0];
        }

        public void Close()
        {
            manager.Dispose();
            manager = null;
        }
    }
}