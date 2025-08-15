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
    public class SaleInspectionPageViewModel : PageViewModel<SendPage>
    {
        private Color btncolor = Color.FromHex("3399cc"); //ttw
        private Color backcolorc = Color.Red; // 20201112 Color.FromHex("FFC000"); // 20200806
        private Color backgroundColorPN = Color.White; // 20201211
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


        /// <summary>
        ///     得意先コード
        /// </summary>
        private string customerCode;

        /// <summary>
        ///     得意先名
        /// </summary>
        private string customerName;

        /// <summary>
        ///     担当者コード
        /// </summary>
        private string staffCode;

        /// <summary>
        ///     担当者名
        /// </summary>
        private string staffName;

        /// <summary>
        ///     JANコード
        /// </summary>
        private string jan;

        private string janbackup; // added by TTW 20200601
        private string janbak;  // added by TTW 20200601
        /// <summary>
        ///     品番(DC)コード
        /// </summary>
        private string productCode;

        /// <summary>
        ///     棚番
        /// </summary>
        private string locationNumber;

        /// <summary>
        ///     メーカー品番
        /// </summary>
        private string makerCode;

        /// <summary>
        ///     品名
        /// </summary>
        private string productName;

        /// <summary>
        ///     在庫数
        /// </summary>
        private int numberOfStock;

        /// <summary>
        ///     可能数
        /// </summary>
        private int numberOfFree;

        /// <summary>
        ///     発注残数
        /// </summary>
        private int numberOfRemaining;

        private int pressC = 0; // 20200807
        private string orderedDate;
        private int Ccode = 0; // 20220906
        private string Cname = "";
        /// <summary>
        ///     明細一覧
        /// </summary>
        private ObservableCollection<SaleInspectionPageItemViewModel> items;



        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public SaleInspectionPageViewModel()
        {
            Items = new ObservableCollection<SaleInspectionPageItemViewModel>();
        }



        /// <summary>
        ///     ページがアクティブの状態かどうかを取得します。
        /// </summary>
        public bool IsPageActive
        {
            get;
            private set;
        }
        public string OrderedDate
        {
            get => orderedDate;
            set
            {
                orderedDate = value;
                OnPropertyChanged();
            }
        }
        public ICommand RunQuery
        {
            get => new Command(() =>
            {
                FormatWhenMonthAndDay();
            });
        }
        void FormatWhenMonthAndDay()
        {
            var currentYear = DateTime.Now.Year.ToString();
            // 開始について
            if (orderedDate != null)
            {
                // 2文字の時
                if (orderedDate.Length == 2)
                {
                    OrderedDate = currentYear + "/0" + orderedDate.Substring(0, 1) + "/0" + orderedDate.Substring(1);
                }
                // 3文字の時
                if (orderedDate.Length == 3)
                {
                    OrderedDate = currentYear + "/0" + orderedDate.Substring(0, 1) + '/' + orderedDate.Substring(1);
                }
                // 4文字の時
                if (orderedDate.Length == 4)
                {
                    OrderedDate = currentYear + '/' + orderedDate.Substring(0, 2) + '/' + orderedDate.Substring(2);
                }
            }
        }
        /// <summary>
        ///     得意先コードを取得または設定します。
        /// </summary>
        public string CustomerCode
        {
            get => customerCode;
            set
            {
                customerCode = value;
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
        ///     担当者コードを取得または設定します。
        /// </summary>
        public string StaffCode
        {
            get => staffCode;
            set
            {
                staffCode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     担当者名を取得または設定します。
        /// </summary>
        public string StaffName
        {
            get => staffName;
            set
            {
                staffName = value;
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

        /// <summary>
        ///     棚番を取得または設定します。
        /// </summary>
        public string LocationNumber
        {
            get => locationNumber;
            set
            {
                locationNumber = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     メーカー品番(規格)を取得または設定します。
        /// </summary>
        public string MakerCode
        {
            get => makerCode;
            set
            {
                makerCode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     品名を取得または設定します。
        /// </summary>
        public string ProductName
        {
            get => productName;
            set
            {
                productName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     在庫数を取得または設定します。
        /// </summary>
        public int NumberOfStock
        {
            get => numberOfStock;
            set
            {
                numberOfStock = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     可能数を取得または設定します。
        /// </summary>
        public int NumberOfFree
        {
            get => numberOfFree;
            set
            {
                numberOfFree = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     発注残数を取得または設定します。
        /// </summary>
        public int NumberOfRemaining
        {
            get => numberOfRemaining;
            set
            {
                numberOfRemaining = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     バーコードを取得または設定します。
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        ///     明細一覧を取得します。
        /// </summary>
        public ObservableCollection<SaleInspectionPageItemViewModel> Items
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

        public ICommand OrderedDateLabelTappedCommand { get => OnCommonFocusAction(); }
        public ICommand OrderedDateChangedCommand
        {
            get => new Command((p) =>
            {
                // 5文字の時
                if (orderedDate.Length == 5)
                {
                    // 末尾が/でない場合
                    if (orderedDate.Substring(4) != "/")
                    {
                        OrderedDate = orderedDate.Substring(0, 4) + '/' + orderedDate.Substring(4);
                    }
                }
                else if (orderedDate.Length == 8)
                {
                    // 末尾が/でない場合
                    if (orderedDate.Substring(7) != "/")
                    {
                        OrderedDate = orderedDate.Substring(0, 7) + '/' + orderedDate.Substring(7);
                    }
                }
            });
        }
        private ICommand OnCommonFocusAction()
        {
            return new Command((p) =>
            {
                if (p is Entry entry)
                {
                    entry.Focus();
                }
            });
        }

        public ICommand OrderedDateReturnCommand { get => OnCommonFocusAction(); }
        /// <summary>
        ///     確定ボタンがタップされたとき。
        /// </summary>
        public int sendcout = 0;// 20201216
        public ICommand SendTappedCommand
        {
            get => new Command(async (p) =>
            {
                sendcout++; // 20201216
                if (sendcout == 2)
                {
                    var connection = SqlServer.Connect(); // 20201214
                    bool flagPN = connection.CheckPN(productCode, CustomerCode); //20210405
                    if (!string.IsNullOrEmpty(CustomerCode))
                    {
                        BackGroundColorPN = flagPN ? Color.White : Color.Lime;
                        string msg = flagPN ? "ノー検品メーカーです！" : "別梱包です！"; // 20210405
                        var flag = await Page.DisplayAlert("", msg, "YES", "NO");
                        if (flag)
                        {
                            if (await Save())
                            {
                                if (BackColorC != Color.Red) // 20200807
                                {
                                    Device.BeginInvokeOnMainThread(() =>
                                    {
                                        if (string.IsNullOrEmpty(customerCode) || string.IsNullOrEmpty(staffCode))
                                        {
                                            FocusCustomerCD();
                                        }
                                        else
                                        {
                                            ClearAll();
                                            JAN = string.Empty;
                                            FocusJan();
                                        }
                                        pressC = 0;// 20200807

                                    });
                                }
                                else// 20200807
                                {
                                    ClearAllData();
                                    FocusCustomerCD();
                                }
                                BackGroundColorPN = Color.White; // 20201211
                            }
                        }
                    }
                    else
                    {
                        if (await Save())
                        {
                            if (BackColorC != Color.Red) // 20200807
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    if (string.IsNullOrEmpty(customerCode) || string.IsNullOrEmpty(staffCode))
                                    {
                                        FocusCustomerCD();
                                    }
                                    else
                                    {
                                        ClearAll();
                                        JAN = string.Empty;
                                        FocusJan();
                                    }
                                    pressC = 0;// 20200807

                                });
                            }
                            else// 20200807
                            {
                                ClearAllData();
                                FocusCustomerCD();
                            }
                            BackGroundColorPN = Color.White; // 20201211
                        }
                    }
                    sendcout = 0; // 20201216
                }
            });
        }

        /// <summary>
        ///     終了ボタンがタップされたとき。
        /// </summary>
        public ICommand EndTappedCommand
        {
            get => new Command(async () =>
            {
                bool numsold = CheckConditionSold();

                if (String.IsNullOrEmpty(CustomerCode) || String.IsNullOrEmpty(JAN) || numsold == false)// added by TTW 20200424
                {
                    await Page.Navigation.PopModalAsync();
                }
                else
                {
                    bool x = await GetMsg();// added by TTW 20200423
                    if (x == false)
                    { return; }
                    else
                    {
                        if (await Save())
                        {
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                ClearAll();
                                JAN = null;

                                await Page.Navigation.PopModalAsync();
                            });
                        }
                    }
                }
            });
        }
        private async Task<bool> GetMsg() // added by TTW 20200423
        {
            bool msg = false;
            // msg = await Page.DisplayAlert("警告", "表示している画面をクリアしますか？", "OK", "キャンセル");
            msg = await Page.DisplayAlert("確定していません！", "表示している画面をクリアしますか？", "OK", "キャンセル"); // 20200603
            return msg;
        }

        private bool CheckConditionSold() // added by TTW 20200424
        {
            bool numsold = false;
            if (Items.Count > 0)
            {
                foreach (var item in Items)
                {
                    if (item.NumberOfSold > 0)
                    {
                        numsold = true;
                        return numsold;
                    }
                }
            }
            return numsold;
        }
        public ICommand ClearTappedCommand
        {
            get => new Command(async () =>
            {
                bool numsold = CheckConditionSold();
                if (String.IsNullOrEmpty(CustomerCode) || String.IsNullOrEmpty(JAN) || numsold == false)// added by TTW 20200424
                {
                    ClearAllData();
                    FocusCustomerCD();
                }
                else
                {
                    bool x = await GetMsg();// added by TTW 20200423
                    if (x == false)
                    { return; }
                    else
                    {
                        ClearAllData();
                        FocusCustomerCD();
                    }
                }
                BackGroundColorPN = Color.White; // 20201211
            });
        }
        /// <summary>
        ///     得意先コードラベルがタップされたとき。
        /// </summary>
        /// 

        public Color BackColorC
        {
            get => backcolorc;
            set
            {
                if (pressC % 2 == 0)
                    backcolorc = Color.Orange;
                else
                    backcolorc = Color.Red;
                //if (pressC == 1)
                //    backcolorc = Color.Red;
                //else if(pressC == 2)
                //    backcolorc = Color.Orange;
                // else
                // backcolorc = value;
                OnPropertyChanged();
            }
        }
        public Color BackGroundColorPN // 20201211
        {
            get => backgroundColorPN;
            set
            {
                backgroundColorPN = value;
                OnPropertyChanged();
            }
        }
        public ICommand ClearCustomerC
        {
            get => new Command((p) =>
            {
                pressC++;
                BackColorC = backcolorc;
            });
        }
        public ICommand CustomerLabelTappedCommand
        {
            get => new Command(async (p) =>
            {
                if (p is Entry entry)
                {
                    //20200713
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
                                string code = string.Format("A{0}A", result.Text);
                                if (code.Contains("A"))
                                {
                                    code = code.Replace("A", String.Empty);
                                    if (code.Length < 10)
                                    {
                                        int CDCode = int.Parse(code.ToString());
                                        if (CDCode > 0010001 && CDCode < 0019999)
                                        {
                                            CustomerCode = code;
                                            barcodeInputType = BarcodeInputType.Unknown; // 20200814
                                        }
                                        else
                                            await Page.DisplayAlert("CD", "ドラスタの得意先でないです！", "Ok");
                                    }
                                }
                            }
                            else if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                            {
                                // 0をパディング(先頭0対策)
                                JAN = result.Text.PadLeft(13, '0');
                                await OnBarcodeChanged(BarcodeInputType.Camera);
                            }

                            // バーコード変更イベント
                            //await OnBarcodeChanged(BarcodeInputType.Camera);
                        });
                    };
                }
            });
        }


        /// <summary>
        ///     得意先コードが変更されたとき。
        /// </summary>
        public ICommand CustomerCodeChangedCommand
        {
            get => new Command(async (p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(CustomerCode))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            int CDCode = int.Parse(CustomerCode.ToString());
                            if (CustomerCode.Length == 7)
                            {                               
                                if (CDCode > 0010001 && CDCode < 0019999)
                                {
                                    var customer = connection.SearchCustomer(CustomerCode);
                                    if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                                    {
                                        CustomerName = customer["略名"].ToString();
                                        StaffCode = customer["担当者コード"].ToString();
                                        if (JAN == null || JAN == "")
                                            FocusJan();
                                        else
                                            await OnBarcodeChanged(BarcodeInputType.Unknown);
                                        return;
                                    }
                                }
                                else
                                    await Page.DisplayAlert("", "ドラスタの得意先でないです！", "Ok");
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

        public Color BtnColor
        {
            get => btncolor;
            set
            {
                // 引数は使わない
                BtnColor = customerCode != null ? Color.FromHex("#FFC000") : Color.FromHex("#3399cc");
                OnPropertyChanged();
            }
        }


        /// <summary>
        ///     得意先コードの入力終了時。
        /// </summary>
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

        /// <summary>
        ///     担当者コードラベルがタップされたとき。
        /// </summary>
        public ICommand StaffCodeLabelTappedCommand
        {
            get => new Command((p) =>
            {
                if (p is Entry entry)
                {
                    entry.Focus();
                }
            });
        }

        /// <summary>
        ///     担当者コードが変更されたとき。
        /// </summary>
        public ICommand StaffCodeChangedCommand
        {
            get => new Command((p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(StaffCode))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            var staff = connection.SearchStaff(StaffCode);
                            if (staff != null)
                            {
                                StaffName = staff["担当者名"].ToString();
                                return;
                            }
                        }
                    }
                }
                finally
                {
                }
                StaffName = string.Empty;
            });
        }

        /// <summary>
        ///     担当者コードの入力終了時。
        /// </summary>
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

        /// <summary>
        ///     JANコードラベルがタップされたとき。
        /// </summary>
        public ICommand JanCodeLabelTappedCommand
        {
            get => new Command(async (p) =>
            {
                await Task.Delay(2000); // 20200716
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
                            string code = string.Format("A{0}A", result.Text);
                            if (code.Contains("A"))
                            {
                                code = code.Replace("A", String.Empty);
                                if (code.Length < 10)
                                    CustomerCode = code;
                                else
                                {
                                    ProductCode = code;
                                    await OnBarcodeChanged(BarcodeInputType.Camera);
                                }// 20200911
                                barcodeInputType = BarcodeInputType.Unknown; // 20200814
                            }
                        }
                        if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            // 0をパディング(先頭0対策)

                            JAN = result.Text.PadLeft(13, '0');
                            if (janbak == null) // added by TTW 20200724
                                janbak = JAN;
                            bool j = IsAllLetters(JAN);
                            if (j == true)
                            {
                                if (JAN.Length == 13 || JAN.Length == 6 || JAN.Length == 7)//20200710
                                {
                                    await OnBarcodeChanged(BarcodeInputType.Camera);
                                }
                            }
                            else
                            {
                                JAN = null;
                                janbak = null;
                                return;
                            }
                        }
                       
                    });
                };
            });
        }

        public static bool IsAllLetters(string s)//20200710
        {
            foreach (char c in s)
            {
                if (Char.IsLetter(c))
                    return false;
            }
            return true;
        }
        /// <summary>
        ///     JANコードが変更されたとき。
        /// </summary>
        public ICommand JanCodeChangedCommand
        {
            get => new Command(async p =>
            {
                if (Items.Count > 0)
                {
                    await Task.Delay(2000); // 20200716
                }

                // ハードウェア入力の場合は処理をしない
                if (barcodeInputType == BarcodeInputType.Hardware
                 || barcodeInputType == BarcodeInputType.Camera)
                {
                    return;
                }

                // コードが入力されていない場合はクリア
                if (string.IsNullOrEmpty(JAN))
                {
                    ClearResult();
                    return;
                }
                bool j = IsAllLetters(JAN); // 20200710
                if (j == true)
                {
                    if (Items.Count == 0) // 20200723
                    {
                        if (JAN.Length == 13 || JAN.Length == 6 || JAN.Length == 7)// 20200710                                                                                   // コードは最低限13桁必要
                        {
                            if (JAN.Length < 13)
                            {
                                scannedJan = string.Empty;
                                return;
                            }

                            if (janbak == null) // added by TTW 20200724
                                janbak = JAN;
                            //else if (janbak == JAN)
                            //    janbackup = janbak;
                            //else
                            //    janbackup = JAN;
                            //  await Page.DisplayAlert("Testing1", JAN, "Ok"); // 20200721
                            await OnBarcodeChanged(BarcodeInputType.Keyboard);
                        }
                    }
                }
                else
                    return;
            });
        }

        /// <summary>
        ///     JANコードの入力が完了したとき。
        /// </summary>
        public ICommand JanCodeReturnCommand
        {
            get => JanCodeChangedCommand;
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

        public event PropertyChangedEventHandler PropertyChanged;

        public string BarcodeData { get; set; }

        /// <summary>
        ///     初期化処理を実行します。
        /// </summary>
        private void Initialize()
        {
            // スキャナを初期化
            scanner = DependencyService.Get<IScannerService>();

            // 物理スキャンイベントをハンドリング
            //  MessagingCenter.Subscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned", OnScanned);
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
            if (String.IsNullOrEmpty(OrderedDate))
            {
                OrderedDate = string.Format("{0:yyyy/MM/dd}", DateTime.Now.AddDays(-1));
            }
            FocusCustomerCD(); // 20200317 TTW
        }

        /// <summary>
        ///     終了処理を実行します。
        /// </summary>
        private void Terminate()
        {
            // 物理スキャナイベントを開放
            //MessagingCenter.Unsubscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned");
            MessagingCenter.Unsubscribe<App, string>(this, "barcode");
            // 物理キーのクリア処理を開放
            MessagingCenter.Unsubscribe<Page>(Page, "KeyDown");

            // バッテリーの監視を開放
            Battery.BatteryInfoChanged -= OnBatteryInfoChanged;
        }

        private async void OnScanned(string code)
        {
            FormatWhenMonthAndDay();
            bool res = IsAllLetters(code);
            if ((code.Length == 6 || code.Length == 7) && res==true)
            {
                int Cdcode = int.Parse(code.ToString());
                if (Cdcode >= 0010001 && Cdcode <= 0019999)
                {
                    CustomerCode = code;
                    if (JAN != null)
                        await OnBarcodeChanged(BarcodeInputType.Hardware);
                }
                else
                    await Page.DisplayAlert("", "ドラスタの得意先でないです！", "Ok");
            }
            else if (code.Length == 11 && res == true) // 20201221
            {
                ProductCode = code;
                await OnBarcodeChanged(BarcodeInputType.Hardware);
            }
            else
            {
                string j = code.PadLeft(13, '0');
                if (j.Length == 13 && res == true)//20200710
                {
                    JAN = j;
                    scannedJan = JAN;
                    if (janbak == null) // added by TTW 20200724
                        janbak = JAN;
                    await OnBarcodeChanged(BarcodeInputType.Hardware);
                }
                else if(string.IsNullOrEmpty(JAN))
                    await Page.DisplayAlert("JAN", "JAN is Null or Emply", "OK");
                //JAN = null;//20200710
            }
        }
        /// <summary>
        ///     JANコード入力欄にフォーカスを設定する。
        /// </summary>
        /// <returns></returns>
        private async void FocusJan()
        {
            await Task.Delay(100);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<SaleInspectionDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridJanEntry>("JanEntry");
                entry.Focus();
            });
        }

        private async void FocusCustomerCD() // ttw
        {
            await Task.Delay(100);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<SaleInspectionDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridEntry>("CustomerCodeEntry");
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
            await Task.Delay(2000); // 20200716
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
            //JAN = e.Code.PadLeft(13, '0');
            //string jancode = "";
            if (e.Code.Length == 6) // 20200713
            {
                CustomerCode = e.Code;
            }
            else
            {
                JAN = e.Code.PadLeft(13, '0');
                //bool resultj = jancode.Any(x => !char.IsLetter(x));
                //await Page.DisplayAlert("JAN check", jancode, "ok");

                if (JAN.Length == 13)//20200710
                {
                    // JAN = jancode;
                    scannedJan = JAN;
                    if (janbak == null) // added by TTW 20200724
                        janbak = JAN;
                    //else if (janbak == JAN)
                    //    janbackup = janbak;
                    //else
                    //    janbackup = JAN;
                    // バーコード処理
                    //  await Page.DisplayAlert("Testing", JAN, "Ok"); // 20200721
                    await OnBarcodeChanged(BarcodeInputType.Hardware);
                }
                else
                    JAN = null;//20200710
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
                JAN = null;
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
        private async Task OnBarcodeChangedold(BarcodeInputType inputType)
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
            //if (string.IsNullOrEmpty(JAN)) // testing
            //{
            //   await Page.DisplayAlert("JAN", "JAN is Null or Emply", "OK");
            //   return;
            //}
            //if (string.IsNullOrEmpty(ProductCode)) // testing
            //{
            //   await Page.DisplayAlert("ProductCode", "ProductCode is Null or Emply", "OK");
            //   return;
            //}
            try
            {
                if (JAN != janbak && Items.Count != 0 && CustomerCode != null)
                {
                    await Page.DisplayAlert("警告", "確定していません！", "戻る");
                    JAN = janbak;
                    return;
                }               
                else if (JAN != janbak && CustomerCode == null)
                {
                    // 現在の情報を保存
                    if (!await Save())
                    {
                        return;
                    }
                }
                else if (janbak != null && inputType != BarcodeInputType.Unknown) // 20200814
                {
                    if (Items.Count != 0 && CustomerCode != null)
                    {
                        Items[0].NumberOfSold += 1;
                        return;
                    }
                }
                //
                // バーコード以外のデータを消去
                Device.BeginInvokeOnMainThread(() =>
                {
                    ClearResult();
                });

                using (var connection = SqlServer.Connect())
                {
                    // JANコードおよび商品コードによる商品検索

                    var row = connection.SearchProduct(JAN);

                    if (row == null)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await Page.DisplayAlert("検索", "JANコードまたは商品コードが見つかりませんでした。", "OK");
                            janbak = null; // 20200723
                        });
                        return;
                    }
                    var productCode = row["商品コード"].ToString();
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        MakerCode = row["規格"].ToString();
                        ProductCode = row["商品コード"].ToString();
                        ProductName = row["商品名"].ToString();
                        LocationNumber = row["棚番"].ToString();
                        NumberOfStock = (int)decimal.Parse(row["現在在庫数"].ToString());
                        NumberOfFree = NumberOfStock - (int)decimal.Parse(row["受注残数"].ToString());
                        NumberOfRemaining = (int)decimal.Parse(row["発注残数"].ToString());
                        Barcode = row["バーコード"].ToString();
                    });

                    var rows = connection.SearchSaleInspectionData(productCode, CustomerCode, StaffCode, OrderedDate);
                    var items = new ObservableCollection<SaleInspectionPageItemViewModel>();
                    //items.Clear();
                    var customerMatchedIndex = 0;
                    Decimal UriRuiSu = 0;
                    Decimal SirRuiSu = 0;
                    Decimal Su = 0;
                    Decimal HatSu = 0;
                    Decimal SirKei = 0;
                    string sign = "";

                    foreach (var r in rows)
                    {
                        UriRuiSu = r["売上累計数"] == null ? 0 : Convert.ToDecimal(r["売上累計数"].ToString());
                        SirRuiSu = r["仕入累計数"] == null ? 0 : Convert.ToDecimal(r["仕入累計数"].ToString());
                        Su = r["数量"] == null ? 0 : Convert.ToDecimal(r["数量"].ToString());
                        HatSu = r["発注数"] == null ? 0 : Convert.ToDecimal(r["発注数"].ToString());
                        SirKei = r["仕入合計"] == null ? 0 : Convert.ToDecimal(r["仕入合計"].ToString());
                        bool read = false;
                        if (UriRuiSu > 0 & Su == 0)
                        {
                            sign = "×";
                        }
                        if (HatSu > 0 & SirRuiSu == 0)
                        {
                            sign = "＊";
                        }
                        else
                        {
                            if (HatSu > 0 & HatSu > SirRuiSu)
                            {
                                sign = "▲";
                            }
                            else
                            {
                                if (HatSu > 0 & HatSu == SirRuiSu & !(SirRuiSu - SirKei).Equals(0))
                                {
                                    sign = "×";
                                }
                                else
                                {
                                    if (HatSu > 0 & HatSu == SirRuiSu)
                                    {
                                        sign = "◎";
                                    }
                                    else
                                    {
                                        sign = " ";
                                    }
                                }
                            }
                        }
                        if (String.IsNullOrWhiteSpace(CustomerCode))
                        {
                            read = true;
                        }

                        // モデルを生成
                        var item = new SaleInspectionPageItemViewModel(this)
                        {
                            ReceiveOrderNo = (int)decimal.Parse(r["受注番号"].ToString()),
                            ReceiveOrderLineNo = (int)decimal.Parse(r["受注行番号"].ToString()),
                            PurchaseOrderNo = (int)decimal.Parse(r["発注番号"].ToString()),
                            PurchaseOrderLineNo = (int)decimal.Parse(r["発注行番号"].ToString()),
                            OperatorCode = r["担当者コード"].ToString(),
                            OperatorName = r["担当者名"].ToString(),
                            CustomerCode = r["得意先コード"].ToString(),
                            CustomerName = r["得名"].ToString(),
                            PurchaseName = r["仕名"].ToString(),
                            NumberOfOrderRemaining = (int)decimal.Parse(r["発注残数"].ToString()),
                            NumberOfReceived = (int)decimal.Parse(r["受注数"].ToString()),
                            NumberOfInspection = (int)decimal.Parse(r["検数"].ToString()),
                            NumberOfPurchase = (int)decimal.Parse(r["仕数"].ToString()),
                            NumberOfRemaining = (int)decimal.Parse(r["受残"].ToString()),
                            SalesTypeCode = int.Parse(r["売上区分コード"].ToString()),
                            NumberOfSold = (int)decimal.Parse(r["売数"].ToString()),
                            NumberOfCheckedSold = (int)decimal.Parse(r["売数"].ToString()), // added by TTW 20200408
                            CheckJan = r["CheckJAN"].ToString().Split('.')[0].Trim(),//.Length == 13 ?   r["CheckJAN"].ToString().Substring(0,4) : r["CheckJAN"].ToString().Substring(0, 3), // 20210520
                            Standard = r["規格"].ToString(), // 20210520
                            Sign = sign,
                            IsReadOnly = read,

                        };
                        if (item.SalesTypeCode == 4)
                            item.StaffStr = "直送です！";
                        else
                            item.StaffStr = "";
                        item.IsChecked = item.NumberOfSold > 0 ? false : true; // added by TTW 20200408
                        // 発注有無区分が0以外のときのみ発注番号を表示する 
                        var hasPurchaseOrder = int.Parse(r["発注有無区分"].ToString());
                        if (hasPurchaseOrder == 0)
                        {
                            item.PurchaseOrderNo = null;
                            item.PurchaseOrderLineNo = null;
                        }
                        if (item.NumberOfPurchase < item.NumberOfRemaining && hasPurchaseOrder != 0) // 20200713
                        {
                            item.PurchaseBackgroundColor = Color.Red;
                        }
                        //if (item.NumberOfRemaining == item.NumberOfSold)
                        //{
                        //    await TextToSpeech.SpeakAsync("検品OKです");  // 20200430
                        //}

                        // 背景色を選択
                        item.ChoiceBackgroundColor();

                        // アイテム背景色が赤の場合は登録しない
                        if (item.BackgroundColor != SaleInspectionPageItemViewModel.differentCustomColor)
                        {
                            // コレクションに追加
                            if (item.CustomerCode == CustomerCode)
                            {
                                // 指定された得意先コードと同じときは、先頭から順に挿入
                                items.Insert(customerMatchedIndex++, item);
                            }
                            else
                            {
                                // 末尾に追加
                                items.Add(item);
                            }
                        }
                    }

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        // 明細一覧を更新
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


                            // 1行目がブルーの時のみ売数に1を初期表示
                            if (Items[0].IsEqualsCustomer & Items[0].NumberOfSold == 0)
                            {
                                Items[0].NumberOfSold += 1;
                            }
                        }

                        // 明細トップへスクロール
                        var inspection = Page.FindByName<SaleInspectionScrollView>("Details");
                        var scrollView = inspection.FindByName<ScrollView>("ScrollView");
                        await scrollView.ScrollToAsync(0, 0, false);

                        // バーコード欄を選択状態に設定
                        var detail = Page.FindByName<SaleInspectionDetailView>("Detail");
                        var janEntry = detail.FindByName<DataGridJanEntry>("JanEntry");
                        if (!string.IsNullOrEmpty(janEntry.Text))
                        {
                            janEntry.CursorPosition = 0;
                            janEntry.SelectionLength = janEntry.Text.Length;
                        }

                        // フォーカスを逃がしてキーボードを隠す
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

        private async Task OnBarcodeChanged(BarcodeInputType inputType)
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
                //20200601
                if (JAN != null && items.Count != 0) //20210521
                {
                    janbak = janbak == null || janbak == "" ? JAN : janbak;
                    foreach (var i in items)
                    {
                        i.IsReadOnly = false;
                    }
                  //  return;
                }

                if (JAN != janbak && Items.Count != 0 && CustomerCode != null)
                {
                    await Page.DisplayAlert("警告", "確定していません！", "戻る");
                    JAN = janbak;
                    return;
                }
               
                else if (JAN != janbak && CustomerCode == null)
                {
                    // 現在の情報を保存
                    if (!await Save())
                    {
                        return;
                    }
                }
                else if (janbak != null && inputType != BarcodeInputType.Unknown) // 20200814
                {
                    if (Items.Count != 0 && CustomerCode != null)
                    {
                        using (var connection = SqlServer.Connect())//20220905
                        {
                            var res = connection.CheckData(JAN);
                            if (res != null)
                            {
                                Ccode = int.Parse(res["商分類Ｃコード"].ToString()); // 20220906
                                Cname = res["商分類Ｃ名"].ToString();
                                await MessagePopupPage.PushPopupAsync(Page.Navigation, res["商分類Ｃ名"].ToString());
                            }
                            Items[0].NumberOfSold += 1;
                        }
                        return;
                    }
                }
                //
                // バーコード以外のデータを消去
                Device.BeginInvokeOnMainThread(() =>
                {
                    ClearResult();
                });

                using (var connection = SqlServer.Connect())
                {
                    // JANコードおよび商品コードによる商品検索

                    //var row = connection.SearchProduct(JAN);
                    DataRow row = null;
                    if (!String.IsNullOrEmpty(JAN))
                    { row = connection.SearchProduct(JAN); }
                    else if (!string.IsNullOrEmpty(ProductCode))
                        row = connection.SearchJAN(ProductCode);

                    if (row == null)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await Page.DisplayAlert("検索", "JANコードまたは商品コードが見つかりませんでした。", "OK");
                            janbak = null; // 20200723
                        });
                        return;
                    }
                    var productCode = row["商品コード"].ToString();
                    JAN = row["バーコード"].ToString().Trim();// 20210521
                    Barcode = row["バーコード"].ToString();// 20210521
                    if (JAN == null || JAN == "")// 20210521
                    {
                        JAN = connection.GetJANCode(ProductCode);
                        Barcode = JAN;
                    }
                    Device.BeginInvokeOnMainThread(() =>
                    {
                       // JAN = row["バーコード"].ToString().Trim();
                        MakerCode = row["規格"].ToString();
                        ProductCode = row["商品コード"].ToString();
                        ProductName = row["商品名"].ToString();
                        LocationNumber = row["棚番"].ToString();
                        NumberOfStock = (int)decimal.Parse(row["現在在庫数"].ToString());
                        NumberOfFree = NumberOfStock - (int)decimal.Parse(row["受注残数"].ToString());
                        NumberOfRemaining = (int)decimal.Parse(row["発注残数"].ToString());
                        //Barcode = row["バーコード"].ToString();
                    });

                    var rows = connection.SearchSaleInspectionData(productCode, CustomerCode, StaffCode, OrderedDate);
                    var items = new ObservableCollection<SaleInspectionPageItemViewModel>();
                    //items.Clear();
                    var customerMatchedIndex = 0;
                    Decimal UriRuiSu = 0;
                    Decimal SirRuiSu = 0;
                    Decimal Su = 0;
                    Decimal HatSu = 0;
                    Decimal SirKei = 0;
                    string sign = "";

                    foreach (var r in rows)
                    {
                        UriRuiSu = r["売上累計数"] == null ? 0 : Convert.ToDecimal(r["売上累計数"].ToString());
                        SirRuiSu = r["仕入累計数"] == null ? 0 : Convert.ToDecimal(r["仕入累計数"].ToString());
                        Su = r["数量"] == null ? 0 : Convert.ToDecimal(r["数量"].ToString());
                        HatSu = r["発注数"] == null ? 0 : Convert.ToDecimal(r["発注数"].ToString());
                        SirKei = r["仕入合計"] == null ? 0 : Convert.ToDecimal(r["仕入合計"].ToString());
                        bool read = false;
                        if (UriRuiSu > 0 & Su == 0)
                        {
                            sign = "×";
                        }
                        if (HatSu > 0 & SirRuiSu == 0)
                        {
                            sign = "＊";
                        }
                        else
                        {
                            if (HatSu > 0 & HatSu > SirRuiSu)
                            {
                                sign = "▲";
                            }
                            else
                            {
                                if (HatSu > 0 & HatSu == SirRuiSu & !(SirRuiSu - SirKei).Equals(0))
                                {
                                    sign = "×";
                                }
                                else
                                {
                                    if (HatSu > 0 & HatSu == SirRuiSu)
                                    {
                                        sign = "◎";
                                    }
                                    else
                                    {
                                        sign = " ";
                                    }
                                }
                            }
                        }
                        if (String.IsNullOrWhiteSpace(CustomerCode))
                        {
                            read = true;
                        }

                        // モデルを生成
                        var item = new SaleInspectionPageItemViewModel(this)
                        {
                            ReceiveOrderNo = (int)decimal.Parse(r["受注番号"].ToString()),
                            ReceiveOrderLineNo = (int)decimal.Parse(r["受注行番号"].ToString()),
                            PurchaseOrderNo = (int)decimal.Parse(r["発注番号"].ToString()),
                            PurchaseOrderLineNo = (int)decimal.Parse(r["発注行番号"].ToString()),
                            OperatorCode = r["担当者コード"].ToString(),
                            OperatorName = r["担当者名"].ToString(),
                            CustomerCode = r["得意先コード"].ToString(),
                            CustomerName = r["得名"].ToString(),
                            PurchaseName = r["仕名"].ToString(),
                            NumberOfOrderRemaining = (int)decimal.Parse(r["発注残数"].ToString()),
                            NumberOfReceived = (int)decimal.Parse(r["受注数"].ToString()),
                            NumberOfInspection = (int)decimal.Parse(r["検数"].ToString()),
                            NumberOfPurchase = (int)decimal.Parse(r["仕数"].ToString()),
                            NumberOfRemaining = (int)decimal.Parse(r["受残"].ToString()),
                            SalesTypeCode = int.Parse(r["売上区分コード"].ToString()),
                            NumberOfSold = (int)decimal.Parse(r["売数"].ToString()),
                            NumberOfCheckedSold = (int)decimal.Parse(r["売数"].ToString()), // added by TTW 20200408
                            CheckJan = r["CheckJAN"].ToString().Split('.')[0].Trim(),//.Length == 13 ?   r["CheckJAN"].ToString().Substring(0,4) : r["CheckJAN"].ToString().Substring(0, 3), // 20210520
                            Standard = r["規格"].ToString(), // 20210520
                            Sign = sign,
                            IsReadOnly = read,

                        };
                        if (item.SalesTypeCode == 4)
                            item.StaffStr = "直送です！";
                        else
                            item.StaffStr = "";
                        item.IsChecked = item.NumberOfSold > 0 ? false : true; // added by TTW 20200408
                        // 発注有無区分が0以外のときのみ発注番号を表示する 
                        var hasPurchaseOrder = int.Parse(r["発注有無区分"].ToString());
                        if (hasPurchaseOrder == 0)
                        {
                            item.PurchaseOrderNo = null;
                            item.PurchaseOrderLineNo = null;
                        }
                        if (item.NumberOfPurchase < item.NumberOfRemaining && hasPurchaseOrder != 0) // 20200713
                        {
                            item.PurchaseBackgroundColor = Color.Red;
                        }
                        //if (item.NumberOfRemaining == item.NumberOfSold)
                        //{
                        //    await TextToSpeech.SpeakAsync("検品OKです");  // 20200430
                        //}

                        // 背景色を選択
                        item.ChoiceBackgroundColor();

                        // アイテム背景色が赤の場合は登録しない
                        if (item.BackgroundColor != SaleInspectionPageItemViewModel.differentCustomColor)
                        {
                            // コレクションに追加
                            if (item.CustomerCode == CustomerCode)
                            {
                                // 指定された得意先コードと同じときは、先頭から順に挿入
                                items.Insert(customerMatchedIndex++, item);
                            }
                            else
                            {
                                // 末尾に追加
                                items.Add(item);
                            }
                        }
                    }
                    bool flagPN = connection.CheckPN(productCode, CustomerCode);// 20210405 
                    if (!string.IsNullOrEmpty(CustomerCode))
                    {
                        BackGroundColorPN = flagPN ? Color.White : Color.Lime;
                       // string msg = flagPN ? "ノー検品メーカーです！" : "以外です！";
                       //await Page.DisplayAlert("", msg, "Ok");
                    }
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        // 明細一覧を更新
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

                            // 1行目がブルーの時のみ売数に1を初期表示
                            if (Items[0].IsEqualsCustomer & Items[0].NumberOfSold == 0)
                            {
                                var res = connection.CheckData(JAN);
                                if (res != null)
                                {
                                    Ccode = int.Parse(res["商分類Ｃコード"].ToString()); // 20220906
                                    Cname = res["商分類Ｃ名"].ToString();
                                    await MessagePopupPage.PushPopupAsync(Page.Navigation, res["商分類Ｃ名"].ToString());
                                }
                                Items[0].NumberOfSold += 1;
                            }
                        }

                        // 明細トップへスクロール
                        var inspection = Page.FindByName<SaleInspectionScrollView>("Details");
                        var scrollView = inspection.FindByName<ScrollView>("ScrollView");
                        await scrollView.ScrollToAsync(0, 0, false);

                        // バーコード欄を選択状態に設定
                        var detail = Page.FindByName<SaleInspectionDetailView>("Detail");
                        var janEntry = detail.FindByName<DataGridJanEntry>("JanEntry");
                        if (!string.IsNullOrEmpty(janEntry.Text))
                        {
                            janEntry.CursorPosition = 0;
                            janEntry.SelectionLength = janEntry.Text.Length;
                        }

                        // フォーカスを逃がしてキーボードを隠す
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


        /// <summary>
        ///     現在の情報を保存
        /// </summary>
        private async Task<bool> Save()
        {
            try
            {
                if (Items.Count == 0)
                {
                    return true;
                }
                // 受注残と売数の差違を検出
                foreach (var item in Items)
                {
                    // 売数が入力されている時のみ
                    if (item.NumberOfSold > 0)
                    {
                        // 差違をチェック
                        if (item.NumberOfRemaining != item.NumberOfSold)
                        {
                            var result = await Page.DisplayAlert("警告", "受注残と差異がありますが間違ってませんか？", "OK", "キャンセル");
                            //var result = await Page.DisplayAlert("確定していません！", "表示している画面をクリアしますか？", "OK", "キャンセル");
                            if (result == false)
                            {
                                sendcout = 0;//20201216
                                return false;
                            }
                            // 警告は一度のみ
                            break;
                        }
                    }
                }

                using (var connection = SqlServer.Connect())
                {
                    try
                    {
                        connection.BeginTransaction();

                        foreach (var item in Items)
                        {
                            if (Ccode != 0)
                            {
                                if (item.NumberOfSold % Ccode != 0) // 20220906
                                {
                                    await MessagePopupPage.PushPopupAsync(Page.Navigation, Cname);
                                    return false;
                                }
                            }

                            if (item.NumberOfSold > 0 && String.IsNullOrEmpty(CustomerCode)) // 20201026
                            {
                                if (!connection.SDSalesInspectionSave(this, item))
                                {
                                    throw new Exception("データの保存に失敗しました。");
                                }
                            }
                            else if (item.NumberOfSold >= 0 && !String.IsNullOrEmpty(CustomerCode)) // 20201026
                            {
                                if (!connection.SDSalesInspectionSave(this, item))
                                {
                                    throw new Exception("データの保存に失敗しました。");
                                }
                            }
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
        ///     すべての入力項目をリセットします。
        /// </summary>
        private void ClearAll() // ttw
        {
            janbak = null; // 20200723
            janbackup = null;// 20200723 
            ClearResult();
        }

        private void ClearAllData()
        {
            CustomerCode = string.Empty;
            CustomerName = string.Empty;
            StaffCode = string.Empty;
            StaffName = string.Empty;
            JAN = null;
            janbak = null; // 20200723
            janbackup = null;// 20200723           
            ClearResult();
        }
        /// <summary>
        ///     すべての検索結果をリセットします。
        /// </summary>
        private void ClearResult()
        {
            MakerCode = string.Empty;
            ProductCode = string.Empty;
            ProductName = string.Empty;
            LocationNumber = string.Empty;
            NumberOfStock = 0;
            NumberOfFree = 0;
            NumberOfRemaining = 0;
            Barcode = null;
            sendcout = 0; // 20201216
            Items?.Clear(); // 明細一覧
        }
    }
}
