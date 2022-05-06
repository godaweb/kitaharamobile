using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using GoDaMobile.Droid.Services;
using GoDaMobile.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(ScannerIntentReceiver))]

namespace GoDaMobile.Droid.Services
{
    [BroadcastReceiver(Enabled = true)]
    [IntentFilter(new[] {
        "android.intent.ACTION_DECODE_DATA"
    })]
    public class ScannerIntentReceiver : BroadcastReceiver, IScannerService
    {
        public event EventHandler<ScannerEventArgs> Scanned;


        static ScannerIntentReceiver() { }


        public override void OnReceive(Context context, Intent intent)
        {
            if(intent.Extras != null)
            {
                var barcode = intent.GetStringExtra("barcode_string");

                var arg = new ScannerEventArgs(barcode);
                OnScanned(arg);

                //Toast.MakeText(context, "Received! " + barcode, ToastLength.Short).Show();
                try
                {
                    MessagingCenter.Send<IScannerService, ScannerEventArgs>(this, "Scanned", arg);
                }
                catch (Exception)
                {
                }
            }
        }

        public void OnScanned(ScannerEventArgs e)
        {
            Scanned?.Invoke(this, e);
        }
    }
}