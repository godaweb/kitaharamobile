using GoDaMobile.Barcode;
using GoDaMobile.Controls;
using GoDaMobile.Data;
using GoDaMobile.Data.Sql.Server;
using GoDaMobile.Pages;
using GoDaMobile.Services;
using GoDaMobile.Settings;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace GoDaMobile.ViewModel
{
    public class WhereConditionsSN
    {
        public WhereConditionsSN(EditShelfNumberPageViewModel source)
        {
            OrderedDate = source.OrderedDate;
            SellingDate = source.SellingDate;
            CustomerCode = source.CustomerCode;
            LocationNumber = source.LocationNumber;
            JAN = source.JAN;
            ProductCode = source.ProductCode;
            MakerCode = source.MakerCode;
            GenuineCode = source.GenuineCode;
            ProductName = source.ProductName;
            DisplayNoCode = source.DisplayNoCode; // 20200428  TTW
            DisplayCode = source.DisplayCode;
            StaffCode = source.StaffCode;
        }

        public WhereConditionsSN(string today)
        {
            OrderedDate = today;
        }

        public string OrderedDate { get; set; }
        public string SellingDate { get; set; }
        public string CustomerCode { get; set; }
        public string LocationNumber { get; set; }
        public string JAN { get; set; }
        public string MakerCode { get; set; }
        public string ProductCode { get; set; }
        public string GenuineCode { get; set; }
        public string ProductName { get; set; }
        public string DisplayNoCode { get; set; }
        public string AnswerName { get; set; }
        public string DisplayCode { get; set; }
        public string StaffCode { get; set; }
        public string SaleCodeLabel { get; set; } // 20220510

    }

    public class EditShelfNumberPageViewModel : PageViewModel<ShelfNumerSaleInspectionPage>
    {
        private int pushRegisterCount = 0;

        /// <summary>
        ///     スキャナサービス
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
        private bool aviodBarcodeChanging = false;
        private bool runningQuery = false;


        /// <summary>
        ///     Tドラスタ指示書データ連番
        /// </summary>
        private string rowId;

        /// <summary>
        ///     受注日
        /// </summary>
        private string orderedDate;

        /// <summary>
        ///     売上日
        /// </summary>
        private string sellingDate;

        /// <summary>
        ///     得意先コード
        /// </summary>
        private string customerCode;
        private string cdBackup; // 20201006
        /// <summary>
        ///     得意先名
        /// </summary>
        private string customerName;

        /// <summary>
        ///     棚番
        /// </summary>
        private string locationNumber;

        /// <summary>
        ///     次の棚番
        /// </summary>
        private string nextLocationNumber;

        private string nextProductName; // 20201103
        /// <summary>
        ///     棚番名
        /// </summary>
        private string locationName;

        /// <summary>
        ///     JANコード
        /// </summary>
        private string jan;
        private string janBackup;

        /// <summary>
        ///     品番(DC)コード
        /// </summary>
        private string productCode;
        private string dcBackup; // 20200911
        /// <summary>
        ///     メーカーコード
        /// </summary>
        private string makerCode;

        /// <summary>
        ///     メーカー品番
        /// </summary>
        private string genuineCode;

        /// <summary>
        ///     品名
        /// </summary>
        private string productName;

        /// <summary>
        ///     品名
        /// </summary>
        private string orderedId;

        private string displaynocode;

        private string processnumbak = ""; // 20201211
        private string ProcessNumber; // 20201211

        private string answername;

        private string displaycode;
        private string staffcode;
        private string salecodelabel; // 20220510

        private int Ccode = 0;
        private string Cname = "";

        /// <summary>
        /// 特定の背景色
        /// </summary>
        private Color backgroundColor = Color.White;
        private Color itemBackGroundColorName = Color.White; // added by TTW 20200219
        private Color itemBackGroundColorFar = Color.White;
        private Color itemBackGroundColor = Color.White;
        private Color backgroundcolorA = Color.Pink; // 20201022 TTW
        public Color backgroundColor2Day = Color.Orange; // 20201028_1 TTW
        public Color backcolorforProcessNumber = Color.White; //20201210
        public Color backgroundColorInspe = Color.Pink; //20220315
        public Color backgroundColorDollar = Color.Pink; // 20220317
      
        public EditShelfNumberPageViewModel parent;

        public Color BackgroundColor
        {
            get => backgroundColor;
            set
            {
                backgroundColor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 特定の枠線色
        /// </summary>
        private Color itemFrameColor = Color.White;

        public Color ItemFrameColor
        {
            get => itemFrameColor;
            set
            {
                itemFrameColor = value;
                OnPropertyChanged();
            }
        }
        private Color shippingItemFrameColor = Color.White;
        public Color ShippingItemFrameColor
        {
            get => shippingItemFrameColor;
            set
            {
                shippingItemFrameColor = value;
                OnPropertyChanged();
            }
        }

        // added by TTW 20200219
        private bool _checkedData;
        public bool CheckedData
        {
            get => _checkedData;
            set
            {
                _checkedData = value;
                OnCheckedChangedData();
                OnPropertyChanged();
            }
        }
        //added by TTW 20200219
        protected virtual void OnCheckedChangedData()
        {
            ItemBackGroundColorName = CheckedData ? Color.FromHex("#FFB4AB") : backcolorforProcessNumber; //20201210
        }
        //added by TTW 20200219
        public Color ItemBackGroundColor
        {
            get => itemBackGroundColor;
            set
            {
                // 引数は使わない
                itemBackGroundColor = itemBackGroundColorName == Color.White ? itemBackGroundColorFar : CheckedData ? Color.FromHex("#FFB4AB") : backcolorforProcessNumber; // itemBackGroundColorName; 20201211
                OnPropertyChanged();
            }
        }
        //added by TTW 20200219
        public Color ItemBackGroundColorName
        {
            set
            {
                itemBackGroundColorName = value;
                ItemBackGroundColor = value;
                OnPropertyChanged();
            }
        }
        //20201210
        public Color backColorForProcessNumber
        {
            get => backcolorforProcessNumber;
            set
            {
                backcolorforProcessNumber = value;
                OnPropertyChanged();
            }
        }
        //
        /// <summary>
        ///     明細一覧
        /// </summary>
        private ObservableCollection<EditShelfNumberItemViewModel> items = new ObservableCollection<EditShelfNumberItemViewModel>();
        private ObservableCollection<EditShelfNumberRowItemViewModel> Rowitems = new ObservableCollection<EditShelfNumberRowItemViewModel>();

        /// <summary>
        ///     べージ
        /// </summary>
        private int currentRow = 0;
        private int rowQty = 0;
        private string pageCurrentByOverAll;

        private DataRow rowCache;

        private WhereConditionsSN whereCache;

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public EditShelfNumberPageViewModel()
        {
            InitializeStatus();
        }

        public Color ButtonColor
        {
            get => MainPage.DataInspection ? Color.Pink : Color.FromHex("#FFC000");
        }

        public String PageTitle
        {
            get => MainPage.DataInspection ? "ドラスタ一括入荷確認" : "ドラスタ一括売上計上";
        }

        /// <summary>
        ///     ページがアクティブの状態かどうかを取得します。
        /// </summary>
        public bool IsPageActive
        {
            get;
            private set;
        }

        /// <summary>
        ///     Tドラスタ指示書データ連番を取得または設定します。
        /// </summary>
        public string RowId
        {
            get => rowId;
            set => rowId = value;
        }

        /// <summary>
        ///     受注日を取得または設定します。
        /// </summary>
        public string OrderedDate
        {
            get => orderedDate;
            set
            {
                orderedDate = value;
                OnPropertyChanged();
            }
        }

        public string DisplayCode
        {
            get => displaycode;
            set
            {
                displaycode = displaycode == null ? "1" : value;
                OnPropertyChanged();
            }
        }
        public string StaffCode
        {
            get => staffcode;
            set
            {
                staffcode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     売上日を取得または設定します。
        /// </summary>
        public string SellingDate
        {
            get => sellingDate;
            set
            {
                sellingDate = value;
                OnPropertyChanged();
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

        public string DisplayNoCode
        {
            get => displaynocode;
            set
            {
                displaynocode = value;
                OnPropertyChanged();
            }
        }

        public string AnswerName
        {
            get => answername;
            set
            {
                answername = value;
                OnPropertyChanged();
            }
        }
        //20220510
        public string SaleCodeLabel
        {
            get => salecodelabel;
            set
            {
                salecodelabel = value;
                OnPropertyChanged();
            }
        }
        private Color SaleCodeLabelColor = Color.White; 
        public Color BackgroundColorSaleCodeLabel 
        {
            get => SaleCodeLabelColor;
            set
            {
                SaleCodeLabelColor = value;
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
        ///     次の棚番を取得または設定します。
        /// </summary>
        public string NextLocationNumber
        {
            get => nextLocationNumber;
            set
            {
                nextLocationNumber = value;
                OnPropertyChanged();
            }
        }

        public string NextProductName
        {
            get => nextProductName;
            set
            {
                nextProductName = value;
                OnPropertyChanged();
            }
        }



        /// <summary>
        ///     棚番名を取得または設定します。
        /// </summary>
        public string whetherEOS
        {
            get => locationName;
            set
            {
                locationName = value;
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
        ///     メーカーCDを取得または設定します。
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
        ///     メーカー品番を取得または設定します。
        /// </summary>
        public string GenuineCode
        {
            get => genuineCode;
            set
            {
                genuineCode = value;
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
        ///     品名を取得または設定します。
        /// </summary>
        public string OrderedId
        {
            get => orderedId;
            set
            {
                orderedId = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     ページを取得または設定します。
        /// </summary>
        public int CurrentRow
        {
            get => currentRow;
            set
            {
                currentRow = value == 0 ? 1 : value; // 20200429 TTW
                PageCurrentByOverAll = currentRow.ToString() + "/" + rowQty.ToString() + "  登録数：" + pushRegisterCount.ToString();
                OnPropertyChanged();
                if ((currentRow + 1) == rowQty)
                    NextLocationNumber = "";
            }
        }

        public int RowQty
        {
            get => rowQty;
            set
            {
                rowQty = value;
                currentRow = CurrentRow == 0 ? 1 : CurrentRow; // 20200429 TTW               
                PageCurrentByOverAll = value == 0 ? "--/--" : +currentRow + "/" + rowQty.ToString() + "  登録数：" + pushRegisterCount.ToString();
                OnPropertyChanged();
            }
        }

        public string PageCurrentByOverAll
        {
            get => pageCurrentByOverAll;
            set
            {
                pageCurrentByOverAll = value;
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
        public ObservableCollection<EditShelfNumberItemViewModel> Items
        {
            get => items;
            set
            {
                items = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<EditShelfNumberRowItemViewModel> RowItems // 20210226
        {
            get => Rowitems;
            set
            {
                Rowitems = value;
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
        public int btnExiclick = 0; //20201007

        public ICommand EndTappedCommand
        {
            get => new Command(() =>
            {
                btnExiclick++;
                if (btnExiclick == 3)
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        if (Items.Count != 0) // 20201111
                        {
                            if (Items[0].ShippingQty > 0) // 20201110
                            {
                                btnExiclick = 0;
                                await Page.DisplayAlert("", "出荷数を入力しているので登録してください！", "YES");
                                return;
                            }
                            else // 20201112
                            {
                                ClearAll();
                                JAN = string.Empty;
                                using (var connection = SqlServer.Connect())
                                {
                                    connection.DeleteTempData("temp受注ファイルB");
                                }
                                await Page.Navigation.PopModalAsync();
                            }
                        }
                        else
                        {
                            ClearAll();
                            JAN = string.Empty;
                            using (var connection = SqlServer.Connect())
                            {
                                connection.DeleteTempData("temp受注ファイルB");
                            }
                            await Page.Navigation.PopModalAsync();
                        }
                    });
                }
            });
        }

        /// <summary>
        ///     表示ボタンがタップされたとき。
        /// </summary>
        public ICommand RunQuery
        {
            get => new Command(() =>
            {
                //if (!String.IsNullOrEmpty(CustomerCode)) // 20201118
                //{
                btnExiclick = 0;//20201017
                nextclick = 0;
                // FormatWhenMonthAndDay();
                aviodBarcodeChanging = false;
                runningQuery = true;
                SelectWithCondition();
                // }
            });
        }

        //20220124
        public ICommand LastCommand
        {
            get => new Command(() =>
            {
                GetRow(CurrentRow, "Last");
            });
        }

        //20220408
        public ICommand InspectedCommand
        {
            get => new Command(() =>
            {
                if (BackgroundColorInspe == Color.Pink)
                {
                    BackgroundColorInspe = Color.Red;
                    //using (var connection = SqlServer.Connect())
                    //{
                    //    whereCache = new WhereConditionsSN(this);
                    //    var code = GlobalSettings.Instance.Operator.Code;
                    //    if (!connection.InsertTempShelfNumberStaff(whereCache, code, BackgroundColor2Day, DisplayCode, "Inspe")) // 20201104_1 20201111
                    //    {
                    //        Page.DisplayAlert("", "データが ありません !", "Ok");
                    //    }
                    //    else
                    //    {
                    //        Task<int> task2 = Task.Run(() =>
                    //        {
                    //            return connection.QueryShelfNumberRowQty(whereCache);
                    //        });
                    //        rowQty = task2.Result;
                    //        GetRow(CurrentRow, "Inspe");
                    //    }
                    //}
                    GetRow(CurrentRow, "Inspe");
                }
                else
                    BackgroundColorInspe = Color.Pink;
            });
        }

        public ICommand DollarDisplayCommand //20220317
        {
            get => new Command(() =>
            {
                if (BackgroundColorDollar == Color.Pink)
                {
                    BackgroundColorDollar = Color.Red;
                    //20220406
                    using (var connection = SqlServer.Connect())
                    {
                        whereCache = new WhereConditionsSN(this);
                        var code = GlobalSettings.Instance.Operator.Code;
                        if (!connection.InsertTempShelfNumberStaff(whereCache, code, BackgroundColor2Day, DisplayCode, "$Dis")) // 20201104_1 20201111
                        {
                            Page.DisplayAlert("", "データが ありません !", "Ok");
                        }
                        else
                        {
                            Task<int> task2 = Task.Run(() =>
                            {
                                return connection.QueryShelfNumberRowQty(whereCache);
                            });
                            rowQty = task2.Result;
                            GetRow(CurrentRow, "$Dis");
                        }
                    }
                }
                else
                    BackgroundColorDollar = Color.Pink;

            });
        }

        public Color BackgroundColorInspe // 
        {
            get => backgroundColorInspe;
            set
            {
                backgroundColorInspe = value;
                OnPropertyChanged();
            }
        }
        public Color BackgroundColorDollar // 
        {
            get => backgroundColorDollar;
            set
            {
                backgroundColorDollar = value;
                OnPropertyChanged();
            }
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

        /// <summary>
        ///     得意先コードがタップされたとき。
        /// </summary>
        public ICommand CustomerCodeLabelTappedCommand
        {
            get => new Command(async (p) =>
            {
                if (p is Entry entry)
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
                                string code = string.Format("A{0}A", result.Text);
                                if (code.Contains("A"))
                                {
                                    code = code.Replace("A", String.Empty);
                                    if (code.Length < 10)
                                    {
                                        CustomerCode = code;
                                        barcodeInputType = BarcodeInputType.Unknown; // 20200814
                                    }
                                }
                            }
                            else if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                            {
                                // 0をパディング(先頭0対策)
                                JAN = result.Text.PadLeft(13, '0');
                                if (CustomerCode != null && CustomerCode != "")
                                    OnBarcodeChanged(BarcodeInputType.Camera);
                                else
                                    //FocusCustomerCode();
                                    FocusDisplayCondi();
                            }
                            // バーコード変更イベント
                            //await OnBarcodeChanged(BarcodeInputType.Camera);

                        });
                    };
                }
            });
        }
        
       // private static bool pingable = false;
       // private static Ping pinger = null;
        public static bool PingHost(string nameOrAddress, Page pg)
        {
            bool pingable = false;
            Ping pinger = null;
            try
            {
                pinger = new Ping();
                PingReply reply = pinger.Send(nameOrAddress);
                pingable = reply.Status == IPStatus.Success;
            }
            catch (PingException px)
            {
                MessagePopupPage.PushPopupAsync(pg.Navigation, px.Message);
            }
            finally
            {
                if (pinger != null)
                {
                    pinger.Dispose();
                }
            }
            return pingable;
        }
        /// <summary>
        ///     得意先コードが変更されたとき。
        /// </summary>
        public ICommand CustomerCodeChangedCommand
        {
            get => new Command((p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(CustomerCode))
                    {
                        if (CustomerCode.Length <= 6)
                        {
                            using (var connection = SqlServer.Connect())
                            {
                                var customer = connection.SearchCustomer(CustomerCode);
                                if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                                {
                                    CustomerName = customer["略名"].ToString();
                                    return;
                                }
                            }
                        }
                        else // 20221025
                        {
                            MessagePopupPage.PushPopupAsync(Page.Navigation, "７桁の得意先は売上できません！");
                            FocusCustomerCode();
                        }
                        #region CrossConnectivity
                        //if (CrossConnectivity.Current.IsConnected)
                        //{
                        //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                        //    {
                        //        using (var connection = SqlServer.Connect())
                        //        {
                        //            var customer = connection.SearchCustomer(CustomerCode);
                        //            if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                        //            {
                        //                CustomerName = customer["略名"].ToString();
                        //                return;
                        //            }
                        //        }
                        //    }
                        //    else
                        //    {
                        //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                        //    }
                        //}
                        //else
                        //{
                        //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                        //}
                        #endregion
                    }
                }
                finally
                {
                }
                CustomerName = string.Empty;
            });
        }

        /// <summary>
        ///     得意先コードの入力終了時。
        /// </summary>
        public ICommand CustomerCodeReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 棚番
        ///

        /// <summary>
        ///     棚番ラベルがタップされたとき。
        /// </summary>
        public ICommand LocationNumberLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     棚番が変更されたとき。
        /// </summary>
        public ICommand LocationNumberChangedCommand
        {
            get => new Command((p) =>
            {
            });
        }

        /// <summary>
        ///     棚番の入力終了時。
        /// </summary>
        public ICommand LocationNumberReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - JANコード
        ///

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
                            string code = string.Format("A{0}A", result.Text);
                            if (code.Contains("A"))
                            {
                                code = code.Replace("A", String.Empty);
                                if (code.Length < 10)
                                    CustomerCode = code;
                                else
                                    productCode = code; // 20200911
                                barcodeInputType = BarcodeInputType.Unknown; // 20200814
                            }
                        }
                        else if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            // 0をパディング(先頭0対策)
                            JAN = result.Text.PadLeft(13, '0');

                        }

                        // バーコード変更イベント

                        //NMW
                        if (Items.Count != 0)
                            OnBarcodeChanged(BarcodeInputType.Camera);

                        if ((janBackup == null || janBackup == "") && Items.Count == 0) // added by ns and mm 20200226
                        {
                            whereCache = new WhereConditionsSN(this);
                            // 現在の情報を保存
                           // if (CrossConnectivity.Current.IsConnected)
                           // {
                                //if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                               // {
                                    using (var connection = SqlServer.Connect())
                                    {
                                        if (BackgroundColor2Day == Color.Red) //20201106
                                        {
                                            Task<DataRow> task1 = Task.Run(() =>
                                            {
                                                return connection.QueryShelfNumber1(whereCache, 0, "Day2Red");
                                            });
                                            rowCache = task1.Result;
                                        }
                                        else
                                        {
                                            Task<DataRow> task = Task.Run(() =>
                                            {
                                                return connection.QueryShelfNumber(whereCache, 0, "");
                                            });
                                            rowCache = task.Result;
                                        }
                                        if (rowCache == null)
                                        {
                                    await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                    ClearResult();
                                    aviodBarcodeChanging = true;
                                    return;
                                    //if (CrossConnectivity.Current.IsConnected)
                                    //{
                                    //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                    //    {
                                    //        await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                    //        ClearResult();
                                    //        aviodBarcodeChanging = true;
                                    //    }
                                    //    else
                                    //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                                    //}
                                    //else
                                    //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                                    //return;
                                }
                                        //20201020 TTW
                                        if (OrderedDate != null && CustomerCode != null && JAN != null)
                                        {
                                            rowQty = 1;
                                        }
                                        else
                                        {
                                            Task<int> task2 = Task.Run(() =>
                                            {
                                                return connection.QueryShelfNumberRowQty(whereCache);
                                            });
                                            rowQty = task2.Result;
                                        }
                                        Task<DataRow> task3 = Task.Run(() =>
                                        {
                                            return connection.QueryDriversStandNextLocationNumberSN(whereCache, 2, BackgroundColor2Day); // 20200612 change 1 to 2
                                        });
                                        DataRow nextdr = task3.Result; // 20201103  changed string to DataRow
                                        if (nextdr != null) // 20201104
                                        {
                                            string str1 = nextdr["受注数"].ToString().Split('.')[0];
                                            string str2 = nextdr["総検品数"].ToString();
                                            string chkdata = nextdr["チェック"].ToString();
                                            if (str1 == str2 || chkdata == "True")
                                            {
                                                DataRow nextskipdr = connection.GetNextSkipData(2);
                                                if (nextskipdr != null) // 20201106
                                                {
                                                    NextLocationNumber = nextskipdr["棚番"].ToString();
                                                    NextProductName = nextskipdr["商名"].ToString();
                                                }
                                            }
                                            else
                                            {
                                                NextLocationNumber = nextdr["棚番"].ToString();
                                                NextProductName = nextdr["商名"].ToString();
                                            }
                                        }
                                        Task<string> task5 = Task.Run(() =>
                                        {
                                            return connection.GetDisplayNoWhereSN(whereCache, rowQty);
                                        });

                                        //NMW                                
                                        if (rowCache != null)
                                        {
                                            CurrentRow = int.Parse(rowCache["RowNo"].ToString()); // 20200825
                                            SetMainView(rowCache);

                                            using (var connection2 = SqlServer.Connect())
                                            {
                                                DataRow customer;
                                                Task<DataRow> task4 = Task.Run(() =>
                                                {
                                                    return connection2.SearchCustomer(CustomerCode);
                                                });
                                                customer = task4.Result;
                                                if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                                                {
                                                    CustomerName = customer["略名"].ToString();
                                                }
                                            }
                                        }

                                        // CurrentRow = 0;
                                        RowQty = rowQty;

                                        if (RowQty != 0)
                                            SetItem("Next");

                                        // 明細一覧を更新
                                        Device.BeginInvokeOnMainThread(async () =>
                                        {
                                            // 明細が見つからない場合
                                            if (rowCache == null) // 20200227
                                            {
                                                // 長いバイブレーション
                                                Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                                                //if (CrossConnectivity.Current.IsConnected)
                                                //{
                                                //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                                //    {
                                                //        await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                                //        ClearResult();
                                                //        aviodBarcodeChanging = true;
                                                //    }
                                                //    else
                                                //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                                                //}
                                                //else
                                                //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                                                await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                                ClearResult();
                                                aviodBarcodeChanging = true;
                                                return;
                                            }
                                            else
                                            {
                                                // 確認バイブレーション
                                                Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                                            }
                                        });
                                    }
                              //  }
                                //else
                                //{
                                //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                                //}
                            }
                            else
                                MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                       // }
                    });
                };
            });
        }

        /// <summary>
        ///     JANコードが変更されたとき。
        /// </summary>
        public ICommand JanCodeChangedCommand
        {
            get => new Command(p =>
            {
            });
        }

        /// <summary>
        ///     JANコードの入力が完了したとき。
        /// </summary>
        public ICommand JanCodeReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - DC
        ///

        /// <summary>
        ///     DCラベルがタップされたとき。
        /// </summary>
        public ICommand ProductCodeLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     DCが変更されたとき。
        /// </summary>
        public ICommand ProductCodeChangedCommand
        {
            get => new Command((p) =>
            {
            });
        }

        /// <summary>
        ///     DCの入力終了時。
        /// </summary>
        public ICommand ProductCodeReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - メーカーCD
        ///

        /// <summary>
        ///     メーカーCDラベルがタップされたとき。
        /// </summary>
        public ICommand MakerCodeTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     メーカーCDが変更されたとき。
        /// </summary>
        public ICommand MakerCodeChangedCommand
        {
            get => new Command((p) =>
            {
            });
        }

        /// <summary>
        ///     メーカーCDの入力終了時。
        /// </summary>
        public ICommand MakerCodeReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - メーカー品番
        ///

        /// <summary>
        ///     メーカー品番ラベルがタップされたとき。
        /// </summary>
        public ICommand GenuineCodeLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     メーカー品番が変更されたとき。
        /// </summary>
        public ICommand GenuineCodeChangedCommand
        {
            get => new Command((p) =>
            {
            });
        }

        /// <summary>
        ///     メーカー品番の入力終了時。
        /// </summary>
        public ICommand GenuineCodeReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 商品名
        ///

        /// <summary>
        ///     商品名ラベルがタップされたとき。
        /// </summary>
        public ICommand ProductNameLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     商品名が変更されたとき。
        /// </summary>
        public ICommand ProductNameChangedCommand
        {
            get => new Command((p) =>
            {
            });
        }

        /// <summary>
        ///     商品名の入力終了時。
        /// </summary>
        public ICommand ProductNameReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 受注番号
        ///

        /// <summary>
        ///     受注番号ラベルがタップされたとき。
        /// </summary>
        public ICommand OrderedIdLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     受注番号が変更されたとき。
        /// </summary>
        public ICommand OrderedIdChangedCommand
        {
            get => new Command((p) =>
            {
            });
        }

        /// <summary>
        ///     受注番号の入力終了時。
        /// </summary>
        public ICommand OrderedIdReturnCommand { get => OnCommonFocusAction(); }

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
        public sbyte BarCodeType { get; set; } // 20201118

        /// <summary>
        ///     初期化処理を実行します。
        /// </summary>
        //public class BarcodeEventArgs : EventArgs
        //{
        //    public byte[] BarcodeByteArray;
        //    public int BarcodeLength;
        //    public sbyte BarcodeTypeId;
        //    public string BarcodeString;
        //}
        public static string source = ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source;
        private void Initialize()
        {
            MessagingCenter.Subscribe<App, string>(this, "barcode", (s, e) =>
            {
                BarcodeData = e;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BarcodeData)));
                OnScanned(BarcodeData);
            });
        }

        private void OnScanned(string code)
        {
            bool res = IsAllLetters(code);
            if ((code.Length == 6) && res == true)
            {
                if (code != cdBackup && !String.IsNullOrEmpty(CustomerCode))
                {
                    DisplayAlertMessageCD.PushPopupAsync(Page.Navigation); // 20201006
                }
                else
                {
                    CustomerCode = code;
                }
            }
            
            else if (code.Length == 11 && res == true)
            {
                if (dcBackup == "" || dcBackup == null)
                {
                    ProductCode = code;//20200911
                    dcBackup = code;
                }
                else
                    ProductCode = code;
                OnBarcodeChanged(BarcodeInputType.Hardware);
            }
            else if (code.Length > 11 && res == true)
            {
                string j = code.PadLeft(13, '0');

                if (j.Length == 13)//20200710
                {
                    JAN = j;
                    //if (CrossConnectivity.Current.IsConnected)
                    //{
                    //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    //    {
                            using (var connection = SqlServer.Connect())  // 20220905
                            {
                                DataRow res1 = null;
                                if (!String.IsNullOrEmpty(JAN))
                                    res1 = connection.CheckData(JAN);
                                if (res1 != null)
                                {
                                    Ccode = int.Parse(res1["商分類Ｃコード"].ToString()); // 20220906
                                    Cname = res1["商分類Ｃ名"].ToString();
                                    MessagePopupPage.PushPopupAsync(Page.Navigation, res1["商分類Ｃ名"].ToString());
                                }

                            }
                            if ((janBackup == "" || janBackup == null) && Items.Count == 0) //20200930
                            {
                                janBackup = JAN;
                            }
                            else if (orderedDate != null && CustomerCode != null && JAN != null && Items.Count == 0)
                            {
                                whereCache = new WhereConditionsSN(this); // 20201023
                                using (var connection = SqlServer.Connect())
                                {
                                    if (BackgroundColor2Day == Color.Red) //20201106
                                    {
                                        Task<DataRow> task1 = Task.Run(() =>
                                        {
                                            return connection.QueryShelfNumber1(whereCache, 0, "Day2Red");
                                        });
                                        rowCache = task1.Result;
                                    }
                                    else
                                    {
                                        Task<DataRow> task = Task.Run(() =>
                                        {
                                            return connection.QueryShelfNumber(whereCache, 0, "");
                                        });
                                        rowCache = task.Result;
                                    }
                                    if (rowCache == null) // 20201105
                                    {
                                        //if (CrossConnectivity.Current.IsConnected)
                                        //{
                                        //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                        //    {
                                        //        Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                        //        ClearResult();
                                        //        aviodBarcodeChanging = true;
                                        //    }
                                        //    else
                                        //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                                        //}
                                        //else
                                        //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                                        Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                        ClearResult();
                                        aviodBarcodeChanging = true;
                                        return;
                                    }
                                    //20201020 TTW
                                    rowQty = 1;
                                    Task<DataRow> task3 = Task.Run(() =>
                                    {
                                        return connection.QueryDriversStandNextLocationNumberSN(whereCache, 2, BackgroundColor2Day); // 20200612 change 1 to 2
                                    });
                                    DataRow nextdr = task3.Result; // 20201103  changed string to DataRow
                                    if (nextdr != null) // 20201104
                                    {
                                        string str1 = nextdr["受注数"].ToString().Split('.')[0];
                                        string str2 = nextdr["総検品数"].ToString();
                                        string chkdata = nextdr["チェック"].ToString();
                                        string chkflag = nextdr["完了フラグ"].ToString(); // 20201106
                                        if (BackgroundColor2Day == Color.Red) // 20201106
                                        {
                                            if (str1 == str2 || chkflag == "True")
                                            {
                                                DataRow nextskipdr = connection.GetNextSkip2Day(2);
                                                if (nextskipdr != null)
                                                {
                                                    NextLocationNumber = nextskipdr["棚番"].ToString();
                                                    NextProductName = nextskipdr["商名"].ToString();
                                                }
                                            }
                                            else
                                            {
                                                NextLocationNumber = nextdr["棚番"].ToString();
                                                NextProductName = nextdr["商名"].ToString();
                                            }
                                        }
                                        else if (BackgroundColor2Day == Color.Orange) // 20201106
                                        {
                                            if (str1 == str2 || chkdata == "True")
                                            {
                                                DataRow nextskipdr = connection.GetNextSkipData(2);
                                                if (nextskipdr != null) // 20201106
                                                {
                                                    NextLocationNumber = nextskipdr["棚番"].ToString();
                                                    NextProductName = nextskipdr["商名"].ToString();
                                                }
                                            }
                                            else
                                            {
                                                NextLocationNumber = nextdr["棚番"].ToString();
                                                NextProductName = nextdr["商名"].ToString();
                                            }
                                        }
                                        else
                                        {
                                            NextLocationNumber = nextdr["棚番"].ToString();
                                            NextProductName = nextdr["商名"].ToString();
                                        }
                                    }
                                    Task<string> task5 = Task.Run(() =>
                                    {
                                        return connection.GetDisplayNoWhereSN(whereCache, rowQty);
                                    });

                                    //NMW                            

                                    if (rowCache != null)
                                    {
                                        CurrentRow = int.Parse(rowCache["RowNo"].ToString()); // 20200825
                                        SetMainView(rowCache);
                                        using (var connection2 = SqlServer.Connect())
                                        {
                                            DataRow customer;
                                            Task<DataRow> task4 = Task.Run(() =>
                                            {
                                                return connection2.SearchCustomer(CustomerCode);
                                            });
                                            customer = task4.Result;
                                            if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                                            {
                                                CustomerName = customer["略名"].ToString();
                                            }
                                        }
                                    }
                                    RowQty = rowQty;

                                    if (RowQty != 0)
                                        SetItem("Next");
                                    if (ProcessNumber == "0") // 20201211
                                    {
                                        // Page.DisplayAlert("", "ノー検品メーカーは終わりです！", "Ok");
                                        backColorForProcessNumber = Color.Lime;
                                        ItemBackGroundColorName = Color.Lime;
                                    }
                                    else
                                    {
                                        backColorForProcessNumber = Color.White;
                                        ItemBackGroundColor = Color.White;
                                    }
                                    // 明細一覧を更新
                                    Device.BeginInvokeOnMainThread(async () =>
                                    {
                                        // 明細が見つからない場合
                                        if (rowCache == null) // 20200227
                                        {
                                            // 長いバイブレーション
                                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                                            //if (CrossConnectivity.Current.IsConnected)
                                            //{
                                            //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                            //    {
                                            //        await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                            //        ClearResult();
                                            //        aviodBarcodeChanging = true;
                                            //    }
                                            //    else
                                            //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                                            //}
                                            //else
                                            //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");

                                            await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                            ClearResult();
                                            aviodBarcodeChanging = true;
                                            return;
                                        }
                                        else
                                        {
                                            // 確認バイブレーション
                                            Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                                        }
                                    });
                                }
                            }
                            else
                            {
                                scannedJan = JAN;
                                OnBarcodeChanged(BarcodeInputType.Hardware);
                            }
                        //}
                        //else
                        //{
                        //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                        //}
                   // }
                    //else
                    //{
                    //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                    //}
                }
                else if (string.IsNullOrEmpty(JAN))
                    Page.DisplayAlert("JAN", "Jan is null", "Ok");
            }
            else
            {
                if (code.Contains("*"))
                {
                    code = code.Replace("*", String.Empty);
                    LocationNumber = code;
                }
            }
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
        private async void FocusJan()
        {
            await Task.Delay(500);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<EditShelfNumberDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridJanEntry>("JanEntry");
                entry.Focus();
            });
        }

        /// <summary>
        ///     得意先入力欄にフォーカスを設定する。
        /// </summary>
        /// <returns></returns>
        private async void FocusDisplayCondi()
        {
            await Task.Delay(500);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<EditShelfNumberDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridEntry>("DisplayCodeEntry");
                entry.Focus();
            });
        }


        /// <summary>
        ///     棚番入力欄にフォーカスを設定する。
        /// </summary>
        /// <returns></returns>
        private async void FocusLocationNumber()
        {
            await Task.Delay(500);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<EditShelfNumberDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridLocationNumberEntry>("LocationNumberEntry");
                entry.Focus();
            });
        }

        /// <param name="sender"></param>
        /// <param name="e"></param>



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
        public int? ShippingQty_Count = 0;
        public int? ShippingQty_Count_R = 0;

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
            if (runningQuery)
            {
                runningQuery = false;
                return;
            }

            if (rowCache == null && !String.IsNullOrEmpty(customerCode)) // added by TTW 20200217
            {
                Page.DisplayAlert("検索", "JANコードまたは商品コードが見つかりませんでした。", "OK");
                return;
            }

            // バーコードが変わっている場合アウト
            if ((jan != janBackup) || (productCode != dcBackup)) // 20200911
            {
                
                var work = jan;
                var dc = productCode;
                if (jan != janBackup)
                {
                    if (Items.Count != 0) // 20201204
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                            await Page.DisplayAlert("バーコード", "指示書の商品と違います！！\r\n" + "元　：" + janBackup + "\r\n読取：" + work, "OK");

                        });
                        JAN = janBackup;
                        return;
                    }
                }
                if (productCode != dcBackup)
                {
                    if (!string.IsNullOrWhiteSpace(dcBackup))
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                            await Page.DisplayAlert("DCコード", "指示書の商品と違います！！\r\n" + "元　：" + dcBackup + "\r\n読取：" + dc, "OK");
                        });
                        ProductCode = dcBackup;
                        return;
                    }
                }
               // if (CrossConnectivity.Current.IsConnected)
               //{
                    //if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    //{
                        using (var connection = SqlServer.Connect()) // 20220905
                        {
                            DataRow res = null;
                            if (!String.IsNullOrEmpty(JAN))
                                res = connection.CheckData(JAN);
                            else if (!string.IsNullOrEmpty(ProductCode))
                                res = connection.CheckData(ProductCode);
                            if (res != null)
                            {
                                Ccode = int.Parse(res["商分類Ｃコード"].ToString()); // 20220906
                                Cname = res["商分類Ｃ名"].ToString();
                                MessagePopupPage.PushPopupAsync(Page.Navigation, res["商分類Ｃ名"].ToString());
                            }
                      
                        }
                            DataRow row = rowCache;
                            if (rowCache != null)
                {
                    var localStoredQty = rowCache["在庫数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["在庫数"].ToString());//在庫数
                    var localOrderedQty = rowCache["受注数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["受注数"].ToString());
                    var localShippingQty = rowCache["総検品数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["総検品数"].ToString());
                    bool localChecked = rowCache["チェック"] is DBNull ? false : (bool)rowCache["チェック"];
                    bool localCheckedFlag = rowCache["完了フラグ"] is DBNull ? false : (bool)rowCache["完了フラグ"]; // 20201103
                    var localOrderedResting = rowCache["OrderedResting"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["OrderedResting"].ToString());//発注残
                    var localLatestOrderedQty = rowCache["LatestOrderedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["LatestOrderedQty"].ToString()); // R2C0
                    var localStoredQtyRightNow = rowCache["StoredQtyRightNow"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["StoredQtyRightNow"].ToString());//R2C1
                    var localCalculatedQty = rowCache["CalculatedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CalculatedQty"].ToString()); // 20201119 R2C2
                    var localCurrentWareHouse = rowCache["CurrentWareHouse"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CurrentWareHouse"].ToString()); // 20201218
                    var localRowID = rowCache["連番"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["連番"].ToString()); // 20200427 
                                                                                                                    // var possiblenum =  rowCache["可能数"] is DBNull ? 0 : (Int32?)decimal.Parse(rowCache["可能数"].ToString()); //20201109
                    int? 前日受注残 = 0, 受注残数 = 0;  // 20201119 20201218
                    int? 総検品数 = 0, SumVal = 0;// 20211005
                    int? 現在在庫数 = 0; // 20211005
                    if (!(rowCache["受注日"] is DBNull))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            Task<int> task = Task.Run(() =>
                            {
                                return connection.SumInspedtedSN(rowCache["受注番号"].ToString(), rowCache["受注行"].ToString()); //  20210224
                                                                                                                           //return connection.SumInspedted(rowCache["商品コード"].ToString(), (DateTime)rowCache["受注日"], rowCache["得意先コード"].ToString()); // 20211005
                            });

                            総検品数 = task.Result;

                            //DataRow task1 = connection.BackOrderDataSN(rowCache["商品コード"].ToString()); // 20201218
                            //if (task1 != null)
                            //    受注残数 = (int?)decimal.Parse(task1["受注残数"].ToString());

                            //20211005
                            DataRow task1 = connection.InventoryGetData(rowCache["受注日"].ToString(), rowCache["商品コード"].ToString());
                            if (task1 != null)
                                SumVal = (int?)decimal.Parse(task1["Val"].ToString());
                            DataRow task2 = connection.GetDataFromMasterSN(rowCache["受注日"].ToString(), rowCache["得意先コード"].ToString(), rowCache["商品コード"].ToString());
                            if (task2 != null)
                            {
                                現在在庫数 = (int?)decimal.Parse(task2["現在在庫数"].ToString());
                                受注残数 = (int?)decimal.Parse(task2["受注残数"].ToString());
                            }
                        }
                    }
                    var shipqty = localStoredQtyRightNow - 受注残数; // 20201221 (現在在庫数 - 受注残数) + SumVal - 総検品数; //
                    var storeqty = 現在在庫数 ; //- 総検品数; 20211015 // 20211005 localStoredQtyRightNow;// - 総検品数; // 20201221 在庫数
                    localShippingQty = 総検品数; // 20210224
                    var item = new EditShelfNumberItemViewModel(this)
                    {
                        //StoredQty = localStoredQtyRightNow,//localStoredQty, 20201109 在庫数
                        StoredQty = storeqty == 0 ? null : storeqty, // 20211011  localStoredQtyRightNow,//- 総検品数, // 20201221 在庫数
                        OrderedQty = localOrderedQty,
                        //ShippableQty = localStoredQtyRightNow - 受注残数 - 総検品数,// 可能数 localStoredQty != null && localOrderedQty != null ? localStoredQty - localOrderedQty : null,
                        ShippableQty = shipqty  == 0 ? null : shipqty, // 20211015  20211011 - 総検品数)
                        ShippableQtyTextColor = shipqty < 0 ? Color.Red : Color.Black,      // 20201103_1
                        CalculatedQtyTextColor = localCalculatedQty < 0 ? Color.Red : Color.Black,    // 20201103_1                    
                        ShippingQty = localShippingQty,
                        Checked = localChecked,
                        CheckedFlag = localCheckedFlag, // 20201103 for 完了フラグ
                        OrderedResting = localOrderedResting, //発注残
                        LatestOrderedQty = "("+localLatestOrderedQty.ToString() ,//== 0 ? null : localLatestOrderedQty, //20211011    20220207
                        StoredQtyRightNow = localCurrentWareHouse,// == 0 ? null : localCurrentWareHouse, //20211011    20220207
                        CalculatedQty = localCalculatedQty.ToString() + ")",// == 0 ? null : localCalculatedQty,            //20211011   20220207       
                        RowId = int.Parse(localRowID.ToString()), // 20200427   
                        IsVisibleflag = BackgroundColor2Day == Color.Red ? true : false,//20201106_2
                        InspectedLabel = localShippingQty >= 1 ? "検品済！" : "",
                        BackgroundColorInsLabel = localShippingQty >= 1 ? Color.Red : Color.White, // 20201110
                        ShippingQtyBorderColor = localShippingQty > 0 ? Color.Red : Color.Black,
                        ShippingQtyBackgroundColor = localShippingQty > 0 ? Color.Pink : Color.White,
                        ShippingQtyTextColor = localShippingQty > 0 ? Color.Red : Color.Black,
                        StoredQtyTextColor = storeqty < 0 ? Color.Red : Color.Black ,// 20201221
                        
                       // SaleCodeLabel = (string)rowCache["売上区分コード"] == "4" ? "直送です !" : "", //20211207
                       // BackgroundColorSaleCodeLabel = (string)rowCache["売上区分コード"] == "4" ? Color.Red : Color.White // 20211207
                    };

                    items.Clear();
                    items.Add(item);
                    Items = items;
                }
                //    }
                //    else
                //    {
                //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                //        return;
                //    }
                //}
                //else
                //{
                //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                //    return;
                //}
            }
            else
            {
                if (rowCache != null)
                {
                    var localStoredQty = rowCache["在庫数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["在庫数"].ToString());//在庫数
                    var localOrderedQty = rowCache["受注数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["受注数"].ToString());
                    var localShippingQty = rowCache["総検品数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["総検品数"].ToString());
                    bool localChecked = rowCache["チェック"] is DBNull ? false : (bool)rowCache["チェック"];
                    bool localCheckedFlag = rowCache["完了フラグ"] is DBNull ? false : (bool)rowCache["完了フラグ"]; // 20201103
                    var localOrderedResting = rowCache["OrderedResting"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["OrderedResting"].ToString());//発注残
                    var localLatestOrderedQty = rowCache["LatestOrderedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["LatestOrderedQty"].ToString()); // R2C0
                    var localStoredQtyRightNow = rowCache["StoredQtyRightNow"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["StoredQtyRightNow"].ToString());//R2C1
                    var localCalculatedQty = rowCache["CalculatedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CalculatedQty"].ToString()); // 20201119 R2C2
                    var localCurrentWareHouse = rowCache["CurrentWareHouse"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CurrentWareHouse"].ToString()); // 20201218
                    var localRowID = rowCache["連番"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["連番"].ToString()); // 20200427 
                                                                                                                    // var possiblenum =  rowCache["可能数"] is DBNull ? 0 : (Int32?)decimal.Parse(rowCache["可能数"].ToString()); //20201109
                    int? SumVal = 0, 現在在庫数 = 0, 総検品数 = 0, 受注残数 = 0;  // 20201119 20201218
                    if (!(rowCache["受注日"] is DBNull))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            Task<int> task = Task.Run(() =>
                            {
                                return connection.SumInspedtedSN(rowCache["受注番号"].ToString(), rowCache["受注行"].ToString()); //  20210224
                                                                                                                           // return connection.SumInspedted(rowCache["商品コード"].ToString(), (DateTime)rowCache["受注日"], rowCache["得意先コード"].ToString()); // 20201119
                            });
                            総検品数 = task.Result;

                            //DataRow task1 = connection.InventoryGetData(rowCache["受注日"].ToString(), rowCache["商品コード"].ToString());
                            //if (task1 != null)
                            //    SumVal = (int?)decimal.Parse(task1["Val"].ToString());


                            DataRow task2 = connection.GetDataFromMasterSN(rowCache["受注日"].ToString(), rowCache["得意先コード"].ToString(), rowCache["商品コード"].ToString());
                            if (task2 != null)
                            {
                                現在在庫数 = (int?)decimal.Parse(task2["現在在庫数"].ToString());
                                受注残数 = (int?)decimal.Parse(task2["受注残数"].ToString());
                            }

                            Task<int> tasksum = Task.Run(() =>
                            {
                                return connection.SumInspedtedbtJAN(JAN); // // 20210224
                            });
                            SumVal = tasksum.Result;
                        }
                        #region CrossConnectivity
                        //if (CrossConnectivity.Current.IsConnected)
                        //{
                        //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                        //    {
                        //        using (var connection = SqlServer.Connect())
                        //        {
                        //            Task<int> task = Task.Run(() =>
                        //            {
                        //                return connection.SumInspedtedSN(rowCache["受注番号"].ToString(), rowCache["受注行"].ToString()); //  20210224
                        //                                                                                                           // return connection.SumInspedted(rowCache["商品コード"].ToString(), (DateTime)rowCache["受注日"], rowCache["得意先コード"].ToString()); // 20201119
                        //            });
                        //            総検品数 = task.Result;

                        //            //DataRow task1 = connection.InventoryGetData(rowCache["受注日"].ToString(), rowCache["商品コード"].ToString());
                        //            //if (task1 != null)
                        //            //    SumVal = (int?)decimal.Parse(task1["Val"].ToString());


                        //            DataRow task2 = connection.GetDataFromMasterSN(rowCache["受注日"].ToString(), rowCache["得意先コード"].ToString(), rowCache["商品コード"].ToString());
                        //            if (task2 != null)
                        //            {
                        //                現在在庫数 = (int?)decimal.Parse(task2["現在在庫数"].ToString());
                        //                受注残数 = (int?)decimal.Parse(task2["受注残数"].ToString());
                        //            }

                        //            Task<int> tasksum = Task.Run(() =>
                        //            {
                        //                return connection.SumInspedtedbtJAN(JAN); // // 20210224
                        //            });
                        //            SumVal = tasksum.Result;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                        //    }
                        //}
                        //else
                        //{
                        //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                        //}
                        #endregion
                    }
                    var shipqty = localStoredQtyRightNow - 受注残数; // 20201221  (現在在庫数 - 受注残数) + SumVal - 総検品数;//
                    var storeqty = 現在在庫数; // 20211015 - 総検品数; //localStoredQtyRightNow - 総検品数; // 20201221 在庫数

                    var item = new EditShelfNumberItemViewModel(this);
                    item.StoredQty = 現在在庫数  == 0 ? null : 現在在庫数 ;// localStoredQty; 20211011 - 総検品数) 20211015
                    item.OrderedQty = localOrderedQty;

                    item.ShippableQty = shipqty == 0 ? null : shipqty ; //20211011 - SumVal 20211015

                    if (localOrderedQty > (localShippingQty + ShippingQty_Count_R))
                    {
                        using (var connection = SqlServer.Connect())//20220905
                        {
                            var res = connection.CheckData(JAN);
                            if (res != null)
                            {
                                Ccode = int.Parse(res["商分類Ｃコード"].ToString()); // 20220906
                                Cname = res["商分類Ｃ名"].ToString();
                                MessagePopupPage.PushPopupAsync(Page.Navigation, res["商分類Ｃ名"].ToString());
                            }
                            ShippingQty_Count_R += 1;
                            item.ShippingQty = localShippingQty + ShippingQty_Count_R;
                        }
                        #region
                        //if (CrossConnectivity.Current.IsConnected)
                        //{
                        //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                        //    {
                        //        using (var connection = SqlServer.Connect())//20220905
                        //        {
                        //            var res = connection.CheckData(JAN);
                        //            if (res != null)
                        //            {
                        //                Ccode = int.Parse(res["商分類Ｃコード"].ToString()); // 20220906
                        //                Cname = res["商分類Ｃ名"].ToString();
                        //                MessagePopupPage.PushPopupAsync(Page.Navigation, res["商分類Ｃ名"].ToString());
                        //            }
                        //            ShippingQty_Count_R += 1;
                        //            item.ShippingQty = localShippingQty + ShippingQty_Count_R;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                        //    }
                        //}
                        //else
                        //{
                        //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                        //}

                        #endregion                        //ShippingQty_Count_R += 1;
                        //item.ShippingQty = localShippingQty + ShippingQty_Count_R;
                    }
                    else
                    {
                        DisplayAlertMessage.PushPopupAsync(Page.Navigation); // 20201006  
                        item.ShippingQty = localOrderedQty; //localShippingQty + ShippingQty_Count_R;
                    }
                    item.Checked = localChecked;
                    item.CheckedFlag = localCheckedFlag; // 20201103 
                    item.OrderedResting = localOrderedResting;
                    item.LatestOrderedQty = "("+localLatestOrderedQty.ToString();//== 0 ? null : localLatestOrderedQty; //20211011     20220207
                    item.StoredQtyRightNow = localCurrentWareHouse;// == 0 ? null : localCurrentWareHouse; //20211011   20220207
                    item.CalculatedQty = localCalculatedQty.ToString() + ")";// == 0 ? null : localCalculatedQty;          // 20211011   20220207
                    item.ShippingQtyTextColor = localShippingQty > 0 ? Color.Red : Color.Black;
                    item.StoredQtyTextColor = storeqty < 0 ? Color.Red : Color.Black; // 20201221
                    // 末尾に追加
                    items.Clear();
                    items.Add(item);
                    Items = items;
                }
            }
            // 入力種別を初期化
            barcodeInputType = BarcodeInputType.Unknown;
            return;
        }

        /// <summary>
        ///     現在の情報を保存
        /// </summary>
        private bool Save()
        {
           // try
           // {
                if (rowCache == null)
                {
                    return true;
                }
                else if (Items.Count == 0)
                { return true; }
                else
            {
                //if (CrossConnectivity.Current.IsConnected)
                //{
                //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                //    {
                        using (var connection = SqlServer.Connect())
                        {
                            try
                            {
                                if (Ccode != 0)
                                {
                                    if (Items[0].ShippingQty % Ccode != 0)
                                    {
                                        MessagePopupPage.PushPopupAsync(Page.Navigation, Cname);
                                        return false;
                                    }
                                }
                                connection.BeginTransaction();
                                int Rowcheck = connection.CheckRowdata(this);
                                if (Rowcheck == 0)
                                {
                                    if (!connection.InsertShelfNumberStaff(this, rowCache, GlobalSettings.Instance.Operator.Code, Items[0].ShippingQty))
                                    {
                                        throw new Exception("データの保存に失敗しました。");
                                    }
                                }
                                else
                                {
                                    if (!connection.UpdateShelfNumberStaff(this, Items[0].ShippingQty))
                                    {
                                        throw new Exception("データの保存に失敗しました。");
                                    }
                                }
                                if (!connection.UpdateTempShelfNumberStaff(this, rowCache, Items[0].ShippingQty, Items[0].Checked, Items[0].CheckedFlag))
                                {
                                    throw new Exception("データの保存に失敗しました。");
                                }
                                foreach (var dr in RowItems)
                                {
                                    var flag = connection.UpdateShelfNumberCheckdata(dr.Checked, dr.RProductCode, rowCache["受注番号"].ToString());
                                }
                                connection.CommitTransaction();
                                return true;


                            }
                            catch (Exception ex)
                            {
                                connection.RollbackTransaction();

                                Device.BeginInvokeOnMainThread(async () =>
                                {
                                  //  if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                  //  {
                                        await Page.DisplayAlert("エラー", ex.Message, "OK");
                                  //  }
                                  //  else 
                                    //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");

                                });

                                return false;
                            }
                        }
                //    }
                //    else
                //    {
                //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                //        return false;
                //    }
                //}
                //else
                //{
                //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                //    return false;
                //}
            }
        }

            //catch (Exception ex)
            //{
            //    Device.BeginInvokeOnMainThread(async () =>
            //    {
            //        await Page.DisplayAlert("エラー", ex.Message, "OK");
            //    });
            //    return false;
            //}
           // return true;
      //  }

       
      

        /// <summary>
        ///     すべての入力項目をリセットします。
        /// </summary>
        private void ClearAll()
        {
            OrderedDate = string.Empty;
            SellingDate = string.Empty;
            JAN = string.Empty;
            janBackup = ""; // 20200723
            dcBackup = ""; // 20200911
            DisplayCode = "";
            ClearResult();
        }

        /// <summary>
        ///     すべての検索結果をリセットします。
        /// </summary>
        private void ClearResult()
        {
            RowId = "";
            CustomerCode = "";
            LocationNumber = "";
            whetherEOS = "";
            JAN = "";
            janBackup = "";
            dcBackup = ""; // 20200911
            ProductCode = "";
            MakerCode = "";
            GenuineCode = "";
            ProductName = "";
            OrderedId = "";
            DisplayNoCode = "";
            AnswerName = "";
            SaleCodeLabel = ""; // 20220510
            CheckedData = false; // added by TTW 20200219
            NextLocationNumber = ""; // 20201109
            NextProductName = "";
            PageCurrentByOverAll = "";
            ProcessNumber = ""; // 20201211
            processnumbak = ""; // 20201211
            //DisplayCode = "";
            StaffCode = "";
            if (Items.Count != 0)
            {
                Items.Clear();
            }
            if (RowItems.Count != 0) // 20210227
            {
                RowItems.Clear();
            }
        }

        /// <summary>
        ///     現在の情報を保存
        /// </summary>
       

        private bool SelectWithCondition()
        {
            ShippingQty_Count = 0;
            ShippingQty_Count_R = 0;
            clickA = 0; // 20201028
            clickB = 0; // 20201028
            clickreg = 0; // 20201028
            btnExiclick = 0;//20201110
            nextclick = 0;
            clickpre = 0;
            click2day = 0;
            if (processing)
            {
                return false;
            }
            if (aviodBarcodeChanging)
            {
                aviodBarcodeChanging = false;
                return false;
            }
            if (runningQuery) // added by TTW 20200217
            {
                runningQuery = false;
            }

            processing = true;
            try
            {
                if (Items.Count > 0) // 20201110
                {
                    if (Items[0].ShippingQty > 0)
                    {
                        Page.DisplayAlert("", "出荷数を入力しているので登録してください！", "YES");
                        return false;
                    }
                }
                else
                {
                    // 現在の条件を保存
                    whereCache = new WhereConditionsSN(this);
                    string chkdatainTemp = "";
                    using (var connection = SqlServer.Connect())
                    {
                        // 20200228
                        if ((!String.IsNullOrEmpty(whereCache.ProductCode) || !String.IsNullOrEmpty(whereCache.LocationNumber) || !String.IsNullOrEmpty(whereCache.GenuineCode) || !String.IsNullOrEmpty(whereCache.MakerCode) || !String.IsNullOrEmpty(whereCache.ProductName) || !String.IsNullOrEmpty(whereCache.DisplayNoCode)) && String.IsNullOrEmpty(whereCache.CustomerCode))
                        {
                            Page.DisplayAlert("", "得意先CDを入力してください！", "OK");
                            //FocusCustomerCode();
                            FocusDisplayCondi();
                            return false;
                        }                     
                       
                        else
                        {                            
                           
                            var code = GlobalSettings.Instance.Operator.Code;
                            chkdatainTemp = connection.CheckDatainTemp(StaffCode);
                            if (chkdatainTemp != "")
                            {
                                Page.DisplayAlert("", "検品中→" + chkdatainTemp + "", "YES");
                                return false;
                            }
                            if (!connection.InsertTempShelfNumberStaff(whereCache, code, BackgroundColor2Day, DisplayCode, "")) // 20201104_1 20201111
                            {
                                Page.DisplayAlert("", "データが ありません !", "Ok"); // 20200827
                                return false;
                            }
                            else
                            {
                                // 20201106
                                DataRow task = null;
                                if (BackgroundColor2Day == Color.Red)
                                {
                                    task = connection.QueryShelfNumber(whereCache, 0, "Day2Red");
                                }
                                else
                                    task = connection.QueryShelfNumber(whereCache, 0, "1");
                                if (task != null)
                                    rowCache = task;
                                else
                                {
                                    Page.DisplayAlert("", "絞込み結果がありません。", "OK"); // 20200825 完了データです！
                                    DisplayNoCode = "";
                                    //FocusCustomerCode();
                                    FocusDisplayCondi();
                                    return false;
                                }
                                Task<int> task2 = Task.Run(() =>
                                {
                                    return connection.QueryShelfNumberRowQty(whereCache);
                                });
                                rowQty = task2.Result;

                                Task<DataRow> task3 = Task.Run(() =>
                                {
                                    return connection.QueryDriversStandNextLocationNumberSN(whereCache, 2, BackgroundColor2Day); // 20200612 changed 1 to 2
                                });
                                DataRow nextdr = task3.Result; // 20201103  changed string to DataRow

                                if (nextdr != null) // 20201104
                                {
                                    string str1 = nextdr["受注数"].ToString().Split('.')[0];
                                    string str2 = nextdr["総検品数"].ToString();
                                    string chkdata = nextdr["チェック"].ToString();
                                    string chkflag = nextdr["完了フラグ"].ToString(); // 20201106
                                    if (BackgroundColor2Day == Color.Red) // 20201106
                                    {
                                        if (str1 == str2 || chkflag == "True")
                                        {
                                            DataRow nextskipdr = connection.GetNextSkip2DaySN(2);
                                            if (nextskipdr != null)
                                            {
                                                NextLocationNumber = nextskipdr["棚番"].ToString();
                                                NextProductName = nextskipdr["商名"].ToString();
                                            }
                                        }
                                        else
                                        {
                                            NextLocationNumber = nextdr["棚番"].ToString();
                                            NextProductName = nextdr["商名"].ToString();
                                        }
                                    }
                                    else if (BackgroundColor2Day == Color.Orange) // 20201106
                                    {
                                        if (str1 == str2 || chkdata == "True")
                                        {
                                            DataRow nextskipdr = connection.GetNextSkipDataSN(2);
                                            if (nextskipdr != null) // 20201106
                                            {
                                                NextLocationNumber = nextskipdr["棚番"].ToString();
                                                NextProductName = nextskipdr["商名"].ToString();
                                            }
                                        }
                                        else
                                        {
                                            NextLocationNumber = nextdr["棚番"].ToString();
                                            NextProductName = nextdr["商名"].ToString();
                                        }
                                    }
                                    else
                                    {
                                        NextLocationNumber = nextdr["棚番"].ToString();
                                        NextProductName = nextdr["商名"].ToString();
                                    }
                                }

                                if (rowCache != null)
                                {
                                    using (var connection2 = SqlServer.Connect())
                                    {
                                        DataRow customer;
                                        Task<DataRow> task4 = Task.Run(() =>
                                        {
                                            return connection2.SearchCustomer(CustomerCode);
                                        });
                                        customer = task4.Result;
                                        if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                                        {
                                            CustomerName = customer["略名"].ToString();
                                        }
                                    }
                                }

                                CurrentRow = int.Parse(rowCache["RowNo"].ToString());
                                RowQty = rowQty;

                                if (RowQty != 0)
                                    SetItem("Next");

                                var Rowtask = connection.GetRowDataSN(rowCache["受注番号"].ToString()); // 20210226
                                if (Rowtask != null)
                                {
                                    bool flag = false;
                                    foreach (var r in Rowtask)
                                    {
                                        if (r["回答名"].ToString().Contains("#"))
                                            flag = true;
                                    }
                                    if (flag)
                                        SetRowItem(Rowtask);
                                    else
                                    {// 20220330
                                        if (Rowitems.Count > 0)
                                            Rowitems.Clear();
                                    }
                                }
                                else
                                {// 20220330
                                    if (Rowitems.Count > 0)
                                        Rowitems.Clear();
                                }

                                if (ProcessNumber == "0" && processnumbak == "") // 20201211
                                {
                                    backColorForProcessNumber = Color.Lime;
                                    ItemBackGroundColorName = Color.Lime;
                                }
                                else
                                {
                                    backColorForProcessNumber = Color.White;
                                    ItemBackGroundColorName = Color.White;
                                }
                            }
                            // 明細一覧を更新
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                // 明細が見つからない場合
                                if (rowCache == null) // 20200227
                                {
                                    // 長いバイブレーション
                                    Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                                    //if (CrossConnectivity.Current.IsConnected)
                                    //{
                                    //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                    //    {
                                    //        await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                    //        ClearResult();
                                    //        aviodBarcodeChanging = true;
                                    //    }
                                    //    else
                                    //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                                    //}
                                    //else
                                    //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                                    await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                    ClearResult();
                                    aviodBarcodeChanging = true;
                                    return;
                                }
                                else
                                {
                                    // 確認バイブレーション
                                    Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                                }
                            });
                        }
                    }
                    #region 
                    //if (CrossConnectivity.Current.IsConnected)
                    //{
                    //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    //    {
                    //        using (var connection = SqlServer.Connect())
                    //        {
                    //            // 20200228
                    //            if ((!String.IsNullOrEmpty(whereCache.ProductCode) || !String.IsNullOrEmpty(whereCache.LocationNumber) || !String.IsNullOrEmpty(whereCache.GenuineCode) || !String.IsNullOrEmpty(whereCache.MakerCode) || !String.IsNullOrEmpty(whereCache.ProductName) || !String.IsNullOrEmpty(whereCache.DisplayNoCode)) && String.IsNullOrEmpty(whereCache.CustomerCode))
                    //            {
                    //                Page.DisplayAlert("", "得意先CDを入力してください！", "OK");
                    //                //FocusCustomerCode();
                    //                FocusDisplayCondi();
                    //                return false;
                    //            }
                    //            else
                    //            {
                    //                var code = GlobalSettings.Instance.Operator.Code;
                    //                if (!connection.InsertTempShelfNumberStaff(whereCache, code, BackgroundColor2Day, DisplayCode, "")) // 20201104_1 20201111
                    //                {
                    //                    Page.DisplayAlert("", "データが ありません !", "Ok"); // 20200827
                    //                    return false;
                    //                }
                    //                else
                    //                {
                    //                    // 20201106
                    //                    DataRow task = null;
                    //                    if (BackgroundColor2Day == Color.Red)
                    //                    {
                    //                        task = connection.QueryShelfNumber(whereCache, 0, "Day2Red");
                    //                    }
                    //                    else
                    //                        task = connection.QueryShelfNumber(whereCache, 0, "1");
                    //                    if (task != null)
                    //                        rowCache = task;
                    //                    else
                    //                    {
                    //                        Page.DisplayAlert("", "絞込み結果がありません。", "OK"); // 20200825 完了データです！
                    //                        DisplayNoCode = "";
                    //                        //FocusCustomerCode();
                    //                        FocusDisplayCondi();
                    //                        return false;
                    //                    }
                    //                    Task<int> task2 = Task.Run(() =>
                    //                    {
                    //                        return connection.QueryShelfNumberRowQty(whereCache);
                    //                    });
                    //                    rowQty = task2.Result;

                    //                    Task<DataRow> task3 = Task.Run(() =>
                    //                    {
                    //                        return connection.QueryDriversStandNextLocationNumberSN(whereCache, 2, BackgroundColor2Day); // 20200612 changed 1 to 2
                    //                    });
                    //                    DataRow nextdr = task3.Result; // 20201103  changed string to DataRow

                    //                    if (nextdr != null) // 20201104
                    //                    {
                    //                        string str1 = nextdr["受注数"].ToString().Split('.')[0];
                    //                        string str2 = nextdr["総検品数"].ToString();
                    //                        string chkdata = nextdr["チェック"].ToString();
                    //                        string chkflag = nextdr["完了フラグ"].ToString(); // 20201106
                    //                        if (BackgroundColor2Day == Color.Red) // 20201106
                    //                        {
                    //                            if (str1 == str2 || chkflag == "True")
                    //                            {
                    //                                DataRow nextskipdr = connection.GetNextSkip2DaySN(2);
                    //                                if (nextskipdr != null)
                    //                                {
                    //                                    NextLocationNumber = nextskipdr["棚番"].ToString();
                    //                                    NextProductName = nextskipdr["商名"].ToString();
                    //                                }
                    //                            }
                    //                            else
                    //                            {
                    //                                NextLocationNumber = nextdr["棚番"].ToString();
                    //                                NextProductName = nextdr["商名"].ToString();
                    //                            }
                    //                        }
                    //                        else if (BackgroundColor2Day == Color.Orange) // 20201106
                    //                        {
                    //                            if (str1 == str2 || chkdata == "True")
                    //                            {
                    //                                DataRow nextskipdr = connection.GetNextSkipDataSN(2);
                    //                                if (nextskipdr != null) // 20201106
                    //                                {
                    //                                    NextLocationNumber = nextskipdr["棚番"].ToString();
                    //                                    NextProductName = nextskipdr["商名"].ToString();
                    //                                }
                    //                            }
                    //                            else
                    //                            {
                    //                                NextLocationNumber = nextdr["棚番"].ToString();
                    //                                NextProductName = nextdr["商名"].ToString();
                    //                            }
                    //                        }
                    //                        else
                    //                        {
                    //                            NextLocationNumber = nextdr["棚番"].ToString();
                    //                            NextProductName = nextdr["商名"].ToString();
                    //                        }
                    //                    }

                    //                    if (rowCache != null)
                    //                    {
                    //                        using (var connection2 = SqlServer.Connect())
                    //                        {
                    //                            DataRow customer;
                    //                            Task<DataRow> task4 = Task.Run(() =>
                    //                            {
                    //                                return connection2.SearchCustomer(CustomerCode);
                    //                            });
                    //                            customer = task4.Result;
                    //                            if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                    //                            {
                    //                                CustomerName = customer["略名"].ToString();
                    //                            }
                    //                        }
                    //                    }

                    //                    CurrentRow = int.Parse(rowCache["RowNo"].ToString());
                    //                    RowQty = rowQty;

                    //                    if (RowQty != 0)
                    //                        SetItem("Next");

                    //                    var Rowtask = connection.GetRowDataSN(rowCache["受注番号"].ToString()); // 20210226
                    //                    if (Rowtask != null)
                    //                    {
                    //                        bool flag = false;
                    //                        foreach (var r in Rowtask)
                    //                        {
                    //                            if (r["回答名"].ToString().Contains("#"))
                    //                                flag = true;
                    //                        }
                    //                        if (flag)
                    //                            SetRowItem(Rowtask);
                    //                        else
                    //                        {// 20220330
                    //                            if (Rowitems.Count > 0)
                    //                                Rowitems.Clear();
                    //                        }
                    //                    }
                    //                    else
                    //                    {// 20220330
                    //                        if (Rowitems.Count > 0)
                    //                            Rowitems.Clear();
                    //                    }

                    //                    if (ProcessNumber == "0" && processnumbak == "") // 20201211
                    //                    {
                    //                        backColorForProcessNumber = Color.Lime;
                    //                        ItemBackGroundColorName = Color.Lime;
                    //                    }
                    //                    else
                    //                    {
                    //                        backColorForProcessNumber = Color.White;
                    //                        ItemBackGroundColorName = Color.White;
                    //                    }
                    //                }
                    //                // 明細一覧を更新
                    //                Device.BeginInvokeOnMainThread(async () =>
                    //                {
                    //                    // 明細が見つからない場合
                    //                    if (rowCache == null) // 20200227
                    //                    {
                    //                        // 長いバイブレーション
                    //                        Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                    //                        if (CrossConnectivity.Current.IsConnected)
                    //                        {
                    //                            if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    //                            {
                    //                                await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                    //                                ClearResult();
                    //                                aviodBarcodeChanging = true;
                    //                            }
                    //                            else
                    //                                MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                    //                        }
                    //                        else
                    //                            MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                    //                        return;

                    //                    }

                    //                    else
                    //                    {
                    //                        // 確認バイブレーション
                    //                        Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                    //                    }

                    //                });
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                    //    }
                    //}
                    //else
                    //{
                    //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                    //}
                    #endregion
                }
            }
            catch (NotSupportedException)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    {
                        await Page.DisplayAlert("重複", "JANコードが重複して登録されています。", "OK");
                    }
                    else
                    {
                        await MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                    }
                });
                processing = false;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    {
                        await Page.DisplayAlert("エラー", "エラーが発生しました。\n" + ex.Message, "OK");
                    }
                    else
                    {
                        await MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                    }
                });
                processing = false;
            }
            finally
            {
                processing = false;

                // 入力種別を初期化
                barcodeInputType = BarcodeInputType.Unknown;
            }

            return true;
        }

        /// <summary>
        ///     戻るボタンコマンド
        /// </summary>
        public int clickpre = 0; // 20201028
        public ICommand PrevCommand
        {
            get => new Command(() =>
            {
                clickmsg = 0;
                clickpre++;
                if (clickpre == 2 && Items.Count != 0)
                {
                    clickpre = 0;
                    nextclick = 0;
                    if (rowQty == 0 || rowQty == 1) // 20201020 TTW
                        return;
                    //else if (Items[0].ShippingQty > 0) // 20201110
                    //{
                    //    Page.DisplayAlert("", "出荷数を入力しているので登録してください！", "YES");
                    //    return;
                    //}
                    var row = CurrentRow;
                    if (row != 0)
                        CurrentRow = row - 1;
                    GetRow(CurrentRow, "Do");

                }
                #region
                //if (CrossConnectivity.Current.IsConnected)
                //{
                //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                //    {
                //        clickmsg = 0;
                //        clickpre++;
                //        if (clickpre == 2 && Items.Count != 0)
                //        {
                //            clickpre = 0;
                //            nextclick = 0;
                //            if (rowQty == 0 || rowQty == 1) // 20201020 TTW
                //                return;
                //            //else if (Items[0].ShippingQty > 0) // 20201110
                //            //{
                //            //    Page.DisplayAlert("", "出荷数を入力しているので登録してください！", "YES");
                //            //    return;
                //            //}
                //            var row = CurrentRow;
                //            if (row != 0)
                //                CurrentRow = row - 1;
                //            GetRow(CurrentRow, "Do");

                //        }
                //    }
                //    else
                //    {
                //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                //    }
                //}
                //else
                //{
                //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                //}
                #endregion
            });
        }

        public int clickreg = 0, clickmsg = 0; // 20201028

        public ICommand RegisterCommand // 20201103_2 20201104
        {
            get => new Command(async () =>
            {
                clickreg++;
                clickmsg++;
                if (clickmsg > 2)
                {
                    clickreg = 0;
                    clickmsg = 0;
                    return;
                }
                if (clickreg == 2 && clickmsg == 2 && Items.Count != 0)
                {
                    //await Page.DisplayAlert("", "この店の検品はおわりです！", "OK"); //20220315

                    if ((Items[0].ShippingQty != Items[0].OrderedQty) && Items[0].Checked == false) // 20201118
                    {
                        await Page.DisplayAlert("", "受注数と出荷数が違います！\n再度確認して数量が違うときはチェックボタンを押してください。", "YES");
                        clickreg = 0; clickmsg = 0;
                        return;
                    }
                    else if (Items[0].ShippingQty >= 1 && Items[0].StoredQty <= 0)
                    {
                        bool x = await ConfirmMsg();
                        if (x == false)
                        { clickreg = 0; clickmsg = 0; return; }
                        else
                        {
                            if (backgroundcolorA == Color.Red) // 20201022 TTW
                            {
                                if (!Save())
                                    return;
                                else
                                {
                                    var stackOrderedDate = OrderedDate;
                                    var stackSellingDate = SellingDate;
                                    var stackCustomerCode = CustomerCode;
                                    btnExiclick = 0;
                                    nextclick = 0;
                                    clickreg = 0;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    SellingDate = stackSellingDate;
                                    CustomerCode = stackCustomerCode;
                                    FocusLocationNumber();
                                    return;
                                }
                            }
                            if (!Save())
                                return;
                            btnExiclick = 0;//20201017
                            nextclick = 0;
                            //clickreg = 0;
                            pushRegisterCount++;
                            if (rowQty == 0)
                                return;
                            var row = CurrentRow + 1;
                            if (row <= rowQty)
                            {
                                //CurrentRow = row; // 20220419
                                // await Page.DisplayAlert("", "確定を3回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                                clickreg = 0; //clickmsg = 0;
                                if (backgroundColor2Day == Color.Red) // 20201028_1
                                    GetRow(row, "Next2day");
                                else
                                    GetRow(row, "Next"); // 20200915 added "Next"                          
                                return;
                            }
                            else //20201104_2
                            {
                                clickreg = 0;
                                var connection = SqlServer.Connect();
                                int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                                if (rowcount == 0) //20201109
                                {
                                    await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                    btnExiclick = 0;
                                    nextclick = 0;
                                    clickB = 0;
                                    var stackOrderedDate = OrderedDate;
                                    var stackCustomerCode = CustomerCode;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    CustomerCode = stackCustomerCode;
                                    //FocusCustomerCode();
                                    FocusDisplayCondi();
                                    return;
                                }
                                else
                                {
                                    var stackOrderedDate = OrderedDate;
                                    var stackCustomerCode = CustomerCode;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    CustomerCode = stackCustomerCode;
                                    await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
                                    末検品があります。絞込みを押すと末検品の
                                    データが順に表示します。終わりを押すとこ
                                    の店の検品は終わります.", "絞込");
                                    processing = false; // 20201105
                                    aviodBarcodeChanging = false;
                                    runningQuery = true;
                                    SelectWithCondition();
                                    return;//20201105                                         
                                }
                            }
                        }
                    }
                    else
                    {
                        if (backgroundcolorA == Color.Red) // 20201022 TTW
                        {
                            if (!Save())
                                return;
                            else
                            {
                                var stackOrderedDate = OrderedDate;
                                var stackSellingDate = SellingDate;
                                var stackCustomerCode = CustomerCode;
                                btnExiclick = 0;
                                nextclick = 0;
                                clickreg = 0;// clickmsg = 0;
                                ClearResult();
                                OrderedDate = stackOrderedDate;
                                SellingDate = stackSellingDate;
                                CustomerCode = stackCustomerCode;
                                FocusLocationNumber();
                                return;
                            }
                        }
                        if (!Save())
                        {
                            return;
                        }
                        else
                        {
                            btnExiclick = 0;//20201017
                            nextclick = 0;
                            //clickreg = 0;
                            pushRegisterCount++;
                            if (rowQty == 0)
                                return;
                            var row = CurrentRow + 1;
                            if (row <= rowQty)
                            {
                                CurrentRow = row;
                                //await Page.DisplayAlert("", "確定を２回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                                clickreg = 0;// clickmsg = 0;
                                if (backgroundColor2Day == Color.Red) // 20201028_1
                                    GetRow(CurrentRow, "Next2day");
                                else
                                    GetRow(CurrentRow, "Next"); // 20200915 added "Next"                          
                                return;
                            }
                            else //20201104_2
                            {
                                var connection = SqlServer.Connect();
                                int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                                if (rowcount == 0) //20201109
                                {
                                    await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                    btnExiclick = 0;
                                    nextclick = 0;
                                    clickB = 0;
                                    var stackOrderedDate = OrderedDate;
                                    var stackCustomerCode = CustomerCode;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    CustomerCode = stackCustomerCode;
                                    //FocusCustomerCode();
                                    FocusDisplayCondi();
                                    return;
                                }
                                else
                                {
                                    var stackOrderedDate = OrderedDate;
                                    var stackCustomerCode = CustomerCode;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    CustomerCode = stackCustomerCode;
                                    await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
                                    末検品があります。絞込みを押すと末検品の
                                    データが順に表示します。終わりを押すとこ
                                    の店の検品は終わります.", "絞込");
                                    //if (confirm)
                                    //{
                                    processing = false; // 20201105
                                    aviodBarcodeChanging = false;
                                    runningQuery = true;
                                    SelectWithCondition();
                                    return;//20201105

                                }
                            }
                        }
                    }
                }
                #region
                //                if (CrossConnectivity.Current.IsConnected)
                //                {
                //                    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                //                    {
                //                        clickreg++;
                //                        clickmsg++;
                //                        if (clickmsg > 2)
                //                        {
                //                            clickreg = 0;
                //                            clickmsg = 0;
                //                            return;
                //                        }
                //                        if (clickreg == 2 && clickmsg == 2 && Items.Count != 0)
                //                        {
                //                            //await Page.DisplayAlert("", "この店の検品はおわりです！", "OK"); //20220315

                //                            if ((Items[0].ShippingQty != Items[0].OrderedQty) && Items[0].Checked == false) // 20201118
                //                            {
                //                                await Page.DisplayAlert("", "受注数と出荷数が違います！\n再度確認して数量が違うときはチェックボタンを押してください。", "YES");
                //                                clickreg = 0; clickmsg = 0;
                //                                return;
                //                            }
                //                            else if (Items[0].ShippingQty >= 1 && Items[0].StoredQty <= 0)
                //                            {
                //                                bool x = await ConfirmMsg();
                //                                if (x == false)
                //                                { clickreg = 0; clickmsg = 0; return; }
                //                                else
                //                                {
                //                                    if (backgroundcolorA == Color.Red) // 20201022 TTW
                //                                    {
                //                                        if (!Save())
                //                                            return;
                //                                        else
                //                                        {
                //                                            var stackOrderedDate = OrderedDate;
                //                                            var stackSellingDate = SellingDate;
                //                                            var stackCustomerCode = CustomerCode;
                //                                            btnExiclick = 0;
                //                                            nextclick = 0;
                //                                            clickreg = 0;
                //                                            ClearResult();
                //                                            OrderedDate = stackOrderedDate;
                //                                            SellingDate = stackSellingDate;
                //                                            CustomerCode = stackCustomerCode;
                //                                            FocusLocationNumber();
                //                                            return;
                //                                        }
                //                                    }
                //                                    if (!Save())
                //                                        return;
                //                                    btnExiclick = 0;//20201017
                //                                    nextclick = 0;
                //                                    //clickreg = 0;
                //                                    pushRegisterCount++;
                //                                    if (rowQty == 0)
                //                                        return;
                //                                    var row = CurrentRow + 1;
                //                                    if (row <= rowQty)
                //                                    {
                //                                        //CurrentRow = row; // 20220419
                //                                        // await Page.DisplayAlert("", "確定を3回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                //                                        clickreg = 0; //clickmsg = 0;
                //                                        if (backgroundColor2Day == Color.Red) // 20201028_1
                //                                            GetRow(row, "Next2day");
                //                                        else
                //                                            GetRow(row, "Next"); // 20200915 added "Next"                          
                //                                        return;
                //                                    }
                //                                    else //20201104_2
                //                                    {
                //                                        clickreg = 0;
                //                                        var connection = SqlServer.Connect();
                //                                        int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                //                                        if (rowcount == 0) //20201109
                //                                        {
                //                                            await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                //                                            btnExiclick = 0;
                //                                            nextclick = 0;
                //                                            clickB = 0;
                //                                            var stackOrderedDate = OrderedDate;
                //                                            var stackCustomerCode = CustomerCode;
                //                                            ClearResult();
                //                                            OrderedDate = stackOrderedDate;
                //                                            CustomerCode = stackCustomerCode;
                //                                            //FocusCustomerCode();
                //                                            FocusDisplayCondi();
                //                                            return;
                //                                        }
                //                                        else
                //                                        {
                //                                            var stackOrderedDate = OrderedDate;
                //                                            var stackCustomerCode = CustomerCode;
                //                                            ClearResult();
                //                                            OrderedDate = stackOrderedDate;
                //                                            CustomerCode = stackCustomerCode;
                //                                            await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
                //末検品があります。絞込みを押すと末検品の
                //データが順に表示します。終わりを押すとこ
                //の店の検品は終わります.", "絞込");
                //                                            processing = false; // 20201105
                //                                            aviodBarcodeChanging = false;
                //                                            runningQuery = true;
                //                                            SelectWithCondition();
                //                                            return;//20201105                                         
                //                                        }
                //                                    }
                //                                }
                //                            }
                //                            else
                //                            {
                //                                if (backgroundcolorA == Color.Red) // 20201022 TTW
                //                                {
                //                                    if (!Save())
                //                                        return;
                //                                    else
                //                                    {
                //                                        var stackOrderedDate = OrderedDate;
                //                                        var stackSellingDate = SellingDate;
                //                                        var stackCustomerCode = CustomerCode;
                //                                        btnExiclick = 0;
                //                                        nextclick = 0;
                //                                        clickreg = 0;// clickmsg = 0;
                //                                        ClearResult();
                //                                        OrderedDate = stackOrderedDate;
                //                                        SellingDate = stackSellingDate;
                //                                        CustomerCode = stackCustomerCode;
                //                                        FocusLocationNumber();
                //                                        return;
                //                                    }
                //                                }
                //                                if (!Save())
                //                                {
                //                                    return;
                //                                }
                //                                else
                //                                {
                //                                    btnExiclick = 0;//20201017
                //                                    nextclick = 0;
                //                                    //clickreg = 0;
                //                                    pushRegisterCount++;
                //                                    if (rowQty == 0)
                //                                        return;
                //                                    var row = CurrentRow + 1;
                //                                    if (row <= rowQty)
                //                                    {
                //                                        CurrentRow = row;
                //                                        //await Page.DisplayAlert("", "確定を２回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                //                                        clickreg = 0;// clickmsg = 0;
                //                                        if (backgroundColor2Day == Color.Red) // 20201028_1
                //                                            GetRow(CurrentRow, "Next2day");
                //                                        else
                //                                            GetRow(CurrentRow, "Next"); // 20200915 added "Next"                          
                //                                        return;
                //                                    }
                //                                    else //20201104_2
                //                                    {
                //                                        var connection = SqlServer.Connect();
                //                                        int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                //                                        if (rowcount == 0) //20201109
                //                                        {
                //                                            await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                //                                            btnExiclick = 0;
                //                                            nextclick = 0;
                //                                            clickB = 0;
                //                                            var stackOrderedDate = OrderedDate;
                //                                            var stackCustomerCode = CustomerCode;
                //                                            ClearResult();
                //                                            OrderedDate = stackOrderedDate;
                //                                            CustomerCode = stackCustomerCode;
                //                                            //FocusCustomerCode();
                //                                            FocusDisplayCondi();
                //                                            return;
                //                                        }
                //                                        else
                //                                        {
                //                                            var stackOrderedDate = OrderedDate;
                //                                            var stackCustomerCode = CustomerCode;
                //                                            ClearResult();
                //                                            OrderedDate = stackOrderedDate;
                //                                            CustomerCode = stackCustomerCode;
                //                                            await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
                //末検品があります。絞込みを押すと末検品の
                //データが順に表示します。終わりを押すとこ
                //の店の検品は終わります.", "絞込");
                //                                            //if (confirm)
                //                                            //{
                //                                            processing = false; // 20201105
                //                                            aviodBarcodeChanging = false;
                //                                            runningQuery = true;
                //                                            SelectWithCondition();
                //                                            return;//20201105

                //                                        }
                //                                    }
                //                                }
                //                            }
                //                        }
                //                    }
                //                    else
                //                    {
                //                        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                //                    }
                //                }
                //                else
                //                {
                //                    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                //                }
                #endregion
            });
        }
        public ICommand RegisterCommandold // 20201103_2 20201104
        {
            get => new Command(async () =>
            {
                clickreg++;
                clickmsg++;
                if (clickmsg == 3)
                {
                    await Page.DisplayAlert("", "確定を3回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                    clickmsg = 0; clickreg = 0;
                    return;
                }
                else if (clickreg == 2)
                {
                    if ((Items[0].ShippingQty != Items[0].OrderedQty) && Items[0].Checked == false) // 20201118
                    {
                        await Page.DisplayAlert("", "受注数と出荷数が違います！\n再度確認して数量が違うときはチェックボタンを押してください。", "YES");
                        clickreg = 0;
                        return;
                    }
                    if (Items[0].ShippingQty >= 1 && Items[0].StoredQty <= 0)
                    {
                        bool x = await ConfirmMsg();
                        if (x == false)
                        { clickreg = 0; return; }
                        else
                        {
                            if (backgroundcolorA == Color.Red) // 20201022 TTW
                            {
                                if (!Save())
                                    return;
                                else
                                {
                                    var stackOrderedDate = OrderedDate;
                                    var stackSellingDate = SellingDate;
                                    var stackCustomerCode = CustomerCode;
                                    btnExiclick = 0;
                                    nextclick = 0;
                                    clickreg = 0;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    SellingDate = stackSellingDate;
                                    CustomerCode = stackCustomerCode;
                                    FocusLocationNumber();
                                    return;
                                }
                            }
                            if (!Save())
                                return;
                            btnExiclick = 0;//20201017
                            nextclick = 0;
                            clickreg = 0;
                            pushRegisterCount++;
                            if (rowQty == 0)
                                return;
                            var row = CurrentRow + 1;
                            if (row <= rowQty)
                            {
                                CurrentRow = row;
                                //await Page.DisplayAlert("", "確定を3回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                                //clickreg = 0;
                                if (backgroundColor2Day == Color.Red) // 20201028_1
                                    GetRow(CurrentRow, "Next2day");
                                else
                                    GetRow(CurrentRow, "Next"); // 20200915 added "Next"                          
                                return;
                            }
                            else //20201104_2
                            {
                                clickreg = 0;
                                var connection = SqlServer.Connect();
                                int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                                if (rowcount == 0) //20201109
                                {
                                    await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                    btnExiclick = 0;
                                    nextclick = 0;
                                    clickB = 0;
                                    var stackOrderedDate = OrderedDate;
                                    var stackCustomerCode = CustomerCode;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    CustomerCode = stackCustomerCode;
                                    //FocusCustomerCode();
                                    FocusDisplayCondi();
                                    return;
                                }
                                else
                                {
                                    var stackOrderedDate = OrderedDate;
                                    var stackCustomerCode = CustomerCode;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    CustomerCode = stackCustomerCode;
                                    await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
末検品があります。絞込みを押すと末検品の
データが順に表示します。終わりを押すとこ
の店の検品は終わります.", "絞込");
                                    //if (confirm)
                                    //{
                                    processing = false; // 20201105
                                    aviodBarcodeChanging = false;
                                    runningQuery = true;
                                    SelectWithCondition();
                                    return;//20201105
                                           // }
                                           //else
                                           // {
                                           // CustomerCode = "";
                                           // FocusCustomerCode();
                                           // return;
                                           //}

                                }
                            }
                        }
                    }
                    else
                    {
                        if (backgroundcolorA == Color.Red) // 20201022 TTW
                        {
                            if (!Save())
                                return;
                            else
                            {
                                var stackOrderedDate = OrderedDate;
                                var stackSellingDate = SellingDate;
                                var stackCustomerCode = CustomerCode;
                                btnExiclick = 0;
                                nextclick = 0;
                                clickreg = 0;
                                ClearResult();
                                OrderedDate = stackOrderedDate;
                                SellingDate = stackSellingDate;
                                CustomerCode = stackCustomerCode;
                                FocusLocationNumber();
                                return;
                            }
                        }
                        if (!Save())
                            return;

                        btnExiclick = 0;//20201017
                        nextclick = 0;
                        clickreg = 0;
                        pushRegisterCount++;
                        if (rowQty == 0)
                            return;
                        var row = CurrentRow + 1;
                        if (row <= rowQty)
                        {
                            CurrentRow = row;
                            //await Page.DisplayAlert("", "確定を２回以上押しています！\n Yesを押すと次のデータが表示します！", "YES");
                            //clickreg = 0;
                            if (backgroundColor2Day == Color.Red) // 20201028_1
                                GetRow(CurrentRow, "Next2day");
                            else
                                GetRow(CurrentRow, "Next"); // 20200915 added "Next"                          
                            return;
                        }
                        else //20201104_2
                        {
                            var connection = SqlServer.Connect();
                            int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                            if (rowcount == 0) //20201109
                            {
                                await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                btnExiclick = 0;
                                nextclick = 0;
                                clickB = 0;
                                var stackOrderedDate = OrderedDate;
                                ClearResult();
                                OrderedDate = stackOrderedDate;
                                //FocusCustomerCode();
                                FocusDisplayCondi();
                                return;
                            }
                            else
                            {
                                var stackOrderedDate = OrderedDate;
                                var stackCustomerCode = CustomerCode;
                                ClearResult();
                                OrderedDate = stackOrderedDate;
                                CustomerCode = stackCustomerCode;
                                await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
末検品があります。絞込みを押すと末検品の
データが順に表示します。終わりを押すとこ
の店の検品は終わります.", "絞込");
                                //if (confirm)
                                //{
                                processing = false; // 20201105
                                aviodBarcodeChanging = false;
                                runningQuery = true;
                                SelectWithCondition();
                                return;//20201105
                                       // }
                                       //else
                                       // {
                                       // CustomerCode = "";
                                       // FocusCustomerCode();
                                       // return;
                                       //}
                            }
                        }
                    }
                }
            });
        }
        /// <summary>
        ///     次へボタンコマンド
        /// </summary>
        public int nextclick = 0;
        public ICommand NextCommand
        {
            get => new Command(async () =>
            {
                clickmsg = 0; // 20201118_1
                nextclick++;
                if (nextclick == 3 && Items.Count != 0)
                {
                    if (rowQty == 0)
                        return;
                    else if (Items[0].ShippingQty > 0) // 20201110
                    {
                        await Page.DisplayAlert("", "出荷数を入力しているので登録してください！", "YES");
                        return;
                    }
                    else if (backgroundcolorA == Color.Red) // 20201022 TTW
                    {
                        if (Items[0].ShippingQty >= 1 && Items[0].StoredQty <= 0)
                        {
                            bool x = await ConfirmMsg();
                            if (x == false)
                            {
                                nextclick = 0; return;
                            }
                            else
                            {
                                if (!Save())
                                    return;
                                else
                                {
                                    var stackOrderedDate = OrderedDate;
                                    var stackSellingDate = SellingDate;
                                    var stackCustomerCode = CustomerCode;
                                    btnExiclick = 0;
                                    nextclick = 0;
                                    ClearResult();
                                    OrderedDate = stackOrderedDate;
                                    SellingDate = stackSellingDate;
                                    CustomerCode = stackCustomerCode;
                                    FocusLocationNumber();
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        var row = CurrentRow + 1;
                        if (row <= rowQty)//20200615
                        {
                            btnExiclick = 0;//20201017
                            nextclick = 0;
                            //CurrentRow = row; //20220419
                            if (backgroundColor2Day == Color.Red) // 20201028_1
                                GetRow(row, "Next2day");
                            else if (backgroundColorDollar == Color.Red) //20220317                                                                         
                                GetRow(row, "$Dis");
                            else if (backgroundColorInspe == Color.Red) // 20220408
                                GetRow(row, "Inspe");
                            else
                                GetRow(row, "Next"); // 20200915 added "Next"
                        }
                        else //20201104_2
                        {
                            var connection = SqlServer.Connect();
                            int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                            if (rowcount == 0) // 20201109
                            {
                                await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                btnExiclick = 0;
                                nextclick = 0;
                                clickB = 0;
                                var stackOrderedDate = OrderedDate;
                                var stackCustomerCode = CustomerCode;
                                ClearResult();
                                OrderedDate = stackOrderedDate;
                                CustomerCode = stackCustomerCode;
                                //FocusCustomerCode();
                                FocusDisplayCondi();
                                return;
                            }
                            else
                            {
                                var stackOrderedDate = OrderedDate;
                                var stackCustomerCode = CustomerCode;
                                ClearResult();
                                OrderedDate = stackOrderedDate;
                                CustomerCode = stackCustomerCode;
                                await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
                                末検品があります。絞込みを押すと末検品の
                                データが順に表示します。終わりを押すとこ
                                の店の検品は終わります.", "絞込");
                                //if (confirm)
                                //{
                                processing = false; // 20201105
                                aviodBarcodeChanging = false;
                                runningQuery = true;
                                SelectWithCondition();
                                return;//20201105
                                       // }
                                       //else
                                       // {
                                       // CustomerCode = "";
                                       // FocusCustomerCode();
                                       // return;
                                       //}
                            }
                        }
                    }
                }

                #region
                //                if (CrossConnectivity.Current.IsConnected)
                //                {
                //                    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                //                    {
                //                        clickmsg = 0; // 20201118_1
                //                        nextclick++;
                //                        if (nextclick == 3 && Items.Count != 0)
                //                        {
                //                            if (rowQty == 0)
                //                                return;
                //                            else if (Items[0].ShippingQty > 0) // 20201110
                //                            {
                //                                await Page.DisplayAlert("", "出荷数を入力しているので登録してください！", "YES");
                //                                return;
                //                            }
                //                            else if (backgroundcolorA == Color.Red) // 20201022 TTW
                //                            {
                //                                if (Items[0].ShippingQty >= 1 && Items[0].StoredQty <= 0)
                //                                {
                //                                    bool x = await ConfirmMsg();
                //                                    if (x == false)
                //                                    {
                //                                        nextclick = 0; return;
                //                                    }
                //                                    else
                //                                    {
                //                                        if (!Save())
                //                                            return;
                //                                        else
                //                                        {
                //                                            var stackOrderedDate = OrderedDate;
                //                                            var stackSellingDate = SellingDate;
                //                                            var stackCustomerCode = CustomerCode;
                //                                            btnExiclick = 0;
                //                                            nextclick = 0;
                //                                            ClearResult();
                //                                            OrderedDate = stackOrderedDate;
                //                                            SellingDate = stackSellingDate;
                //                                            CustomerCode = stackCustomerCode;
                //                                            FocusLocationNumber();
                //                                            return;
                //                                        }
                //                                    }
                //                                }
                //                            }
                //                            else
                //                            {
                //                                var row = CurrentRow + 1;
                //                                if (row <= rowQty)//20200615
                //                                {
                //                                    btnExiclick = 0;//20201017
                //                                    nextclick = 0;
                //                                    //CurrentRow = row; //20220419
                //                                    if (backgroundColor2Day == Color.Red) // 20201028_1
                //                                        GetRow(row, "Next2day");
                //                                    else if (backgroundColorDollar == Color.Red) //20220317                                                                         
                //                                        GetRow(row, "$Dis");
                //                                    else if (backgroundColorInspe == Color.Red) // 20220408
                //                                        GetRow(row, "Inspe");
                //                                    else
                //                                        GetRow(row, "Next"); // 20200915 added "Next"
                //                                }
                //                                else //20201104_2
                //                                {
                //                                    var connection = SqlServer.Connect();
                //                                    int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                //                                    if (rowcount == 0) // 20201109
                //                                    {
                //                                        await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                //                                        btnExiclick = 0;
                //                                        nextclick = 0;
                //                                        clickB = 0;
                //                                        var stackOrderedDate = OrderedDate;
                //                                        var stackCustomerCode = CustomerCode;
                //                                        ClearResult();
                //                                        OrderedDate = stackOrderedDate;
                //                                        CustomerCode = stackCustomerCode;
                //                                        //FocusCustomerCode();
                //                                        FocusDisplayCondi();
                //                                        return;
                //                                    }
                //                                    else
                //                                    {
                //                                        var stackOrderedDate = OrderedDate;
                //                                        var stackCustomerCode = CustomerCode;
                //                                        ClearResult();
                //                                        OrderedDate = stackOrderedDate;
                //                                        CustomerCode = stackCustomerCode;
                //                                        await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
                //末検品があります。絞込みを押すと末検品の
                //データが順に表示します。終わりを押すとこ
                //の店の検品は終わります.", "絞込");
                //                                        //if (confirm)
                //                                        //{
                //                                        processing = false; // 20201105
                //                                        aviodBarcodeChanging = false;
                //                                        runningQuery = true;
                //                                        SelectWithCondition();
                //                                        return;//20201105
                //                                               // }
                //                                               //else
                //                                               // {
                //                                               // CustomerCode = "";
                //                                               // FocusCustomerCode();
                //                                               // return;
                //                                               //}
                //                                    }
                //                                }
                //                            }

                //                        }
                //                    }
                //                    else
                //                    {
                //                        await MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                //                    }
                //                }
                //                else
                //                {
                //                    await MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                //                }
                #endregion
            });
        }

        private async Task<bool> ConfirmMsg() // added by TTW 20201103_2
        {
            bool msg = false;
            msg = await Page.DisplayAlert("在庫がありません？", "本当に売上を登録しますか？", "YES", "NO");
            return msg;
        }

        public int clickAB = 0, clickab = 0; // 20201028
        public ICommand ClearAB
        {
            get => new Command(() =>
            {
                clickab++;
                if (clickab == 2)
                {
                    clickAB++;
                    var stackOrderedDate = OrderedDate;
                    var stackSellingDate = SellingDate;
                    var stackCustomerCode = CustomerCode;
                    btnExiclick = 0;
                    nextclick = 0;
                    clickab = 0; // 20201028
                    ClearResult();

                    OrderedDate = stackOrderedDate;
                    SellingDate = stackSellingDate;
                    CustomerCode = stackCustomerCode;

                    /// 棚番へ
                    FocusLocationNumber();
                    if (clickAB % 2 == 0)
                        BackgroundColorA = Color.Pink;
                    else
                        BackgroundColorA = Color.Red; // 20201022 TTW
                }
            });
        }
        public Color BackgroundColorA // 20201022 TTW
        {
            get => backgroundcolorA;
            set
            {
                backgroundcolorA = value;
                OnPropertyChanged();
            }
        }


        public Color BackgroundColor2Day // 20201028_1
        {
            get => backgroundColor2Day;
            set
            {
                backgroundColor2Day = value;
                OnPropertyChanged();
            }
        }

        public int click2day = 0, clickday = 0; // 20201028_1

        public ICommand Day2Command // 20201028_1
        {
            get => new Command(() =>
            {
                click2day++;
                if (click2day == 2)
                {
                    clickday++;
                    if (clickday % 2 == 0)
                    {
                        BackgroundColor2Day = Color.Orange;
                        if (Items.Count != 0) // 20201109
                            Items[0].IsVisibleflag = false;//20201106_2
                    }
                    else
                    {
                        BackgroundColor2Day = Color.Red;
                        if (Items.Count != 0)// 20201109
                            Items[0].IsVisibleflag = true;//20201106_2                       
                    }
                    //if (Items.Count != 0)// 20201111
                    //{
                    //    SelectForDay2(); 
                    //}                    
                    click2day = 0; // 20201109
                    nextclick = 0;
                    return;
                }
            });
        }
        /// <summary>
        /// クリアA：カーソルは得意先へ飛ぶ。（棚番より下をクリアする、得意先はクリアしない）
        /// </summary>
        public int clickA = 0; //20201028
        public ICommand ClearA
        {
            get => new Command(() =>
            {
                clickA++;
                if (clickA == 2)
                {
                    var stackCustomerCode = CustomerCode;
                    btnExiclick = 0;
                    nextclick = 0;
                    ClearResult();
                    CustomerCode = stackCustomerCode;
                    FocusCustomerCode();
                }
            });
        }
        /// <summary>
        /// クリアB：カーソルは得意先に飛ぶ。（棚番より下をクリアする、得意先もクリアする）
        /// </summary>
        public int clickB = 0; // 20201028
        public ICommand ClearB => new Command(async () =>
        {
            clickB++;
            if (clickB == 2)
            {
                bool x = await GetMsg();// added by TTW 20200228
                if (x == false)
                {
                    clickB = 0;// 20201028
                    return;
                }
                else
                {
                    btnExiclick = 0; // 20201007
                    nextclick = 0;
                    clickB = 0;// 20201028
                    var stackOrderedDate = OrderedDate;
                    var stackSellingDate = SellingDate;
                    ClearResult();
                    OrderedDate = stackOrderedDate;
                    SellingDate = stackSellingDate;
                    /// 得意先へ
                    //FocusCustomerCode();
                    FocusDisplayCondi();
                }
            }
        });
        private async Task<bool> GetMsg() // added by TTW 20200228
        {
            bool msg = false;
            msg = await Page.DisplayAlert("", "得意先も消しますか？", "OK", "NO");
            return msg;
        }

        /// <summary>
        /// クリアC：カーソルは売上日に飛ぶ、（得意先より下をクリアする、得意先もクリアする）
        /// </summary>
        public ICommand ClearC
        {
            get => new Command(() =>
            {
                ClearResult();
                btnExiclick = 0; //20201007
                nextclick = 0;
                // FocusCustomerCode();
            });
        }

        private void SetItemold(string cond)
        {
            SetMainView(rowCache);
            if (rowCache != null)
            {
                ShippingQty_Count = 0;
                ShippingQty_Count_R = 0;
                var localStoredQty = rowCache["在庫数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["在庫数"].ToString());//在庫数
                var localOrderedQty = rowCache["受注数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["受注数"].ToString());
                var localShippingQty = rowCache["総検品数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["総検品数"].ToString());
                bool localChecked = rowCache["チェック"] is DBNull ? false : (bool)rowCache["チェック"];
                bool localCheckedFlag = rowCache["完了フラグ"] is DBNull ? false : (bool)rowCache["完了フラグ"]; // 20201103
                var localOrderedResting = rowCache["OrderedResting"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["OrderedResting"].ToString());//発注残
                var localLatestOrderedQty = rowCache["LatestOrderedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["LatestOrderedQty"].ToString()); // R2C0
                var localStoredQtyRightNow = rowCache["StoredQtyRightNow"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["StoredQtyRightNow"].ToString());//R2C1
                var localCalculatedQty = rowCache["CalculatedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CalculatedQty"].ToString()); // 20201119 R2C2
                var localCurrentWareHouse = rowCache["CurrentWareHouse"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CurrentWareHouse"].ToString()); // 20201218
                var localRowID = rowCache["連番"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["連番"].ToString()); // 20200427 

                int? SumVal = 0, 現在在庫数 = 0, 受注残数 = 0;  // 20201119 20201218 
                int 総検品数 = 0;
                int SumInspecton = 0;   //20210910
                using (var connection = SqlServer.Connect())
                {
                    Task<int> task = Task.Run(() =>
                    {
                        return connection.SumInspedtedSN(rowCache["受注番号"].ToString(), rowCache["受注行"].ToString()); // // 20210224
                        //return connection.SumInspedted(rowCache["商品コード"].ToString(), (DateTime)rowCache["受注日"], rowCache["得意先コード"].ToString()); // 20211005
                    });
                    総検品数 = task.Result;

                    DataRow task1 = connection.InventoryGetDataSN(rowCache["受注日"].ToString(), rowCache["商品コード"].ToString());
                    if (task1 != null)
                        SumVal = (int?)decimal.Parse(task1["Val"].ToString());

                    DataRow task2 = connection.GetDataFromMaster(rowCache["受注日"].ToString(), rowCache["得意先コード"].ToString(), rowCache["商品コード"].ToString());
                    if (task2 != null)
                    {
                        現在在庫数 = (int?)decimal.Parse(task2["現在在庫数"].ToString());
                        受注残数 = (int?)decimal.Parse(task2["受注残数"].ToString());
                    }
                    Task<int> tasksum = Task.Run(() =>
                    {
                        return connection.SumInspedtedbtJAN(JAN); // // 20210224
                    });
                    SumInspecton = tasksum.Result;
                }

                var shipqty = localStoredQtyRightNow - 受注残数; // 20201221  20201230 - 総検品数            (現在在庫数 - 受注残数) + SumVal - 総検品数; //
                shipqty = shipqty - 総検品数;    //20211206                                // var storeqty = 現在在庫数 - 総検品数; //localStoredQtyRightNow - 総検品数; // 20201221 在庫数
                var storeqty = 現在在庫数;// 20211015 - 総検品数; // 20211005  ; // 20210224
                localShippingQty = 総検品数; // 20210224

                if (localOrderedQty <= localShippingQty && cond == "Next") // 20211015
                {
                    GetRow(CurrentRow + 1, "Next");
                }
                else
                {
                    var item = new EditShelfNumberItemViewModel(this)
                    {
                        // StoredQty = 現在在庫数 - 総検品数,
                        StoredQty = storeqty == 0 ? null : storeqty, // 20211005 localStoredQtyRightNow - SumInspecton, //20211011
                        OrderedQty = localOrderedQty,
                        ShippableQty = shipqty  == 0 ? null : shipqty , //20211011 - SumInspecton) 20211015
                        ShippableQtyTextColor = shipqty < 0 ? Color.Red : Color.Black,      // 20201103_1
                        CalculatedQtyTextColor = localCalculatedQty < 0 ? Color.Red : Color.Black,    // 20201103_1                    
                        ShippingQty = localShippingQty,
                        Checked = localChecked,
                        CheckedFlag = localCheckedFlag, // 20201103 for 完了フラグ
                        OrderedResting = localOrderedResting, //発注残
                        LatestOrderedQty = "("+localLatestOrderedQty.ToString() , //== 0 ? null : localLatestOrderedQty, // 20211011
                        StoredQtyRightNow = localCurrentWareHouse,// == 0 ? null : localCurrentWareHouse, //20211011
                        CalculatedQty = localCalculatedQty.ToString() + ")",// == 0 ? null : localCalculatedQty, // 20211011
                        RowId = int.Parse(localRowID.ToString()), // 20200427   
                        IsVisibleflag = BackgroundColor2Day == Color.Red ? true : false,//20201106_2
                        InspectedLabel = localShippingQty >= 1 ? "検品済！" : "",
                        BackgroundColorInsLabel = localShippingQty >= 1 ? Color.Red : Color.White, // 20201110
                        ShippingQtyBorderColor = localShippingQty > 0 ? Color.Red : Color.Black,
                        ShippingQtyBackgroundColor = localShippingQty > 0 ? Color.Pink : Color.White,
                        ShippingQtyTextColor = localShippingQty > 0 ? Color.Red : Color.Black,
                        StoredQtyTextColor = storeqty < 0 ? Color.Red : Color.Black, // 20201221
                        //SaleCodeLabel = (string)rowCache["売上区分コード"] == "4" ? "直送です !" : "", //20211207
                        //BackgroundColorSaleCodeLabel = (string)rowCache["売上区分コード"] == "4" ? Color.Red : Color.White // 20211207
                    };
                    items.Clear();
                    items.Add(item);
                    Items = items;
                }
            }
        }

        private void SetItem(string cond) //20211207
        {
           
            //SetMainView(rowCache);
            if (rowCache != null)
            {
                ShippingQty_Count = 0;
                ShippingQty_Count_R = 0;
                var localStoredQty = rowCache["在庫数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["在庫数"].ToString());//在庫数
                var localOrderedQty = rowCache["受注数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["受注数"].ToString());
                var localShippingQty = rowCache["総検品数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["総検品数"].ToString());
                bool localChecked = rowCache["チェック"] is DBNull ? false : (bool)rowCache["チェック"];
                bool localCheckedFlag = rowCache["完了フラグ"] is DBNull ? false : (bool)rowCache["完了フラグ"]; // 20201103
                var localOrderedResting = rowCache["OrderedResting"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["OrderedResting"].ToString());//発注残
                var localLatestOrderedQty = rowCache["LatestOrderedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["LatestOrderedQty"].ToString()); // R2C0
                var localStoredQtyRightNow = rowCache["StoredQtyRightNow"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["StoredQtyRightNow"].ToString());//R2C1
                var localCalculatedQty = rowCache["CalculatedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CalculatedQty"].ToString()); // 20201119 R2C2
                var localCurrentWareHouse = rowCache["CurrentWareHouse"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["CurrentWareHouse"].ToString()); // 20201218
                var localRowID = rowCache["連番"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["連番"].ToString()); // 20200427 

                int? SumVal = 0, 現在在庫数 = 0, 受注残数 = 0;  // 20201119 20201218 
                int 総検品数 = 0;
                int SumInspecton = 0;   //20210910
                //if (CrossConnectivity.Current.IsConnected)
                //{
                //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                //    {
                        using (var connection = SqlServer.Connect())
                        {
                            Task<int> task = Task.Run(() =>
                            {
                                return connection.SumInspedtedSN(rowCache["受注番号"].ToString(), rowCache["受注行"].ToString()); // // 20210224
                                                                                                                           //return connection.SumInspedted(rowCache["商品コード"].ToString(), (DateTime)rowCache["受注日"], rowCache["得意先コード"].ToString()); // 20211005
                            });
                            総検品数 = task.Result;

                            DataRow task1 = connection.InventoryGetDataSN(rowCache["受注日"].ToString(), rowCache["商品コード"].ToString());
                            if (task1 != null)
                                SumVal = (int?)decimal.Parse(task1["Val"].ToString());

                            DataRow task2 = connection.GetDataFromMaster(rowCache["受注日"].ToString(), rowCache["得意先コード"].ToString(), rowCache["商品コード"].ToString());
                            if (task2 != null)
                            {
                                現在在庫数 = (int?)decimal.Parse(task2["現在在庫数"].ToString());
                                受注残数 = (int?)decimal.Parse(task2["受注残数"].ToString());
                            }
                            //Task<int> tasksum = Task.Run(() =>
                            //{
                            //    return connection.SumInspedtedbtJAN(JAN); // // 20210224
                            //});
                            //SumInspecton = tasksum.Result;

                        }

                        //var shipqty =  localStoredQtyRightNow - 受注残数; //    20201221  20201230 - 総検品数            (現在在庫数 - 受注残数) + SumVal - 総検品数; //
                        var shipqty = localStoredQtyRightNow - 総検品数;    //20211206                                    // var storeqty = 現在在庫数 - 総検品数; //localStoredQtyRightNow - 総検品数; // 20201221 在庫数
                        var storeqty = 現在在庫数; // 20211015 - 総検品数; // 20211005  ; // 20210224
                        localShippingQty = 総検品数; // 20210224

                        var item = new EditShelfNumberItemViewModel(this)
                        {
                            // StoredQty = 現在在庫数 - 総検品数,

                            StoredQty = storeqty == 0 ? null : storeqty, // 20211005 localStoredQtyRightNow - SumInspecton, //20211011
                            OrderedQty = localOrderedQty,
                            ShippableQty = shipqty - 受注残数,// 20211229 20211207 == 0 ? null : shipqty, // 20211015 20211011 - SumInspecton
                            ShippableQtyTextColor = shipqty < 0 ? Color.Red : Color.Black,      // 20201103_1
                            CalculatedQtyTextColor = localCalculatedQty < 0 ? Color.Red : Color.Black,    // 20201103_1                    
                            ShippingQty = localShippingQty,
                            Checked = localChecked,
                            CheckedFlag = localCheckedFlag, // 20201103 for 完了フラグ
                            OrderedResting = localOrderedResting, //発注残
                            LatestOrderedQty = "(" + localLatestOrderedQty.ToString(),// == 0 ? null : localLatestOrderedQty, // 20211011
                            StoredQtyRightNow = localCurrentWareHouse,// == 0 ? null : localCurrentWareHouse, //20211011
                            CalculatedQty = localCalculatedQty.ToString() + ")",// == 0 ? null : localCalculatedQty, // 20211011
                            RowId = int.Parse(localRowID.ToString()), // 20200427   
                            IsVisibleflag = BackgroundColor2Day == Color.Red ? true : false,//20201106_2
                            InspectedLabel = localShippingQty >= 1 ? "検品済！" : "",
                            BackgroundColorInsLabel = localShippingQty >= 1 ? Color.Red : Color.White, // 20201110
                            ShippingQtyBorderColor = localShippingQty > 0 ? Color.Red : Color.Black,
                            ShippingQtyBackgroundColor = localShippingQty > 0 ? Color.Pink : Color.White,
                            ShippingQtyTextColor = localShippingQty > 0 ? Color.Red : Color.Black,
                            StoredQtyTextColor = storeqty < 0 ? Color.Red : Color.Black,// 20201221
                                                                                        //SaleCodeLabel = (string)rowCache["売上区分コード"] == "4" ? "直送です !" : "", //20211207
                                                                                        //BackgroundColorSaleCodeLabel = (string)rowCache["売上区分コード"] == "4" ? Color.Red : Color.White // 20211207


                        };
                        items.Clear();
                        items.Add(item);
                        Items = items;
                        SetMainView(rowCache);                       
                  //  }
                //    else
                //    {
                //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                //    }
                //}
                //else
                //{
                //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                //}
            }

            
        }
        private void SetMainView(DataRow row)
        {
            aviodBarcodeChanging = true;
            RowId = row["連番"].ToString();            
            CustomerCode = row["得意先コード"].ToString();
            cdBackup = CustomerCode; // 20201006
            LocationNumber = row["棚番"].ToString();
            whetherEOS = "EOS"; // row["statEOS"].ToString(); //20201123
            JAN = row["ＪＡＮコード"].ToString().Trim(); // 20201103
            janBackup = jan;
            ProductCode = row["商品コード"].ToString();
            dcBackup = productCode; //20200911
            MakerCode = row["メーカーコード"].ToString();
            GenuineCode = row["メーカー品番"].ToString();
            ProductName = row["商名"].ToString();
            OrderedId = row["受注番号"].ToString() + "-" + row["受注行"].ToString();
            CheckedData = Boolean.Parse(row["エラーフラグ"].ToString());// added by TTW 20200220 
            DisplayNoCode = row["連番"].ToString();
            //if (row["回答名"].ToString().Contains("#")) // 20210225
            //    AnswerName = row["回答名"].ToString();
            //else
            //    AnswerName = "";
            AnswerName = row["回答名"].ToString();
            SaleCodeLabel = row["売上区分コード"].ToString() == "4" ? "直送" : ""; // 20220510
            BackgroundColorSaleCodeLabel = row["売上区分コード"].ToString() == "4" ? Color.Red : Color.White; // 20220510
            ShippingQty_Count = 0;//20200612
            ShippingQty_Count_R = 0;
            ProcessNumber = row["処理番号"].ToString(); // 20201211
            StaffCode = row["担当者コード"].ToString();
        }

        private void SetRowItem(DataRow[] rowitem)
        {
            RowItems.Clear();
            foreach (var r in rowitem)
            {
                var item = new EditShelfNumberRowItemViewModel(this)
                {
                    RProductCode = r["商品コード"].ToString(),
                    RProductName = r["商名"].ToString(),
                    Checked = r["代名"].ToString() == "1" ? true : false,
                    ArrivalFlag = r["入荷フラグ"].ToString(),
                };
                Rowitems.Add(item);
            }
            RowItems = Rowitems;
        }
        private void InitializeStatus()
        {
            DisplayCode = DisplayCode == null ? "1" : DisplayCode; // 20210227
            FocusDisplayCondi();
        }

        private async void GetRow(int index, string conditon)
        {
            try
            {
               // if (CrossConnectivity.Current.IsConnected)
                //{
                   // if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                   // {
                       // await Task.Delay(2000);//20220929
                        processing = true;
                        using (var connection = SqlServer.Connect())
                        {
                            //index = index > RowQty ? RowQty : index; // 20220303
                            conditon = BackgroundColor2Day == Color.Red ? "Day2Next" : backgroundColorInspe == Color.Red ? "Inspe" : conditon; // 20220315
                            Task<DataRow> task = Task.Run(() =>
                            {
                                return connection.GetNextQuerySN(whereCache, index, conditon);    // 20200618     20201103                 
                            });
                            //DataRow task = null;
                            //task = connection.GetNextQuerySN(whereCache, index, conditon);
                            rowCache = task != null ? task.Result : null; // 20201221
                          
                            if (rowCache != null)
                            {
                                if (conditon == "Last")
                                {
                                    rowCache = connection.GetLastData(RowQty);
                                    if (rowCache != null)
                                        CurrentRow = int.Parse(rowCache["RowNo"].ToString());
                                    else
                                        CurrentRow = index;
                                }
                                else if (conditon == "Inspe") //20220408
                                {
                                    rowCache = connection.GetInspectionData(RowQty);
                                    if (rowCache != null)
                                        CurrentRow = int.Parse(rowCache["RowNo"].ToString());
                                    else // 20220401
                                    {
                                        CurrentRow = index - 1;//20220419

                                        await Page.DisplayAlert("", "この店はおわりです！", "OK");
                                        ClearAll(); // 20220419
                                        FocusDisplayCondi();
                                        return;
                                    }
                                }
                                else if (conditon == "$Dis") //20220317
                                {
                                    rowCache = connection.GetDollarDisData(RowQty);
                                    if (rowCache != null)
                                        CurrentRow = int.Parse(rowCache["RowNo"].ToString());
                                    else // 20220401
                                    {
                                        CurrentRow = index - 1;
                                        await Page.DisplayAlert("", "データがありません！", "OK");
                                        return;
                                    }
                                }
                                else if (conditon != "Do" && BackgroundColor2Day == Color.Orange && BackgroundColorInspe != Color.Red)// 20200618 20201028_1   20220315
                                {
                                    string str1 = rowCache["受注数"].ToString().Split('.')[0];
                                    string str2 = rowCache["総検品数"].ToString();
                                    string chkdata = rowCache["チェック"].ToString(); // 20201103
                                    if (str1 == str2 || chkdata == "True") //20201103
                                    {
                                        rowCache = connection.GetDataSkipedSN(index); //20200825
                                        if (rowCache != null)
                                        { CurrentRow = int.Parse(rowCache["RowNo"].ToString()); }  //GetRow(index + 1, "");

                                        else //20201104_2
                                        {
                                            int rowcount = connection.TotalRowSN(OrderedDate, CustomerCode, BackgroundColor2Day);
                                            if (rowcount == 0) //20201109
                                            {
                                                await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                                btnExiclick = 0;
                                                nextclick = 0;
                                                clickB = 0;
                                                var stackOrderedDate = OrderedDate;
                                                var stackCustomerCode = CustomerCode;
                                                ClearResult();
                                                OrderedDate = stackOrderedDate;
                                                CustomerCode = stackCustomerCode;
                                                //FocusCustomerCode();
                                                FocusDisplayCondi();
                                                return;
                                            }
                                            else
                                            {
                                                var stackOrderedDate = OrderedDate;
                                                var stackCustomerCode = CustomerCode;
                                                ClearResult();
                                                OrderedDate = stackOrderedDate;
                                                CustomerCode = stackCustomerCode;
                                                await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
末検品があります。絞込みを押すと末検品の
データが順に表示します。終わりを押すとこ
の店の検品は終わります.", "絞込");
                                                //if (confirm)
                                                //{
                                                processing = false; // 20201105
                                                aviodBarcodeChanging = false;
                                                runningQuery = true;
                                                SelectWithCondition();
                                                return;//20201105

                                            }
                                        }
                                    }
                                    else
                                    { CurrentRow = index > RowQty ? RowQty : index; } // 20220303
                                }
                                else if (conditon != "Do" && BackgroundColor2Day == Color.Red && BackgroundColorInspe != Color.Red)// 20201105_1  20220315
                                {
                                    int str1 = int.Parse(rowCache["受注数"].ToString().Split('.')[0]);
                                    int str2 = int.Parse(rowCache["総検品数"].ToString());
                                    string chkflg = rowCache["完了フラグ"].ToString();
                                    if (str1 <= str2 || chkflg == "True")//20201106
                                    {
                                        rowCache = connection.GetDataSkiped2DaySN(index);
                                        if (rowCache != null)
                                        { CurrentRow = int.Parse(rowCache["RowNo"].ToString()); }
                                        else
                                        {
                                            int rowcount = connection.TotalRow(OrderedDate, CustomerCode, BackgroundColor2Day);
                                            if (rowcount == 0) //20201109
                                            {
                                                await Page.DisplayAlert("", "この店舗の検品は終わりです！", "OK");
                                                btnExiclick = 0;
                                                nextclick = 0;
                                                clickB = 0;
                                                var stackOrderedDate = OrderedDate;
                                                var stackCustomerCode = CustomerCode;
                                                ClearResult();
                                                OrderedDate = stackOrderedDate;
                                                CustomerCode = stackCustomerCode;
                                                //FocusCustomerCode();
                                                FocusDisplayCondi();
                                                return;
                                            }
                                            else
                                            {
                                                var stackOrderedDate = OrderedDate;
                                                var stackCustomerCode = CustomerCode;
                                                ClearResult();
                                                OrderedDate = stackOrderedDate;
                                                CustomerCode = stackCustomerCode;
                                                await Page.DisplayAlert("", "この店の検品は終わりですが、" + rowcount.ToString() + @"件
末検品があります。絞込みを押すと末検品の
データが順に表示します。終わりを押すとこ
の店の検品は終わります.", "絞込");
                                                //if (confirm)
                                                //{
                                                processing = false; // 20201105
                                                aviodBarcodeChanging = false;
                                                runningQuery = true;
                                                SelectWithCondition();
                                                return;//20201105
                                                       // }
                                                       //else
                                                       // {
                                                       // CustomerCode = "";
                                                       // FocusCustomerCode();
                                                       // return;
                                                       //}
                                            }
                                        }
                                    }
                                    else
                                    { CurrentRow = index; }
                                }
                                else
                                {
                                    CurrentRow = index > RowQty ? RowQty : index;  // 20220303
                                }
                                //20220318
                                if (CustomerCode != rowCache["得意先コード"].ToString() && CustomerCode != "" && CustomerCode != null)
                                {
                                    await Page.DisplayAlert("", "この店の検品はおわりです！", "OK");
                                    await Task.Delay(500);
                                }
                                Task<DataRow> task3 = Task.Run(() =>
                                {
                                    return connection.QueryDriversStandNextLocationNumberSN(whereCache, CurrentRow + 1, BackgroundColor2Day); // 20201112
                                });
                                DataRow nextdr = task3 != null ? task3.Result : null; // 20201103  changed string to DataRow

                                var Rowtask = connection.GetRowDataSN(rowCache["受注番号"].ToString()); // 20210226
                                if (Rowtask != null)
                                {
                                    bool flag = false;
                                    foreach (var r in Rowtask)
                                    {
                                        if (r["回答名"].ToString().Contains("#"))
                                            flag = true;
                                    }
                                    if (flag)
                                        SetRowItem(Rowtask);
                                    else
                                    {// 20220330
                                        if (Rowitems.Count > 0)
                                            Rowitems.Clear();
                                    }

                                }
                                else
                                {// 20220330
                                    if (Rowitems.Count > 0)
                                        Rowitems.Clear();
                                }

                                if (nextdr != null) // 20201104
                                {
                                    int str1 = int.Parse(nextdr["受注数"].ToString().Split('.')[0]);
                                    int str2 = int.Parse(nextdr["総検品数"].ToString());
                                    string chkdata = nextdr["チェック"].ToString();
                                    string chkdflg = nextdr["完了フラグ"].ToString();
                                    if (conditon != "Do" && BackgroundColor2Day == Color.Orange) // 20201112
                                    {
                                        if (str1 == str2 || chkdata == "True")
                                        {
                                            DataRow nextskipdr = connection.GetNextSkipDataSN(index + 1);
                                            if (nextskipdr != null)//20201106
                                            {
                                                NextLocationNumber = nextskipdr["棚番"].ToString();
                                                NextProductName = nextskipdr["商名"].ToString();
                                            }
                                        }
                                        else
                                        {
                                            NextLocationNumber = nextdr["棚番"].ToString();
                                            NextProductName = nextdr["商名"].ToString();
                                        }
                                    }
                                    else if (conditon != "Do" && BackgroundColor2Day == Color.Red)
                                    {
                                        if (str1 == str2 || chkdflg == "True")
                                        {
                                            DataRow nextskipdr = connection.GetNextSkip2DaySN(index + 1);
                                            if (nextskipdr != null)//20201106
                                            {
                                                NextLocationNumber = nextskipdr["棚番"].ToString();
                                                NextProductName = nextskipdr["商名"].ToString();
                                            }
                                        }
                                        else
                                        {
                                            NextLocationNumber = nextdr["棚番"].ToString();
                                            NextProductName = nextdr["商名"].ToString();
                                        }
                                    }
                                    else
                                    {
                                        NextLocationNumber = nextdr["棚番"].ToString();
                                        NextProductName = nextdr["商名"].ToString();
                                    }
                                }
                                DataRow customer;
                                Task<DataRow> task4 = Task.Run(() =>
                                {
                                    return connection.SearchCustomer(CustomerCode);
                                });
                                customer = task4.Result;
                                if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                                {
                                    CustomerName = customer["略名"].ToString();
                                }

                                processnumbak = ProcessNumber; // 20201211
                                if (RowQty != 0 && index <= RowQty)//20211109 20211207
                                    SetItem(conditon);
                                else
                                {
                                    CurrentRow = index - 1; // 20220419
                                    await Page.DisplayAlert("", "データがありません！", "Ok"); //20211220
                                    return;
                                }
                                if (ProcessNumber != processnumbak && ProcessNumber == "0") // 20201211
                                {
                                    await Page.DisplayAlert("", "ノー検品メーカーは終わりです！", "Ok");
                                    backColorForProcessNumber = Color.Lime;
                                    ItemBackGroundColorName = Color.Lime;
                                }
                                else if (ProcessNumber == "0" && processnumbak == "0")
                                {
                                    backColorForProcessNumber = Color.Lime;
                                    ItemBackGroundColorName = Color.Lime;
                                }
                                else
                                {
                                    backColorForProcessNumber = Color.White;
                                    ItemBackGroundColor = Color.White;
                                }
                            }
                            else
                            {
                                if (rowCache == null) // 20200227
                                {
                                    // 長いバイブレーション
                                    Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                                   // if (CrossConnectivity.Current.IsConnected)
                                   // {
                                        //if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                                        //{
                                            await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                                            ClearResult();
                                            aviodBarcodeChanging = true;
                                       // }
                                       // else
                                          //  MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                                   // }
                                   // else
                                       // MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                                    //InitializeStatus();
                                    return;
                                }
                                else
                                {
                                    // 確認バイブレーション
                                    Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                                }
                            }
                    // 明細一覧を更新

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        // 明細が見つからない場合

                        if (rowCache == null) // 20200227
                        {
                            // 長いバイブレーション
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                            await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                            ClearResult();
                            aviodBarcodeChanging = true;
                            //if (CrossConnectivity.Current.IsConnected)
                            //{
                            //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                            //    {
                            //        await Page.DisplayAlert("絞込", "絞り込み結果がありません。", "OK");
                            //        ClearResult();
                            //        aviodBarcodeChanging = true;
                            //    }
                            //    else
                            //        MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ SQL");
                            //}
                            //else
                            //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！ Internet");
                            ////InitializeStatus();
                            return;
                        }
                        else
                        {
                            // 確認バイブレーション
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                        }
                    });
                }
                   // }
                    //else
                    //{
                    //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                    //}
               // }
               // else
               // {
               //    MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
               // }
            }
            catch (NotSupportedException)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Page.DisplayAlert("重複", "JANコードが重複して登録されています。", "OK");
                });
                processing = false;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Page.DisplayAlert("エラー", "エラーが発生しました。\n" + ex.Message, "OK");
                    //if (CrossConnectivity.Current.IsConnected)
                    //{
                    //    if (PingHost(ApplicationSettings.Instance.GetValue<SqlServerSetting>().Source, Page))
                    //    {
                    //        await Page.DisplayAlert("エラー", "エラーが発生しました。\n" + ex.Message, "OK");
                    //    }
                    //    else
                    //    {
                    //        await MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！SQL");
                    //    }
                    //}
                    //else
                    //{
                    //    await MessagePopupPage.PushPopupAsync(Page.Navigation, "サーバー更新順番待ちです。\n 数秒お待ちください！Internet");
                    //}
                });
                processing = false;
            }
            finally
            {
                processing = false;

                // 入力種別を初期化
                barcodeInputType = BarcodeInputType.Unknown;
            }
        }

        private async void FocusCustomerCode()
        {
            await Task.Delay(500);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<EditShelfNumberDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridCustomerCodeEntry>("CustomerCodeEntry");
                entry.Focus();
            });
        }

    }
}
