using GoDaMobile.Barcode;
using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Data.Sql.Server;
using GoDaMobile.Pages;
using GoDaMobile.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace GoDaMobile.ViewModel
{
    public class ScanPageViewModel : PageViewModel<ScanDataCorrectionPage>
    {
        /// <summary>
        ///     スキャナサービスcommna
        /// </summary>
        private IScannerService scanner;

        /// <summary>
        ///     最終スキャン時刻
        /// </summary>
        private DateTime lastScanTime = DateTime.Now;

        /// <summary>
        ///     バーコード入力タイプ
        /// </summary>
        private BarcodeInputType barcodeInputType = BarcodeInputType.Unknown;

        /// <summary>
        ///     スキャナで読み込んだJANコード
        /// </summary>
        private string scannedJan = string.Empty;

        /// <summary>
        ///     バッテリー状況
        /// </summary>
        private BatteryPowerSource batteryPowerSource;


        private bool processing = false;
        private bool isReadOnly = false;
        /// <summary>

        /// <summary>
        ///     JANコード
        /// </summary>
        private string jan;
        private string janbak;
        /// <summary>
        ///     品番(DC)コード
        /// </summary>
        private string productCode;

        /// <summary>
        ///     品名
        /// </summary>
        private string productName;
        private string customerName;
        private string ordernumber1;
        private string numofOrder;

        /// <summary>
        ///     明細一覧
        /// </summary>
        private ObservableCollection<ScanPageItemViewModel> items;

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public ScanPageViewModel()
        {
            Items = new ObservableCollection<ScanPageItemViewModel>();
        }

        /// <summary>
        ///     ページがアクティブの状態かどうかを取得します。
        /// </summary>
        public bool IsPageActive
        {
            get;
            private set;
        }
        public bool IsReadOnly
        {
            get => isReadOnly;
            set
            {
                isReadOnly = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     得意先名を取得または設定します。
        /// </summary>
        public string CustomerName
        {
            get => customerName;
            set
            {
                customerName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     JANコードを取得または設定します。
        /// </summary>
        public string JAN
        {
            get => jan;
            set
            {
                jan = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     品番(DC)を取得または設定します。
        /// </summary>
        public string ProductCode
        {
            get => productCode;
            set
            {
                productCode = value;
                OnPropertyChanged();
            }
        }
        public string ProductName
        {
            get => productName;
            set
            {
                productName = value;
                OnPropertyChanged();
            }
        }

        public string Ordernumber1 // 20200724
        {
            get => ordernumber1;
            set
            {
                ordernumber1 = value;
                OnPropertyChanged();
            }
        }

        public string NumofOrder// 20200724
        {
            get => numofOrder;
            set
            {
                numofOrder = value;
                OnPropertyChanged();
            }
        }
        public string Barcode { get; set; }

        /// <summary>
        ///     明細一覧を取得します。
        /// </summary>
        public ObservableCollection<ScanPageItemViewModel> Items
        {
            get => items;
            set
            {
                items = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     ページが表示されようとしているとき。
        /// </summary>
        public ICommand AppearingCommand
        {
            get => new Command(() =>
            {
                IsPageActive = true;
                Initialize();
            });
        }

        /// <summary>
        ///     ページが閉じられようとしているとき。
        /// </summary>
        public ICommand DisappearingCommand
        {
            get => new Command(() =>
            {
                Terminate();
                IsPageActive = false;
            });
        }

        /// <summary>
        ///     終了ボタンがタップされたとき。
        /// </summary>
        public ICommand EndTappedCommand
        {
            get => new Command(async () =>
            {
                await Page.Navigation.PopModalAsync();
            });
        }

        public ICommand SendTappedCommand
        {
            get => new Command(async (p) =>
            {
                IsReadOnly = true;
                if (await Save())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        ClearAll();
                        FocusJan();
                        IsReadOnly = false;
                    });
                }
            });
        }
        
        public void ClearAll()
        {
            JAN = string.Empty;
            ProductCode = String.Empty;
            Items?.Clear();
        }
        private async Task<bool> Save()
        {
            try
            {
                if (Items.Count == 0)
                {
                    return true;
                }

                using (var connection = SqlServer.Connect())
                {
                    try
                    {
                        connection.BeginTransaction();

                        foreach (var item in Items)
                        {
                            await connection.ScanInspectionUpdate(this, item);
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
            return false;
        }
        /// <summary>
        ///     JANコードラベルがタップされたとき。
        /// </summary>
        public ICommand JanCodeLabelTappedCommand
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
                          ProductCode= string.Format("A{0}A", result.Text);                            
                        }
                        if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            // 0をパディング(先頭0対策)
                            JAN = result.Text.PadLeft(13, '0');                          
                        }
                        if (JAN.Length == 13)
                        {
                            OnBarcodeChanged(BarcodeInputType.Camera);
                        }
                        else
                        {
                            JAN = string.Empty;
                            janbak = null;
                            return;
                        }


                    });
                };
            });
        }

        public ICommand JanCodeChangedCommand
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
                    OnBarcodeChanged(BarcodeInputType.Keyboard);
                }
                else
                    return;
            });
        }



        public ICommand JanCodeReturnCommand
        {
            get => JanCodeChangedCommand;
        }

        public ICommand DCLabelTappedCommand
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
                            ProductCode = string.Format("A{0}A", result.Text);
                        }
                        if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            ProductCode = result.Text.PadLeft(13, '0');                            
                        }
                        if (ProductCode.Length <= 13)
                        {
                            OnBarcodeChanged(BarcodeInputType.Camera);
                        }
                        else
                        {
                            ProductCode = string.Empty;                        
                            return;
                        }
                    });
                };
            });
        }
        public ICommand DCChangedCommand
        {
            get => new Command((p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(ProductCode))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            var jan = connection.SearchProductCode(ProductCode);
                            if (jan != null)
                            {
                                JAN = jan["バーコード"].ToString();
                                return;
                            }
                        }
                        if(ProductCode.Contains("A"))
                        ProductCode = ProductCode.Trim('A', 'a');  
                    }
                }
                finally
                {
                }              
            });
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

        public ICommand ChangeOperatorCommand
        {
            get => new Command(async () =>
            {
                await OperatorPopupPage.PushPopupAsync(Page.Navigation);
            });
        }

        /// <summary>
        ///     初期化処理を実行します。
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        public string BarcodeData { get; set; }
        private void Initialize()
        {
            // スキャナを初期化
            scanner = DependencyService.Get<IScannerService>();

            // 物理スキャンイベントをハンドリング
            //   MessagingCenter.Subscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned", OnScanned);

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

            // JANコード入力欄にフォーカスを設定
            //FocusJan();
           
        }
        private void OnScanned(string code)
        {
            bool res = IsAllLetters(code);
            string j = code.PadLeft(13, '0');

            if (j.Length == 13 && res == true)//20200710
            {
                JAN = j;
                scannedJan = JAN;
                if (janbak == null) // added by TTW 20200724
                    janbak = JAN;
                    OnBarcodeChanged(BarcodeInputType.Hardware);
            }
            else
                JAN = String.Empty;//20200710

        }
        public static bool IsAllLetters(string s)
        {
            foreach (char c in s)
            {
                if (Char.IsLetter(c))
                    return false;
            }
            return true;
        }
        /// <summary>
        ///     終了処理を実行します。
        /// </summary>
        private void Terminate()
        {
            // 物理スキャナイベントを開放
           // MessagingCenter.Unsubscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned");
            MessagingCenter.Unsubscribe<App, string>(this, "barcode");
            // 物理キーのクリア処理を開放
            MessagingCenter.Unsubscribe<Page>(Page, "KeyDown");

            // バッテリーの監視を開放
            Battery.BatteryInfoChanged -= OnBatteryInfoChanged;
        }


        /// <summary>
        ///     JANコード入力欄にフォーカスを設定する。
        /// </summary>
        /// <returns></returns>
        private void FocusJan()
        {          
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<ScanDataDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridJanEntry>("JanEntry");
                entry.Focus();
            });
        }

     

        /// <summary>
        ///     物理スキャンイベント処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnScanned(object sender, ScannerEventArgs e)
        {
            // ページがアクティブ
            if (!IsPageActive)
            {
                return;
            }

            // オペレーター未選択の回避
            if (GlobalSettings.Instance.Operator == null)
            {
                return;
            }

            // 前回のスキャンから2秒経過しないとスキャンしない
            if ((DateTime.Now - lastScanTime) < TimeSpan.FromSeconds(2d))
            {
                return;
            }
            lastScanTime = DateTime.Now;

            // 読み込み方式を設定
            barcodeInputType = BarcodeInputType.Hardware;

            // バイブレーション
            Vibration.Vibrate(TimeSpan.FromMilliseconds(100));

            // 13桁に補正(先頭0対策)
           
            string jancode = "";
            if (e.Code.Contains("A"))
            {
                ProductCode = e.Code;
            }
            else
            {
                jancode = e.Code.PadLeft(13, '0');
                bool resultj = jancode.Any(x => !char.IsLetter(x));
                //await Page.DisplayAlert("Letter check", "Jancode is " + resultj, "ok");

                if (jancode.Length == 13)//20200710
                {
                    JAN = jancode;
                    scannedJan = JAN;

                    // バーコード処理
                    OnBarcodeChanged(BarcodeInputType.Hardware);
                }
                else
                    JAN = String.Empty;//20200710
            }
        }


        /// <summary>
        ///     物理キーでクリア処理
        /// </summary>
        /// <param name="page"></param>
        private void OnDeviceKeyDown(Page page)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                JAN = string.Empty;
            });
        }


        /// <summary>
        ///     バッテリーの状態が変化したとき。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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


        /// <summary>
        ///     バーコードが変更されたとき。
        /// </summary>
        private void OnBarcodeChanged(BarcodeInputType inputType)
        {
            if (processing)
            {
                return;
            }
            if (inputType == BarcodeInputType.Keyboard && scannedJan == JAN)
            {
                return;
            }
            processing = true;

            try
            {
                using (var connection = SqlServer.Connect())
                {
                    // JANコードおよび商品コードによる商品検索 
                    if (String.IsNullOrEmpty(ProductCode))
                    {
                        var row = connection.SearchProductCode(JAN);
                        if (row == null)
                        {
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                await Page.DisplayAlert("検索", "JANコードまたは商品コードが見つかりませんでした。", "OK");
                            });
                            return;
                        }
                        ProductCode = row["商品コード"].ToString();
                    }
                  
                    var rows = connection.SearchScanDataItem(ProductCode);
                    var items = new ObservableCollection<ScanPageItemViewModel>();

                    foreach (var r in rows)
                    {
                        // モデルを生成
                        var item = new ScanPageItemViewModel(this)
                        {
                            ManufactureName = r["メーカー名"].ToString(),
                            ManufacturePartNum = r["メーカー品番"].ToString(),
                            NumberOfPurchase = (int)decimal.Parse(r["仕入累計数"].ToString()),
                            EntranceExam = (int)decimal.Parse(r["入検"].ToString()),
                            EntranceExamOld = (int)decimal.Parse(r["入検"].ToString()),
                            OperatorCode = r["オペレータコード"].ToString(),
                            CustomerName = r["得名"].ToString(),
                            SaleInspection = (int)decimal.Parse(r["売検"].ToString()),
                            SaleInspectionOld = (int)decimal.Parse(r["売検"].ToString()),
                            ProductName = r["商名"].ToString(),
                            PersonInCharge = r["担当者コード"].ToString(),
                            OrderNumber = r["受注番号"].ToString() + "-" + r["受注行"].ToString(),
                            Ordernumber1 = r["発注番号"].ToString() + "-" + r["受注行"].ToString(), // 20200724
                            NumofOrder = "(" + r["受注数"].ToString().Split('.')[0] + ")",// 20200724
                            OrderNum = r["受注番号"].ToString(),
                            OrderNum1 = r["発注番号"].ToString(), // 20200729
                            OrderLineNumber = r["受注行"].ToString(),
                            CustomerCode = r["得意先コード"].ToString(),
                            StaffCode = r["担当者コード"].ToString(),
                            Flg1 = r["Flg1"].ToString(),
                            Flg2 = r["Flg2"].ToString(),
                            SerialNo = r["連番"].ToString(),
                        };
                        if (item.Flg1 == "True")
                        {
                            item.BackGroundColor = Color.FromHex("ffcccb");
                            item.Isdisable = true; // 20200729
                        }
                        items.Add(item);
                    }
                   
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        Items = items;
                        // 明細が見つからない場合
                        if (items.Count == 0)
                        {
                            // 長いバイブレーション
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                            await Page.DisplayAlert("検索", "検索結果がありません。", "OK");
                            return;
                        }
                        else
                        {
                            // 確認バイブレーション
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(100));

                        }

                        // 明細トップへスクロール
                        var inspection = Page.FindByName<ScanDataItemView>("Details");
                        var scrollView = inspection.FindByName<ScrollView>("ScrollView");
                        await scrollView.ScrollToAsync(0, 0, false);



                        //// バーコード欄を選択状態に設定
                        var detail = Page.FindByName<ScanDataDetailView>("Detail");
                        var janEntry = detail.FindByName<DataGridJanEntry>("JanEntry");
                        if (!string.IsNullOrEmpty(janEntry.Text))
                        {
                            janEntry.CursorPosition = 0;
                            janEntry.SelectionLength = janEntry.Text.Length;
                        }

                        //// フォーカスを逃がしてキーボードを隠す
                        janEntry.Unfocus();
                    });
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
            finally
            {
                processing = false;
                // 入力種別を初期化
                barcodeInputType = BarcodeInputType.Unknown;
              
            }
        }

    }
}
