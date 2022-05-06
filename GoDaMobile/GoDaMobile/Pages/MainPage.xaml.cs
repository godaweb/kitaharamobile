using GoDaMobile.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
//using ZXing.Mobile;

namespace GoDaMobile.Pages
{
    /// <summary>
    ///     メインメニュー画面
    /// </summary>
    public partial class MainPage : ContentPage
    {
        public static bool DataInspection = false;

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public MainPage()
        {
            InitializeComponent();

            SqlServer.Connected += (s, e) =>
            {
                // オペレーターポップアップ
                if (GlobalSettings.Instance.Operator == null)
                {
                    SelectOperator();
                }
            };
            SqlServer.Disconnected += (s, e) =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    Navigation.PushAsync(new SettingPage(), false);
                });
            };
        }


        private async void SelectOperator()
        {
            await OperatorPopupPage.PushPopupAsync(Navigation);
        }

        // メイン画面でのリターン処理回避
        protected override bool OnBackButtonPressed()
        {
            //return base.OnBackButtonPressed();
            return true;
        }
    }
}
