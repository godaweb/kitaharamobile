using System;

using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using GoDaMobile.Droid.Services;
using Xamarin.Forms;
using Android.Content;
using Android.Util;
using GoDaMobile.Services;
using Microsoft.AppCenter.Distribute;
using Android.Device;

namespace GoDaMobile.Droid
{
    [Activity(
            Label = "GoDaMobile",
            Icon = "@mipmap/icon",
            Theme = "@style/MainTheme",
            ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation, ScreenOrientation = ScreenOrientation.Portrait,
            Name = "jp.censys.GoDaMobile.MainActivity",
            Exported = true
    )]
    [IntentFilter(new[] { Intent.ActionMain },
        Categories = new[] { Intent.CategoryHome, "android.intent.category.DEFAULT" })]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        MyReceiver receiver;
        MyScanner scanner;
        internal Page ContentPage
        {
            get;
            set;
        }


        protected override void OnCreate(Bundle savedInstanceState)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            base.OnCreate(savedInstanceState);

            //var toolbar = FindViewById<Android.Support.V4.Widget.Toolbar>(Resource.Id.toolbar);
            //SetSupportActionBar(toolbar);

            global::Rg.Plugins.Popup.Popup.Init(this, savedInstanceState);

            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);

            global::ZXing.Net.Mobile.Forms.Android.Platform.Init();

            Plugin.CurrentActivity.CrossCurrentActivity.Current.Init(this, savedInstanceState);

            Vapolia.Droid.Lib.Effects.PlatformGestureEffect.Init();

            // Xamarin Essentials
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);

            //Services.ApplicationService.DeleteShortcut(this);
            Services.ApplicationService.CreateShortcutOnHome(this);

            // アップデートのテスト
            //Distribute.SetEnabledForDebuggableBuild(true);

            LoadApplication(new App());
            /* バーコードリーダー */
            scanner = new MyScanner();
            scanner.ScannerInitialize(0, 1);

            /* ブロードキャストレシーバー */
            receiver = new MyReceiver();
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Permission[] grantResults)
        {
            global::ZXing.Net.Mobile.Android.PermissionsHandler.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            // Xamarin Essentials
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }

        protected override void OnResume()
        {
            base.OnResume();
            /* BroadcastReciver登録 */
            receiver.BarcodeReceived += new MyReceiver.BarcodeEventHandler(this.OnBarcodeReceived);
            RegisterReceiver(receiver, new IntentFilter(ScanManager.ActionDecode));
        }

        protected override void OnPause()
        {
            UnregisterReceiver(receiver);
            receiver.BarcodeReceived -= OnBarcodeReceived;
            base.OnPause();
        }

        protected override void OnDestroy()
        {
            scanner.Close();
            base.OnDestroy();
        }
        private void OnBarcodeReceived(object sender, BarcodeEventArgs e)
        {
            /* Viewにデータを渡す */
            MessagingCenter.Send<App, string>((App)Xamarin.Forms.Application.Current, "barcode", e.BarcodeString);



            //MessagingCenter.Send<App, sbyte>((App)Xamarin.Forms.Application.Current, "barcodeID", e.BarcodeTypeId);
           // MessagingCenter.Send<App, BarcodeEventArgs>((App)Xamarin.Forms.Application.Current, "barcodeData", e);
            //MessagingCenter.Send<App, string>((App)Xamarin.Forms.Application.Current, "barcodedc", e.BarcodeStringDC);
        }
        public override Android.Views.View OnCreateView(Android.Views.View parent, string name, Context context, IAttributeSet attrs)
        {
            
            return base.OnCreateView(parent, name, context, attrs);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId == 16908332)
            {
                var app = App.Current;
                var navPage = (app.MainPage.Navigation.ModalStack[0] as MasterDetailPage).Detail as NavigationPage;

                if (app != null && navPage.Navigation.NavigationStack.Count > 0)
                {
                    var index = navPage.Navigation.NavigationStack.Count - 1;
                    var currentPage = navPage.Navigation.NavigationStack[index];

                    if (currentPage is IPageConfirmGoBack page)
                    {
                        var result = page.CanGoBackAsync();
                        return result.Result;
                    }
                }
            }

            return base.OnOptionsItemSelected(item);
        }


        /// <summary>
        ///     戻るボタン
        /// </summary>
        public override void OnBackPressed()
        {
            if (Rg.Plugins.Popup.Popup.SendBackPressed(base.OnBackPressed))
            {
            }
            else
            {
            }
        }


        public override bool OnKeyDown([GeneratedEnum] Keycode keyCode, KeyEvent e)
        {
            switch (keyCode)
            {
                case (Keycode)0x202: // 514:
                    MessagingCenter.Send(Xamarin.Forms.Application.Current.MainPage, "KeyDown");
                    return true;
            }

            return base.OnKeyDown(keyCode, e);
        }


        /// <summary>
        ///     全画面でキーイベントが発生したときに呼び出されます。
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool DispatchKeyEvent(KeyEvent e)
        {
            // 最終操作日時を更新する
            Services.ApplicationService.SetLastestOperationTime();

            return base.DispatchKeyEvent(e);
        }

        /// <summary>
        ///     全画面でタッチイベントが発生したときに呼び出されます。
        /// </summary>
        /// <param name="ev"></param>
        /// <returns></returns>
        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            // 最終操作日時を更新する
            Services.ApplicationService.SetLastestOperationTime();

            return base.DispatchTouchEvent(ev);
        }
    }
}