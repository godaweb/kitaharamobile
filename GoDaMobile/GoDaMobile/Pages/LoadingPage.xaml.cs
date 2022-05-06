using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Settings;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Pages
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class LoadingPage : AwaitableContentPage<bool>, INavigatable
	{
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
		public LoadingPage()
		{
			InitializeComponent();
        }


        /// <summary>
        ///     データベースへの接続を試行します。
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public static Task ConnectAsync(Page page)
        {
            return Task.Run(() =>
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    var self = new LoadingPage();
                    await page.Navigation.PushModalAsync(self, false);
                });
            });
        }

        /// <summary>
        ///     バックボタンで閉じないようにする。
        /// </summary>
        /// <returns></returns>
        protected override bool OnBackButtonPressed()
        {
            return true; // 拒否
//            return base.OnBackButtonPressed();
        }

        public void OnDestroy()
        {
        }

        public void OnEntry()
        {
        }

        public void OnExit()
        {
        }

        public void OnNavigatedFrom(NavigatableEventArgs e)
        {
        }

        public void OnNavigatedTo(NavigatableEventArgs e)
        {
        }
    }
}