using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Support.V7.App;
using Android.Views;
using Android.Widget;

namespace GoDaMobile.Droid
{
    /// <summary>
    ///     スプラッシュ画面アクティビティ
    /// </summary>
    [Activity(Theme = "@style/Theme.Splash",
        MainLauncher = true,
        NoHistory = true,
        Icon = "@mipmap/icon",
        LaunchMode = LaunchMode.SingleInstance,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation, ScreenOrientation = ScreenOrientation.Portrait,
        Name = "jp.censys.GoDaMobile.Receiver"
    )]
    [MetaData("android.app.shortcuts", Resource = "@xml/shortcuts")]
    public class SplashActivity : AppCompatActivity
    {
        static readonly string TAG = "X:" + typeof(SplashActivity).Name;


        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // ショートカットキーを取得
            if (Intent?.Extras?.ContainsKey("shortcut") == true)
            {
                // ショートカットキーを保存する
                Services.ApplicationService.SetShortcutKey(Intent.Extras.GetString("shortcut"));
                //Toast.MakeText(this, Intent.Extras.GetString("shortcut"), ToastLength.Long).Show();
            }
        }

        protected override void OnResume()
        {
            base.OnResume();

            var startupWork = new Task(() => { SimulateStartup(); });
            startupWork.Start();
        }

        private void SimulateStartup()
        {
            var intent = new Intent(this, typeof(MainActivity));
            if (Intent.Extras != null)
            {
                intent.PutExtras(Intent.Extras);
            }

            // アニメーションをしない
            intent.AddFlags(ActivityFlags.NoAnimation);
            //Window.TransitionBackgroundFadeDuration = 0;

            // MainActivityを起動
            StartActivity(intent);
        }
    }
}