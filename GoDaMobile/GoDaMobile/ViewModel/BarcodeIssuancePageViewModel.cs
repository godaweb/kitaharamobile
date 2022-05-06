using GoDaMobile.Barcode;
using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Data.Sql.Server;
using GoDaMobile.Pages;
using GoDaMobile.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace GoDaMobile.ViewModel
{
    public class BarcodeIssuancePageViewModel : PageViewModel<BarcodeIssuancePage>
    {
        private string storeNo = " ";  // 20210201
        private string storebak = ""; // 20210421
        private string msgstr = ""; // 20210421
        private string dc;
        private string jan;
        private int sheetno;
        private string productname;
        private string mc;
        private int backorder;
        private int possiblenumber;
        private int stockqty;
        private int orderbacklog;
        private string shelfnumber;
        private string bakjan = "";// 20210201
        private string bakdc = "";// 20210201
        private BarcodeInputType barcodeInputType = BarcodeInputType.Unknown;
        private bool processing = false;

        public ICommand AppearingCommand
        {
            get => new Command(() =>
            {
                IsPageActive = true;
                Initialize();
            });
        }
        public ICommand DisappearingCommand
        {
            get => new Command(() =>
            {
                Terminate();
                IsPageActive = false;
            });
        }
        public BarcodeIssuancePageViewModel()
        {
            MessagingCenter.Subscribe<App, string>(this, "barcode", (s, e) =>
            {               
                Task.Delay(2000); // 20201117
                BarcodeData = e;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BarcodeData)));
                barcodeInputType = BarcodeInputType.Hardware;
                bool res = IsAllLetters(BarcodeData);
                
                if (res == true)
                {
                    if (BarcodeData.Length == 11)
                    {
                        if (DC != "" || DC != null) // 20210201
                        {
                            bakdc = DC;
                        }
                        DC = BarcodeData;
                    }
                    else
                    {
                        if (JAN != "" || JAN != null) // 20210201
                        {
                            bakjan = JAN;
                        }
                        JAN = BarcodeData.PadLeft(13, '0');
                    }
                    OnBarcodeChanged(BarcodeInputType.Hardware);
                }
            });

            // バッテリーの状態を監視
            batteryPowerSource = Battery.PowerSource;
            Battery.BatteryInfoChanged += (s, e) =>
            {
                if (e.PowerSource == BatteryPowerSource.Battery
                    && e.PowerSource != batteryPowerSource)
                {
                    ChangeOperator?.Execute(null);
                }
                batteryPowerSource = e.PowerSource;
            };
        }
        public ICommand ChangeOperator
        {
            get
            {
                return new Command(async () =>
                {
                    await OperatorPopupPage.PushPopupAsync(Page.Navigation);
                });
            }
        }
       
        public bool IsPageActive
        {
            get;
            private set;
        }
       

        private IScannerService scanner;
        private BatteryPowerSource batteryPowerSource;
        public event PropertyChangedEventHandler PropertyChanged;
        public string BarcodeData { get; set; }
        private void Initialize()
        {
            // スキャナを初期化
            scanner = DependencyService.Get<IScannerService>();
            MessagingCenter.Subscribe<App, string>(this, "barcode", (s, e) =>
            {
                BarcodeData = e;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BarcodeData)));
                OnScanned(BarcodeData);
            });
            // 物理キーのクリア処理をハンドリング
            MessagingCenter.Subscribe<Page>(Page, "KeyDown", OnDeviceKeyDown);
            // バッテリーの状態を監視
            batteryPowerSource = Battery.PowerSource;
            Battery.BatteryInfoChanged += OnBatteryInfoChanged;
            StoreNo = storeNo == " " ? "4" : storeNo; // 20210216
        }
        private async void OnScanned(string code)
        {
            bool res = IsAllLetters(code);
            if (code.Length == 11 && res == false)
            {
                if (DC != "" || DC != null) // 20210201
                {
                    bakdc = DC;
                }
                DC = code;               
                await OnBarcodeChanged(BarcodeInputType.Hardware);
            }
            else
            {
                await Task.Delay(2000); //20201027
                string j = code.PadLeft(13, '0');
                if (j.Length == 13 && res == false)//20200710
                {
                    if (JAN != "" || JAN != null) // 20210201
                    {
                        bakjan = JAN;
                    }
                    JAN = j;                   
                    await OnBarcodeChanged(BarcodeInputType.Hardware);
                }
                else
                    JAN = String.Empty;//20200710
            }
        }

        private void Terminate()
        {
            MessagingCenter.Unsubscribe<App, string>(this, "barcode");
            MessagingCenter.Unsubscribe<Page>(Page, "KeyDown");
            // バッテリーの監視を開放
            Battery.BatteryInfoChanged -= OnBatteryInfoChanged;
        }
       
        private void OnDeviceKeyDown(Page page)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                JAN = string.Empty;
            });
        }
        private void OnBatteryInfoChanged(object sender, BatteryInfoChangedEventArgs e)
        {
            // バッテリーを現在使用していて、他の状態から変化したとき
            if (e.PowerSource == BatteryPowerSource.Battery
                && e.PowerSource != batteryPowerSource)
            {
                // オペレーターを強制的に再選択
                ChangeOperatorCommand?.Execute(null);
            }
            batteryPowerSource = e.PowerSource;
        }
        public ICommand ChangeOperatorCommand
        {
            get => new Command(async () =>
            {
                await OperatorPopupPage.PushPopupAsync(Page.Navigation);
            });
        }
        private void FocusStoreNo()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<BarcodeIssuanceDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridStoreNoEntry>("StoreEntry");
                entry.Focus();
            });
        }

        public string StoreNo // 20210201
        {
            get => storeNo;
            set
            {
                storeNo = value == " " ? "4" : value;
                OnPropertyChanged();
            }
        }
        public string DC
        {
            get => dc;
            set
            {
                dc = value;
                OnPropertyChanged();
            }
        }
        public string JAN
        {
            get => jan;
            set
            {
                jan = value;
                OnPropertyChanged();
            }
        }
        public int SheetNo // 20210201
        {
            get => sheetno;
            set
            {
                sheetno = value == 0 ? 1 : value;
                OnPropertyChanged();
            }
        }
        public string ProductName
        {
            get => productname;
            set {productname = value; OnPropertyChanged(); }
        }
        public string MC
        {
            get => mc;
            set { mc = value;OnPropertyChanged(); }
        }
        public int BackOrder
        {
            get => backorder;
            set { backorder = value; OnPropertyChanged(); }
        }
        public int PossibleNumber
        {
            get => possiblenumber;
            set { possiblenumber = value; OnPropertyChanged(); }
        }
        public int StockQuantity
        {
            get => stockqty;
            set { stockqty = value; OnPropertyChanged(); }
        }
        public int OrderBacklog
        {
            get => orderbacklog;
            set { orderbacklog = value; OnPropertyChanged(); }
        }
        public string ShelfNumber
        {
            get => shelfnumber;
            set { shelfnumber = value; OnPropertyChanged(); }
        }
        public ICommand ClearTapped
        {
            get => new Command(() =>
             {
                 ClearAll();
                 FocusStoreNo();
             });
        }
        public ICommand ExitTapped
        {
            get => new Command(() =>
            {
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {                        
                        await Page.Navigation.PopModalAsync();
                    });
                }
            });
        }
        public ICommand SendTapped
        {
            get => new Command(() =>
             {
                 if (!InsertData())
                 {
                     return;
                 }
                 else
                 { ClearAll(); FocusStoreNo(); }

             });
        }

        private void ClearAll()
        {
           // StoreNo = "";
            DC = "";
            JAN = "";
            SheetNo = 0;
            ProductName = "";
            MC = "";            
            BackOrder = 0;
            PossibleNumber = 0;
            StockQuantity = 0;
            OrderBacklog = 0;
            ShelfNumber = "";
            bakjan = "";
            bakdc = "";
        }

        public ICommand DCLabelTapped
        {
            get => new Command(async (p) =>
            {
                // バーコードリーダーオプション
                var options = new MobileBarcodeScanningOptions
                {
                    PossibleFormats = new List<ZXing.BarcodeFormat>()
                    {
                        ZXing.BarcodeFormat.EAN_13,     // JAN
                        ZXing.BarcodeFormat.CODABAR,    // NW-7
                    }
                };

                // バーコードリーダーページ
                var scanPage = new ZXingScannerPage(options);
                await Page.Navigation.PushAsync(scanPage);

                scanPage.OnScanResult += (result) =>
                {
                    scanPage.IsScanning = false;

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await Page.Navigation.PopAsync();

                        barcodeInputType = BarcodeInputType.Camera;
                        if (result.BarcodeFormat == ZXing.BarcodeFormat.CODABAR)
                        {
                            // 文字Aを両端にパディング
                            DC = string.Format("A{0}A", result.Text);
                        }
                        if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            DC = result.Text.PadLeft(13, '0');
                        }
                        if (DC.Length <= 13)
                        {
                           await OnBarcodeChanged(BarcodeInputType.Camera);
                        }
                        else
                        {
                            DC = string.Empty;
                            return;
                        }
                    });
                };
            });
        }

        public ICommand DcChanged
        {
            get => new Command((p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(DC))
                    {
                        //using (var connection = SqlServer.Connect())
                        //{
                        //    var row = connection.GetBarcodeIssueDC(DC, StoreNo);
                        //    if (row != null)
                        //    {
                        //        JAN = row["ＪＡＮコード"].ToString();
                        //        return;
                        //    }
                        //}
                        //if (DC.Contains("A"))
                        //    DC = DC.Trim('A', 'a');                       
                    }
                }
                finally
                {
                }
            });
        }

        public ICommand JanLabelTapped
        {
            get => new Command(async (p) =>
            {
                if (!String.IsNullOrEmpty(StoreNo))
                {
                    var options = new MobileBarcodeScanningOptions
                    {
                        PossibleFormats = new List<ZXing.BarcodeFormat>()
                    {
                        ZXing.BarcodeFormat.EAN_13,     // JAN
                        ZXing.BarcodeFormat.CODABAR,    // NW-7
                    }
                    };
                    var scanPage = new ZXingScannerPage(options);
                    await Page.Navigation.PushAsync(scanPage);

                    scanPage.OnScanResult += (result) =>
                    {
                        scanPage.IsScanning = false;

                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await Page.Navigation.PopAsync();
                            var connection = SqlServer.Connect();
                            barcodeInputType = BarcodeInputType.Camera;
                            if (result.BarcodeFormat == ZXing.BarcodeFormat.CODABAR)
                            {
                                // 文字Aを両端にパディング
                                //  JAN = string.Format("A{0}A", result.Text);
                                string code = string.Format("A{0}A", result.Text);
                                if (code.Contains("A"))
                                {
                                    DC = code.Replace("A", string.Empty);
                                    await OnBarcodeChanged(BarcodeInputType.Camera);
                                    barcodeInputType = BarcodeInputType.Unknown; // 20200814
                                }
                            }
                            if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                            {
                                JAN = result.Text.PadLeft(13, '0');
                                bool j = IsAllLetters(JAN);
                                if (j == false)
                                {
                                    await OnBarcodeChanged(BarcodeInputType.Camera);
                                }
                                else
                                {
                                    JAN = string.Empty;
                                    return;
                                }
                            }

                        });
                    };
                }
                else
                    FocusStoreNo();
            });
        }

        public ICommand JanChanged
        {
            get => new Command(async p =>
            {
                // ハードウェア入力の場合は処理をしない
                if (barcodeInputType == BarcodeInputType.Hardware
                 || barcodeInputType == BarcodeInputType.Camera)
                {
                    return;
                }
                // コードが入力されていない場合はクリア
                if (string.IsNullOrEmpty(JAN))
                {
                    ClearAll();
                    return;
                }
                if (JAN.Length == 13) // コードは最低限13桁必要
                {
                   await OnBarcodeChanged(BarcodeInputType.Keyboard);
                }
                else
                    return;
            });
        }
        public ICommand JanCodeReturnCommand
        {
            get => JanChanged;
        }
        public ICommand OpenSettingCommand
        {
            get => new Command(async () =>
            {
                var settingPage = new SettingPage();
                await Page.Navigation.PushAsync(settingPage);
                await settingPage.PageClosedTask;
            });
        }

        public ICommand OpenVersionCommand
        {
            get => new Command(async () =>
            {
                var versionPage = new VersionPage();
                await Page.Navigation.PushAsync(versionPage);
            });
        }
        public ICommand ExitCommand
        {
            get => new Command(() =>
            {
                DependencyService.Get<IApplicationService>().Exit();
            });
        }
        public static bool IsAllLetters(string s)//20200710
        {
            foreach (char c in s)
            {
                if (!Char.IsLetter(c))
                    return false;
            }
            return true;
        }

        private async Task OnBarcodeChanged(BarcodeInputType inputType)
        {
            try
            {
                using (var connection = SqlServer.Connect())
                {
                    if (storebak != StoreNo) // 20210421
                    {
                        storebak = StoreNo;
                        msgstr = StoreNo == "1" ? "ドラスタ専用バーコードです！" : StoreNo == "4" ? "正規のバーコードです！" : "";
                        await Page.DisplayAlert("", msgstr, "Ok");
                    }
                    bakjan = (bakjan == "" || bakjan == null) ? JAN : bakjan; // 20210218
                    bakdc = (bakdc == "" || bakdc == null) ? DC : bakdc; // 20210218
                  
                    // JANコードおよび商品コードによる商品検索
                    DataRow row = null;
                    if ((JAN == bakjan && DC == bakdc) && (!string.IsNullOrEmpty(DC) && !string.IsNullOrEmpty(JAN))) // 20210201
                    {
                        if ((!string.IsNullOrEmpty(bakdc) && !string.IsNullOrEmpty(bakjan)))
                            SheetNo += 1;
                    }
                    else if ((JAN != bakjan || DC != bakdc) && (!string.IsNullOrEmpty(DC) && !string.IsNullOrEmpty(JAN))) // 20210216
                    {
                        JAN = bakjan;
                        DC = bakdc;
                        await Page.DisplayAlert("", "確定していません！", "Ok");
                        return;
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(JAN))
                        { row = connection.GetBarcodeIssueJAN(JAN, StoreNo); }
                        else if (!string.IsNullOrEmpty(DC))
                            row = connection.GetBarcodeIssueDC(DC, StoreNo);

                        if (row == null)
                        {
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                // await Page.DisplayAlert("", "該当データがありません！とエラーメッセージを出してください。", "OK");
                                await Page.DisplayAlert("", "該当データがありません！", "OK"); // 20210201
                            });
                            return;
                        }
                        else
                        {
                            DC = row["商品コード"].ToString().Trim();
                            JAN = row["ＪＡＮコード"].ToString().Trim();
                            var rows = connection.SearchBarcodeData(DC, StoreNo);
                            if (rows != null)
                            {
                                ProductName = rows["商品名"].ToString();
                                MC = rows["メーカー品番"].ToString();
                                BackOrder = rows["受注残数"] is DBNull ? 0 : (int)decimal.Parse(rows["受注残数"].ToString());
                                PossibleNumber = rows["可能数"] is DBNull ? 0 : (int)decimal.Parse(rows["可能数"].ToString());
                                StockQuantity = rows["現在在庫数"] is DBNull ? 0 : (int)decimal.Parse(rows["現在在庫数"].ToString());
                                OrderBacklog = rows["発注残数"] is DBNull ? 0 : (int)decimal.Parse(rows["発注残数"].ToString());
                                ShelfNumber = rows["棚番"].ToString();
                            }
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                    // バーコード欄を選択状態に設定
                                    var detail = Page.FindByName<BarcodeIssuanceDetailView>("Detail");
                                var sheetEntry = detail.FindByName<DataGridSheetEntry>("SheetEntry");
                                if (!string.IsNullOrEmpty(sheetEntry.Text))
                                {
                                    sheetEntry.CursorPosition = 0;
                                    sheetEntry.SelectionLength = sheetEntry.Text.Length;
                                }
                                    // フォーカスを逃がしてキーボードを隠す
                                    sheetEntry.Focus();
                            });
                        }
                    }                    
                }
            }
            catch (NotSupportedException)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Page.DisplayAlert("重複", "JANコードが重複して登録されています。", "OK"); 
                });
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Page.DisplayAlert("エラー", "エラーが発生しました。\n" + ex.Message, "OK");
                });
            }
            //finally
            //{
            //   // processing = false;
            //    // 入力種別を初期化
            //    barcodeInputType = BarcodeInputType.Unknown;
            //}
        }

        private bool InsertData()
        {
            try
            {
                using (var connection = SqlServer.Connect())
                {
                    try
                    {
                        connection.BeginTransaction();
                        if (!connection.InsertBarcodeIssuance(this, SheetNo))
                        {
                            throw new Exception("データの保存に失敗しました。");
                        }
                        connection.CommitTransaction();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        connection.RollbackTransaction();

                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await Page.DisplayAlert("エラー", ex.Message, "OK");
                        });

                        return false;
                    }
                }
            }

            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Page.DisplayAlert("エラー", ex.Message, "OK");
                });
            }
            return true;
        }
    }
}