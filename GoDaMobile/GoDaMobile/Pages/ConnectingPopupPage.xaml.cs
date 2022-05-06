using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Rg.Plugins.Popup.Extensions;

using GoDaMobile.Data;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Essentials;

namespace GoDaMobile.Pages
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public sealed partial class ConnectingPopupPage : Rg.Plugins.Popup.Pages.PopupPage
	{
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
		private ConnectingPopupPage()
		{
			InitializeComponent();

            // タイマーイベント
            Device.StartTimer(TimeSpan.FromSeconds(10), () =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    Navigation.RemovePopupPageAsync(this);
                });
                return false;
            });
		}


        public bool NetworkAccess
        {
            get
            {
                return Connectivity.NetworkAccess != Xamarin.Essentials.NetworkAccess.None;
            }
        }


        public static ConnectingPopupPage Instance
        {
            get;
            private set;
        }


        public static void PushPopupAsync(INavigation navigation, Func<bool> func)
        {
            if (Instance == null)
            {
                Instance = new ConnectingPopupPage();
                Device.BeginInvokeOnMainThread(() =>
                {
                    navigation.PushPopupAsync(Instance);
                });

                Task.Run(func);
            }
        }


        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            Instance = null;
        }


        /// <summary>
        ///     背景がタップされたとき。
        /// </summary>
        /// <returns></returns>
        protected override bool OnBackgroundClicked()
        {
            // 拒否
            return false;
        }

        /// <summary>
        ///     AndroidのBackキーがタップされたとき。
        /// </summary>
        /// <returns></returns>
        protected override bool OnBackButtonPressed()
        {
            // 拒否
            return true;
        }
    }
}