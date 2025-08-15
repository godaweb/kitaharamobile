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
using System.Data;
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
    public class WebOrderEntryPageViewModel : PageViewModel<WebOrderEntryPage>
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
        private string mc;
        private string customerCD;
        private string staffCD;

        /// <summary>
        ///     品名
        /// </summary>
        private string productName;
        private string customerName;
        private string ordernumber1;
        private string numofOrder;

        private Int16 orderReceived;
        private Int16 backOrder;
        private Int16 possibleNumber;
        private Int16 stockQuantity;
        private Int16 orderBacklog;
        private string shelfNumber;
        private string remark;
        private string Businesscode;

        public static DataRow rowCache;

        /// <summary>
        ///     明細一覧
        /// </summary>
        private ObservableCollection<WebOrderEntryItemViewModel> items;

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public WebOrderEntryPageViewModel()
        {
            Items = new ObservableCollection<WebOrderEntryItemViewModel>();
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
        public string MC
        {
            get => mc;
            set
            {
                mc = value;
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

        public string CustomerCD
        {
            get => customerCD;
            set
            {
                customerCD = value;
                OnPropertyChanged();
            }
        }
        public string StaffCD
        {
            get => staffCD;
            set
            {
                staffCD = value;
                OnPropertyChanged();
            }
        }
        public string Remark
        {
            get => remark;
            set
            {
                remark = value;
                OnPropertyChanged();
            }
        }
        public ICommand CustomerChanged
        {
            get => new Command(async (p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(CustomerCD))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            var customer = connection.SearchCustomer(CustomerCD);
                            if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                            {
                                CustomerName = customer["略名"].ToString();
                                Businesscode = customer["業態コード"].ToString();
                                return;
                            }
                        }
                    }
                }
                finally
                {
                }
                CustomerName = string.Empty;
            });
        }
        public ICommand CustomerCodeReturnCommand
        {
            get => new Command((p) =>
            {
                if (p is Entry entry)
                {
                    entry.Focus();
                }
            });
        }
        public ICommand StaffChanged
        {
            get => new Command(async (p) =>
            {
            });
        }
        public ICommand StaffCodeReturnCommand
        {
            get => new Command((p) =>
            {
                if (p is Entry entry)
                {
                    entry.Focus();
                }
            });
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
        public Int16 BackOrder
        {
            get => backOrder;
            set
            {
                backOrder = value;
                OnPropertyChanged();
            }
        }
        public Int16 PossibleNumber
        {
            get => possibleNumber;
            set
            {
                possibleNumber = value;
                OnPropertyChanged();
            }
        }
        public Int16 StockQuantity
        {
            get => stockQuantity;
            set
            {
                stockQuantity = value;
                OnPropertyChanged();
            }
        }
        public Int16 OrderBacklog
        {
            get => orderBacklog;
            set
            {
                orderBacklog = value;
                OnPropertyChanged();
            }
        }
        public string ShelfNumber
        {
            get => shelfNumber;
            set
            {
                shelfNumber = value;
                OnPropertyChanged();
            }
        }
        public Int16 OrderReceived
        {
            get => orderReceived;
            set
            {
                orderReceived = value;
                OnPropertyChanged();
            }
        }
        public string Barcode { get; set; }

        /// <summary>
        ///     明細一覧を取得します。
        /// </summary>
        //public ObservableCollection<ProductInquiryItemViewModel> Items
        //{
        //    get => items;
        //    set
        //    {
        //        items = value;
        //        OnPropertyChanged();
        //    }
        //}
        public ObservableCollection<WebOrderEntryItemViewModel> Items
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
        public int nextpoint = 0;
        public ICommand NextCommand // 20220804
        {
            get => new Command(async () =>
            {
                nextpoint += 1;
                strpoint += 20;
                endpoint += 20;
                Nextbtn = insrow >= strpoint && insrow < endpoint ? false : true;
                Backbtn = strpoint == 1 ? false : true;
                GetRow("N", strpoint, endpoint);
            });
        }
        public ICommand BackCommand // 20220804
        {
            get => new Command(async () =>
            {
                nextpoint -= 1;
                strpoint -= 20;
                endpoint -= 20;
                Nextbtn = insrow >= strpoint && insrow < endpoint ? false : true;
                Backbtn = strpoint == 1 ? false : true;
                GetRow("B", strpoint, endpoint);
            });
        }
        public ICommand SaveTappedCommand
        {
            get => new Command(async () =>
            {
                if (await Save())
                {
                    ClearAll();
                    JAN = string.Empty;
                    FocusJan();
                }
                else
                {
                    FocusJan();
                }
            });
        }

        private async Task<bool> Save()
        {
            using (var connection = SqlServer.Connect())
            {
                try
                {
                    connection.BeginTransaction();
                    var code = GlobalSettings.Instance.Operator.Code;
                    if (!connection.WebOrderEntrySave(rowCache, remark, orderReceived, code, CustomerCD, StaffCD, JAN))
                    {
                        throw new Exception("データの保存に失敗しました。");
                    }
                    connection.CommitTransaction();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
        bool nextbtn = true;
        bool backbtn = true;
        public bool Nextbtn
        {
            get => nextbtn;
            set
            {
                nextbtn = value;
                OnPropertyChanged();
            }
        }
        public bool Backbtn
        {
            get => backbtn;
            set
            {
                backbtn = value;
                OnPropertyChanged();
            }
        }
        public void GetRow(string btn, int strpoint, int endpoint)
        {
            using (var connection = SqlServer.Connect())
            {
                var code = GlobalSettings.Instance.Operator.Code;
                var rows = connection.SearchProductInquiryData(code, strpoint, endpoint,"web");
                var items = new ObservableCollection<WebOrderEntryItemViewModel>();
                Items.Clear(); // 20220802

                foreach (var r in rows)
                {
                    int UriRuiSu = r["売上累計数"] == DBNull.Value ? 0 : (int)Decimal.Parse(r["売上累計数"].ToString());
                    Decimal SirRuiSu = r["仕入累計数"] == DBNull.Value ? 0 : Decimal.Parse(r["仕入累計数"].ToString());
                    //Decimal Su = 0; // r["数量"] == DBNull.Value ? 0: Decimal.Parse(r["数量"].ToString());
                    Decimal HatSu = r["発注数"] == DBNull.Value ? 0 : Decimal.Parse(r["発注数"].ToString());
                    int JyuSu = r["受注数"] == DBNull.Value ? 0 : (int)Decimal.Parse(r["受注数"].ToString());
                    Decimal SirKei = r["仕入合計"] == DBNull.Value ? 0 : Decimal.Parse(r["仕入合計"].ToString());
                    Int32 UriKbnCD = r["売上区分コード"] == DBNull.Value ? 0 : (int)Decimal.Parse(r["売上区分コード"].ToString());
                    string Departure = "";

                    if (HatSu > 0 & SirRuiSu == 0)
                    {
                        Departure = "＊";
                    }
                    else
                    {
                        if (HatSu > 0 & HatSu > SirRuiSu)
                        {
                            Departure = "▲";
                        }
                        else
                        {
                            if (HatSu > 0 & HatSu == SirRuiSu & !(SirRuiSu - SirKei).Equals(0))
                            {
                                Departure = "×";
                            }
                            else
                            {
                                if (HatSu > 0 & HatSu == SirRuiSu)
                                {
                                    Departure = "●";
                                }
                                else
                                {
                                    Departure = " ";
                                }
                            }
                        }
                    }
                    // モデルを生成
                    var item = new WebOrderEntryItemViewModel(this)
                    {
                        CustomerName = r["略名"].ToString(),
                        AnswerName = r["回答名"].ToString(),
                        OrderDate = DateTime.Parse(r["受注日"].ToString()).ToString("yyyy-MM-dd"),//string.Format("{0:yyyy/MM/dd}", r["受注日"].ToString()),
                        CustomerCD = r["得意先コード"].ToString(),
                        StaffCode = r["担当者コード"].ToString(),
                        Answerduedate = r["回答納期"] == DBNull.Value ? "" : DateTime.Parse(r["回答納期"].ToString()).ToString("yyyy-MM-dd"), // != "0" ? r["発注番号"].ToString() + "-" + r["受注行番号"].ToString() : "",
                        Departure = Departure,
                        OrderReceived = JyuSu,
                        Shipping = UriRuiSu,
                        ReceiveBalance = JyuSu - UriRuiSu,
                        OrderClass = r["発注区分"].ToString()
                    };
                    Items.Add(item);
                }
            }
        }
        public ICommand ClearCommand
        {
            get => new Command(() =>
            {
                Remark = "";
                ClearAll();
            });
        }

        public void ClearAll()
        {
            JAN = string.Empty;
            ProductName = String.Empty;
            MC = String.Empty;
            CustomerCD = string.Empty;
            StaffCD = string.Empty;
            BackOrder = 0;
            PossibleNumber = 0;
            StockQuantity = 0;
            OrderBacklog = 0;
            ShelfNumber = "";
            OrderReceived = 0;
            Items?.Clear();
            FocusJan();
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
                            ProductCode = result.Text;// string.Format("A{0}A", result.Text);
                            OnBarcodeChanged(BarcodeInputType.Camera);
                        }
                        if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            // 0をパディング(先頭0対策)
                            JAN = result.Text.PadLeft(13, '0');
                        }
                        if (!string.IsNullOrEmpty(CustomerCD))
                        {
                            if (CustomerCD.Length < 3) // 20220728
                            {
                                CustomerCD = int.Parse(CustomerCD).ToString("D3");
                            }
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
                        if (ProductCode.Contains("A"))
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
            FocusJan(); // 20200317 TTW
        }
        private void OnScanned(string code)
        {
            bool res = IsAllLetters(code);
            string j = code.PadLeft(13, '0');
            if (!String.IsNullOrEmpty(CustomerCD))
            {
                if (CustomerCD.Length < 3) // 20220728
                {
                    CustomerCD = int.Parse(CustomerCD).ToString("D3");
                }
            }
            if (j.Length < 13 && j.Length == 11)
            {
                ProductCode = j;
                OnBarcodeChanged(BarcodeInputType.Hardware);
            }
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
                var detail = Page.FindByName<WebOrderEntryDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridJanEntry>("JANEntry");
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
        public int strpoint = 0;
        public int endpoint = 0;
        public int insrow = 0;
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
                    DataRow row = null;
                    if (!String.IsNullOrEmpty(JAN))
                    { row = connection.SearchProductCode(JAN); }
                    else if (!string.IsNullOrEmpty(ProductCode))
                        row = connection.SearchProductCode(ProductCode);

                    if (row == null)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await Page.DisplayAlert("検索", "JANコードまたは商品コードが見つかりませんでした。", "OK");
                        });
                        return;
                    }
                    else
                    {
                        rowCache = row;
                        JAN = row["バーコード"].ToString();
                        ProductName = row["商品名"].ToString();
                        ProductCode = row["商品コード"].ToString();
                        MC = row["メーカー品番"].ToString();
                        BackOrder = (Int16)decimal.Parse(row["受注残数"].ToString());
                        decimal possnum = decimal.Parse(row["現在在庫数"].ToString()) - decimal.Parse(row["受注残数"].ToString());
                        PossibleNumber = (Int16)decimal.Parse(possnum.ToString());
                        StockQuantity = (Int16)decimal.Parse(row["現在在庫数"].ToString());
                        OrderBacklog = (Int16)decimal.Parse(row["発注残数"].ToString());
                        ShelfNumber = row["棚番"].ToString();
                    }
                    var code = GlobalSettings.Instance.Operator.Code;
                    var insres = connection.InsertTempProduct(ProductCode, CustomerCD,Businesscode, StaffCD, code, "web");
                    strpoint = 1; endpoint = 20;
                    if (insres.Count() > 0)
                    {
                        insrow = insres.Count();
                        var rows = connection.SearchProductInquiryData(code, strpoint, endpoint,"web");
                        var items = new ObservableCollection<WebOrderEntryItemViewModel>();
                        Items.Clear(); // 20220802
                        Nextbtn = insres.Count() > 20 ? true : false;
                        Backbtn = false;
                        foreach (var r in rows)
                        {
                            int UriRuiSu = r["売上累計数"] == DBNull.Value ? 0 : (int)Decimal.Parse(r["売上累計数"].ToString());
                            Decimal SirRuiSu = r["仕入累計数"] == DBNull.Value ? 0 : Decimal.Parse(r["仕入累計数"].ToString());
                            Decimal Su = r["数量"] == DBNull.Value ? 0 : Decimal.Parse(r["数量"].ToString());
                            Decimal HatSu = r["発注数"] == DBNull.Value ? 0 : Decimal.Parse(r["発注数"].ToString());
                            int JyuSu = r["受注数"] == DBNull.Value ? 0 : (int)Decimal.Parse(r["受注数"].ToString());
                            Decimal SirKei = r["仕入合計"] == DBNull.Value ? 0 : Decimal.Parse(r["仕入合計"].ToString());
                            Int32 UriKbnCD = r["売上区分コード"] == DBNull.Value ? 0 : (int)Decimal.Parse(r["売上区分コード"].ToString());
                            string Departure = "";
                            //if (UriRuiSu > 0 & Su == 0)
                            //{
                            //    dataTable.Rows[i]["売上マーク"] = "×";
                            //}
                            if (HatSu > 0 & SirRuiSu == 0)
                            {
                                Departure = "＊";
                            }
                            else
                            {
                                if (HatSu > 0 & HatSu > SirRuiSu)
                                {
                                    Departure = "▲";
                                }
                                else
                                {
                                    if (HatSu > 0 & HatSu == SirRuiSu & !(SirRuiSu - SirKei).Equals(0))
                                    {
                                        Departure = "×";
                                    }
                                    else
                                    {
                                        if (HatSu > 0 & HatSu == SirRuiSu)
                                        {
                                            Departure = "●";
                                        }
                                        else
                                        {
                                            Departure = " ";
                                        }
                                    }
                                }
                            }

                            // モデルを生成
                            var item = new WebOrderEntryItemViewModel(this)
                            {
                                CustomerName = r["略名"].ToString(),
                                AnswerName = r["回答名"].ToString(),
                                OrderDate = DateTime.Parse(r["受注日"].ToString()).ToString("yyyy-MM-dd"),//string.Format("{0:yyyy/MM/dd}", r["受注日"].ToString()),
                                CustomerCD = r["得意先コード"].ToString(),
                                StaffCode = r["担当者コード"].ToString(),
                                Answerduedate = r["回答納期"] == DBNull.Value ? "" : DateTime.Parse(r["回答納期"].ToString()).ToString("yyyy-MM-dd"), // != "0" ? r["発注番号"].ToString() + "-" + r["受注行番号"].ToString() : "",
                                Departure = Departure,
                                OrderReceived = JyuSu,
                                Shipping = UriRuiSu,
                                ReceiveBalance = JyuSu - UriRuiSu,
                                OrderClass = r["発注区分"].ToString()
                            };
                            Items.Add(item);
                        }
                    }
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        //Items = items;
                        // 明細が見つからない場合
                        if (Items.Count == 0)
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
                        // var inspection = Page.FindByName<ProductInquiryScrollView>("Details");
                        //var scrollView = inspection.FindByName<ScrollView>("ScrollView");
                        //await scrollView.ScrollToAsync(0, 0, false);

                        //// バーコード欄を選択状態に設定WebOrderEntryItemViewModel
                        var detail = Page.FindByName<WebOrderEntryDetailView>("Detail");
                        var janEntry = detail.FindByName<DataGridJanEntry>("JANEntry");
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