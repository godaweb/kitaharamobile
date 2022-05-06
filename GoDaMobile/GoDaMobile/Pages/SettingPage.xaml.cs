using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Services;
using GoDaMobile.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Pages
{
    /// <summary>
    ///     設定ページのコードビアインド
    /// </summary>
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class SettingPage : AwaitableContentPage<bool>, INavigatable
	{
        private IUpdateDownload updater;


        /// <summary>
        ///     SQL Server 設定
        /// </summary>
        private SqlServerSetting sqlServerSetting;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
		public SettingPage()
		{
			InitializeComponent();

            sqlServerSetting = ApplicationSettings.Instance.GetValue(new SqlServerSetting());
            BindingContext = sqlServerSetting;
		}


        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            ApplicationSettings.Instance.SetValue(sqlServerSetting);
            ApplicationSettings.Instance.Save();

            LoadingPage.ConnectAsync(this);
        }


        protected override bool OnBackButtonPressed()
        {
            //return LoadingPage.Connect(this);
            return base.OnBackButtonPressed();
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
            ApplicationSettings.Instance.SetValue(sqlServerSetting);
            ApplicationSettings.Instance.Save();
        }

        public void OnNavigatedTo(NavigatableEventArgs e)
        {
        }

        private void OnUpdateClicked(object sender, EventArgs e)
        {
            updater = DependencyService.Get<IUpdateDownload>();
            updater.Start();
        }
    }
}