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

namespace GoDaMobile.Droid.Controls
{
    //[Activity(Label = "GoDaMobile", MainLauncher = true, Icon = "@drawable/icon")]
    //[Activity]
    //[IntentFilter(new[] { Intent.ActionMain },
    //    Categories = new[] { Intent.CategoryHome, "android.intent.category.DEFAULT" })]
    class GodaMobileActivity : Activity
    {
        public bool startingActivity = false;

 
        override protected void OnUserLeaveHint()
        {
            if (startingActivity)
            {
                // Reset boolean for next time
                startingActivity = false;
            }
            else
            {
                // User is exiting to another application, do what you want here
                //Log.i(TAG, "Exiting");
            }
        }

        override public void StartActivity(Intent intent)
        {
            startingActivity = true;
            base.StartActivity(intent);
        }

        override public void StartActivityForResult(Intent intent, int requestCode)
        {
            startingActivity = true;
            base.StartActivityForResult(intent, requestCode);
        }
    }
}
