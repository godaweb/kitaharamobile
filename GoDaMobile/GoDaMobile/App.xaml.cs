using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Pages;
using GoDaMobile.Services;
using GoDaMobile.Settings;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Microsoft.AppCenter.Distribute;
using System;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
namespace GoDaMobile
{
    public partial class App : Application
    {
        private IApplicationService applicationService;


        public App()
        {
            InitializeComponent();

            Initialize();
        }

        private void Initialize()
        {
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            //MainPage = new NavigatablePage(new ReceivePage());
            MainPage = new NavigatablePage(new MainPage());

            // データベース接続を試行する
            LoadingPage.ConnectAsync(MainPage);

            // アプリケーションサービス
            applicationService = new ApplicationService();

            // アイドル時間で終了
            applicationService.IdleTimeout += (s, e) =>
            {
                applicationService.Exit();
            };
        }

        private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            e.SetObserved();
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                MainPage.DisplayAlert("例外", "予期しないエラーが発生しました" + e.Exception.Message, "OK");
            });
        }

        protected override void OnStart()
        {
            //if (!AppCenter.Configured)
            //{
            //    Push.PushNotificationReceived += (s, e) =>
            //    {
            //        System.Diagnostics.Debug.WriteLine(e.Title);
            //        System.Diagnostics.Debug.WriteLine(e.Message);
            //    };
            //}

            AppCenter.Start("android=0fc36bfd-a6b7-4693-b2b2-5dbddb07280a;",
                   typeof(Analytics), typeof(Crashes), typeof(Distribute));
        }

        protected override void OnSleep()
        {
#if !DEBUG
            applicationService.Exit();
#endif
        }

        protected override void OnResume()
        {
            // Handle when your app resumes
        }
    }
}
