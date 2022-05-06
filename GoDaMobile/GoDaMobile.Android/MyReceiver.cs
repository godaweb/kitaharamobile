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

namespace GoDaMobile.Droid
{
    [BroadcastReceiver(Enabled = true)]
    [IntentFilter(new[] { ScanManager.ActionDecode })]
    public class MyReceiver : BroadcastReceiver
    {
        public delegate void BarcodeEventHandler(object sender, BarcodeEventArgs e);
        public event BarcodeEventHandler BarcodeReceived;

        protected virtual void OnBarcode(BarcodeEventArgs e)
        {
            BarcodeReceived?.Invoke(this, e);
        }

        public override void OnReceive(Context context, Intent intent)
        {
            BarcodeEventArgs args = new BarcodeEventArgs();
            args.BarcodeByteArray = intent.GetByteArrayExtra(ScanManager.DecodeDataTag);
            args.BarcodeLength = intent.GetIntExtra(ScanManager.BarcodeLengthTag, 0);
            args.BarcodeTypeId = intent.GetByteExtra(ScanManager.BarcodeTypeTag, 0x00);
            //if (args.BarcodeLength == 13)
            //    args.BarcodeStringJAN = intent.GetStringExtra(ScanManager.BarcodeStringTag);
            //else if (args.BarcodeLength == 6 || args.BarcodeLength == 7)
            //    args.BarcodeStringCD = intent.GetStringExtra(ScanManager.BarcodeStringTag);
            //else
            args.BarcodeString = intent.GetStringExtra(ScanManager.BarcodeStringTag);
            OnBarcode(args);
        }
    }

    public class BarcodeEventArgs : EventArgs
    {
        public byte[] BarcodeByteArray;
        public int BarcodeLength;
        public sbyte BarcodeTypeId;
        public string BarcodeString;
        //public string BarcodeStringCD;
        //public string BarcodeStringJAN;
        //public string BarcodeStringDC;
    }
}