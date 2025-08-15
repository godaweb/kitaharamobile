using GoDaMobile.Controls;
using GoDaMobile.Pages;
using GoDaMobile.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     メインメニューを表示するメインページのビューモデルクラス。
    /// </summary>
    public class MainPageViewModel : PageViewModel<MainPage>
    {
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public MainPageViewModel()
        {
            // アプリケーションサービスを取得
            var applicationService = DependencyService.Get<IApplicationService>();

            // ショートカット文字列を取得
            var shortcut = applicationService.ShortcutKey;
            if ("receive".Equals(shortcut))
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    PickingCommand.Execute(this);
                });
            }
        }


        /// <summary>
        ///     入荷検品画面を開くコマンドを取得します。
        /// </summary>
        public ICommand PickingCommand
        {
            get => new Command(async () =>
            {
                var page = new ReceivePage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }

        /// <summary>
        ///     売上検品画面を開くコマンドを取得します。
        /// </summary>
        public ICommand CheckReceivedCommand
        {
            get => new Command(async () =>
            {
                var page = new SendPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }

        /// <summary>
        ///     オペレーター変更コマンド。
        /// </summary>
        public ICommand ChangeOperatorCommand
        {
            get => new Command(async () =>
            {
                await OperatorPopupPage.PushPopupAsync(Page.Navigation);
            });
        }

        /// <summary>
        ///     設定画面表示コマンド。
        /// </summary>
        public ICommand OpenSettingCommand
        {
            get => new Command(async () =>
            {
                var settingPage = new SettingPage();
                await Page.Navigation.PushAsync(settingPage);
                await settingPage.PageClosedTask;
            });
        }

        /// <summary>
        ///     バージョン情報画面表示コマンド。
        /// </summary>
        public ICommand OpenVersionCommand
        {
            get => new Command(async () =>
            {
                var versionPage = new VersionPage();
                await Page.Navigation.PushAsync(versionPage);
            });
        }

        /// <summary>
        ///     アプリケーション終了コマンド。
        /// </summary>
        public ICommand ExitCommand
        {
            get => new Command(() =>
            {
                DependencyService.Get<IApplicationService>().Exit();
            });
        }

        /// <summary>
        ///     検品修正画面を開くコマンドを取得します。
        /// </summary>
        public ICommand EditCommand
        {
            get => new Command(async () =>
            {
                var page = new EditPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }

        /// <summary>
        ///     売上修正画面を開くコマンドを取得します。
        /// </summary>
        public ICommand EditSalesCommand
        {
            get => new Command(async () =>
            {
                var page = new EditSalesPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }

        public ICommand ScanDataCorrectionCommand
        {
            get => new Command(async () =>
             {
                 var page = new ScanDataCorrectionPage();
                 await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
             });
        }

        /// <summary>
        ///     ドラスタ一括売上計上画面を開くコマンドを取得します。
        /// </summary>
        public ICommand EditDriversStandCommandA
        {
            get => new Command(async () =>
            {
                var temp = (Xamarin.Forms.Button)Page.FindByName("DriversStandA");
                temp.IsEnabled = false;

                MainPage.DataInspection = false;
                var editDriversStandPage = new EditDriversStandPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(editDriversStandPage), false);

                await Task.Delay(1000);
                temp.IsEnabled = true;
            });
        }

        public ICommand EditDriversStandCommandC
        {
            get => new Command(async () =>
            {
                var temp = (Xamarin.Forms.Button)Page.FindByName("DriversStandC");
                temp.IsEnabled = false;

                MainPage.DataInspection = false;
                var saleInspectionpage = new SaleInspectionPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(saleInspectionpage), false);
                await Task.Delay(1000);
                temp.IsEnabled = true;
            });
        }

        /// <summary>
        ///     ドラスタ一括売上計上画面を開くコマンドを取得します。
        /// </summary>
        public ICommand EditDriversStandCommandB
        {
            get => new Command(async () =>
            {
                var temp = (Xamarin.Forms.Button)Page.FindByName("DriversStandB");
                temp.IsEnabled = false;

                MainPage.DataInspection = true;
                var editDriversStandPage = new EditDriversStandPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(editDriversStandPage), false);

                await Task.Delay(1000);
                temp.IsEnabled = true;
            });
        }

        public ICommand ShippingConfirmation
        {
            get => new Command(async () =>
            {
                var temp = (Xamarin.Forms.Button)Page.FindByName("ShippingSConfirm");
                temp.IsEnabled = false;
                MainPage.DataInspection = true;
                var shippingconfirm = new ShippingConfirmPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(shippingconfirm), false);
                await Task.Delay(1000);
                temp.IsEnabled = true;
            });
        }

        public ICommand InventoryCheck // 20201023
        {
            get => new Command(async () =>
            {
                var temp = (Xamarin.Forms.Button)Page.FindByName("InventoryCheck");
                temp.IsEnabled = false;
                MainPage.DataInspection = true;
                var inventorycheck = new InventoryCheckPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(inventorycheck), false);
                await Task.Delay(1000);
                temp.IsEnabled = true;
            });
        }

        public ICommand BarcodeIssuanceCommand
        {
            get => new Command(async () =>
            {
                var page = new BarcodeIssuancePage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }
        public ICommand ShelfNumberCommand // 20210211
        {
            get => new Command(async () =>
            {
                var page = new ShelfNumerSaleInspectionPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }
        public ICommand PickingNoSaleCommand
        {
            get => new Command(async () =>
            {
                var page = new PickingNoSaleReg();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }
        public ICommand ProductInquiryCommand
        {
            get => new Command(async () =>
            {
                var page = new ProductInquiryPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }
        public ICommand WebOrderEntryCommand
        {
            get => new Command(async () =>
            {
                var page = new WebOrderEntryPage();
                await Page.Navigation.PushModalAsync(new NavigatablePage(page), false);
            });
        }
    }
}
