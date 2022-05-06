using GoDaMobile.Pages;
using GoDaMobile.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using GoDaMobile.Settings;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     データベースへの接続中を表示するページのビューモデルクラス。
    /// </summary>
    public class LoadingPageViewModel : PageViewModel<LoadingPage>
    {
        /// <summary>
        ///     アラート抑制スイッチ
        /// </summary>
        private List<bool> alarts = new List<bool>();

        /// <summary>
        ///     現在の状況を表す文字列
        /// </summary>
        private string message = "初期化しています...";


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public LoadingPageViewModel()
        {
        }


        /// <summary>
        ///     現在の状況を表す文字列を取得または設定します。
        /// </summary>
        public string Message
        {
            get => message;
            set
            {
                message = value;
                OnPropertyChanged();
            }
        }


        /// <summary>
        ///     データベースへの接続を試行します。
        /// </summary>
        /// <returns></returns>
        protected virtual Task TryConnectAsync()
        {
            if (alarts.Count != 0)
                return null;

            return Task.Run(() =>
            {
                try
                {
                    using (var connection = SqlServer.Connect(ApplicationSettings.Instance.GetValue<SqlServerSetting>(), Page.Navigation))
                    {
                    }
                }
                catch (Exception)
                {
                }
            });
        }


        /// <summary>
        ///     ページが初期化されたとき呼び出されます。
        /// </summary>
        protected override void OnBindPage()
        {
            Page.Appearing += OnAppearing;
            Page.Disappearing += OnDisappearing;

            SqlServer.Connected += OnConnected;
            SqlServer.Disconnected += OnDisconnected;
        }

        /// <summary>
        ///     ページが表示されようとしているとき。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnAppearing(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                Message = "データベースに接続しています...";
            });

            // 接続を試行
            TryConnectAsync();
        }

        /// <summary>
        ///     ページが非表示化されようとしているとき。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDisappearing(object sender, EventArgs e)
        {
            SqlServer.Connected -= OnConnected;
            SqlServer.Disconnected -= OnDisconnected;

            Page.Appearing -= OnAppearing;
            Page.Disappearing -= OnDisappearing;
        }

        /// <summary>
        ///     データベースに接続したとき。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnConnected(object sender, ConnectEventArgs e)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                Message = "データベースに接続しました";
                Page.Navigation.PopModalAsync(false);
            });
        }

        /// <summary>
        ///     データベースに接続できなかったとき。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDisconnected(object sender, ConnectEventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                alarts.Add(true);
                await Page.DisplayAlert("データベース接続", "データベース接続に失敗しました。\n" + SqlServer.LastException.Message, "OK");
                alarts.RemoveAt(0);
            });
            Device.BeginInvokeOnMainThread(() =>
            {
                Page.Navigation.PopModalAsync(false);
            });
        }
    }
}
