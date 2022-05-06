using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using Rg.Plugins.Popup.Extensions;

using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Settings;
using GoDaMobile.Pages;
using GoDaMobile.ViewModel;

namespace GoDaMobile.Pages
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ReceivePage : ContentPage, INavigatable
	{
        private int _backButtonPressCount = 0;

		public ReceivePage()
		{
			InitializeComponent();

            SqlServer.Connected += async (s, e) =>
            {
                // オペレーターポップアップ
                if (GlobalSettings.Instance.Operator == null)
                {
                    SelectOperator();
                }
                else
                {
                    await FocusJan();
                }
            };

            SqlServer.Disconnected += (s, e) =>
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PopModalAsync(false);
                });
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PushAsync(new SettingPage(), false);
                });
            };

            // 物理キーでのクリア処理
            MessagingCenter.Subscribe<Page>(this, "KeyDown", (page) =>
            {
                if (BindingContext is ReceivePageViewModel model)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        model.JAN = string.Empty;
                    });
                }
            });
        }


        public bool IsActive
        {
            get;
            private set;
        }


        protected override async void OnAppearing()
        {
            IsActive = true;

            await FocusJan();

            base.OnAppearing();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            IsActive = false;
        }


        private async void SelectOperator()
        {
            var popup = await OperatorPopupPage.PushPopupAsync(Navigation);
            if (popup != null)
            {
                popup.Disappearing += async (s, e) =>
                {
                    await FocusJan();
                };
            }
        }

        private Task FocusJan()
        {
            return Task.Run(() =>
            {
                Task.Delay(1000);
                Device.BeginInvokeOnMainThread(() =>
                {
                    var detail = this.FindByName<ProductDetailView>("product");
                    detail.Focus();
                    var entry = detail.FindByName<DataGridJanEntry>("JANEntry");
                    if (entry != null)
                    {
                        entry.Focus();
                    }
                });
            });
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

        public void OnNavigatedFrom(Controls.NavigatableEventArgs e)
        {
        }

        public void OnNavigatedTo(Controls.NavigatableEventArgs e)
        {
        }

        // バックボタンを3回押すと前の画面に戻る
        protected override bool OnBackButtonPressed()
        {
            //return base.OnBackButtonPressed();
            _backButtonPressCount++;

            return _backButtonPressCount < 3;
        }
    }
}