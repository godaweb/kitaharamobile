using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

using GoDaMobile.Droid.Services;
using GoDaMobile.Services;

using Xamarin.Forms;

[assembly: Dependency(typeof(GoDaMobile.Droid.Services.ApplicationService))]

namespace GoDaMobile.Droid.Services
{
    public class ApplicationService : IApplicationService
    {
        /// <summary>
        ///     最後にユーザーが操作した日時
        /// </summary>
        private static DateTime lastestOperationTime = DateTime.Now;

        /// <summary>
        ///     ショートカット起動時のキー文字列
        /// </summary>
        private static string shortcutKey;

        /// <summary>
        ///     既定のアイドル時間が過ぎたときに発生します。
        /// </summary>
        public event EventHandler<EventArgs> IdleTimeout;


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public ApplicationService()
        {
            IdleTimer();
        }


        /// <summary>
        ///     アプリケーションを終了する。
        /// </summary>
        public void Exit()
        {
            System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
        }


        /// <summary>
        ///     アイドル時間を検出するタイマーを実行します。
        /// </summary>
        private void IdleTimer()
        {
            Device.StartTimer(TimeSpan.FromSeconds(1d), () =>
            {
                if ((DateTime.Now - lastestOperationTime) > TimeSpan.FromMinutes(15d))
                {
                    IdleTimeout?.Invoke(this, EventArgs.Empty);
                }
                return true;
            });
        }

        /// <summary>
        ///     ショートカット起動時のキー文字列を取得します。
        /// </summary>
        public string ShortcutKey
        {
            get => shortcutKey;
        }

        /// <summary>
        ///     ユーザーが操作したことを記録します。
        /// </summary>
        public static void SetLastestOperationTime()
        {
            lastestOperationTime = DateTime.Now;
        }


        /// <summary>
        ///     ショートカット起動文字列を設定します。
        /// </summary>
        /// <param name="shortcut"></param>
        public static void SetShortcutKey(string shortcut)
        {
            shortcutKey = shortcut;
        }


        public static void CreateShortcutOnHome(Activity activity)
        {
            CreateDynamicShortcut(activity);
        }

        public static void CreateShortcut(Activity activity)
        {
            var shortcut = new Intent(activity, typeof(SplashActivity));
            shortcut.SetAction(Intent.ActionView);

            var icon = Intent.ShortcutIconResource.FromContext(activity, Resource.Drawable.icon);

            var intent = new Intent();
            intent.PutExtra("android.intent.extra.shortcut.INTENT", shortcut);
            intent.PutExtra("android.intent.extra.shortcut.NAME", "検品");
            intent.PutExtra("android.intent.extra.shortcut.ICON_RESOURCE", icon);

            intent.PutExtra("duplicate", false);
            intent.SetAction("com.android.launcher.action.INSTALL_SHORTCUT");

            activity.SendBroadcast(intent);
        }

        public static void CreateDynamicShortcut(Activity activity)
        {
            if (Build.VERSION.SdkInt < BuildVersionCodes.O)
            {
                CreateShortcut(activity);
                return;
            }

            var context = Android.App.Application.Context;

            var shortcutManager = Android.App.Application.Context.GetSystemService(Context.ShortcutService) as ShortcutManager;
            if (shortcutManager.IsRequestPinShortcutSupported)
            {
                var icon = Icon.CreateWithResource(context, Resource.Drawable.icon);

                var intent = new Intent(activity, typeof(SplashActivity));
                intent.SetAction(Intent.ActionMain);

                var shortcut = new ShortcutInfo.Builder(context, "table-1")
                    .SetShortLabel("検品")
                    .SetLongLabel("検品作業")
                    .SetIcon(icon)
                    .SetIntent(intent)
                    .Build();

                shortcutManager.RequestPinShortcut(shortcut, null);
                //shortcutManager.SetDynamicShortcuts(new List<ShortcutInfo> { shortcut });
            }
        }

        public static void DeleteShortcut(Activity activity)
        {
            var shortcut = new Intent(activity, typeof(SplashActivity));
            shortcut.SetAction(Intent.ActionMain);

            var icon = Intent.ShortcutIconResource.FromContext(activity, Resource.Drawable.icon);

            var intent = new Intent();
            intent.PutExtra("android.intent.extra.shortcut.INTENT", shortcut);
            intent.PutExtra("android.intent.extra.shortcut.NAME", "検品");
            intent.PutExtra("android.intent.extra.shortcut.ICON_RESOURCE", icon);
            intent.SetAction("com.android.launcher.action.UNINSTALL_SHORTCUT");

            activity.SendBroadcast(intent);
        }
    }
}