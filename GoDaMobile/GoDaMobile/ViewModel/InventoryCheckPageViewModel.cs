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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace GoDaMobile.ViewModel
{
   
    public class InventoryCheckPageViewModel : PageViewModel<InventoryCheckPage>
    {

        private Color background53Color = Color.FromHex("#339BFF");
        private Color background54Color = Color.FromHex("#339BFF");
        private Color background55Color = Color.FromHex("#339BFF");
        private Color backgroundInvColor = Color.FromHex("#339BFF"); // 20200925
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
        private string cdBackup;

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
        private string dcBackup;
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

        private string answername;

        private string stffcode = "";

        private string numberorder;

        private string remark = ""; //"▲"

        private int? orderLogDayBefore; // 20200922
        private string StaffCode { get; set; }
        private string textcount;

        /// <summary>
        /// 特定の背景色
        /// </summary>
        private Color backgroundColor = Color.White;
        private Color itemBackGroundColorName = Color.White; // added by TTW 20200219
        private Color itemBackGroundColorFar = Color.White;
        private Color itemBackGroundColor = Color.White;
        private InventoryCheckPageViewModel parent;

        public Color BackgroundColor
        {
            get => backgroundColor;
            set
            {
                backgroundColor = value;
                OnPropertyChanged();
            }
        }
        public Color Bindbtn53BackColor // 20200929
        {
            get => background53Color;
            set
            {
                background53Color = value;
                OnPropertyChanged();
            }
        }
        public Color Bindbtn54BackColor
        {
            get => background54Color;
            set
            {
                background54Color = value;
                OnPropertyChanged();
            }
        }
        public Color Bindbtn55BackColor
        {
            get => background55Color;
            set
            {
                background55Color = value;
                OnPropertyChanged();
            }
        }

        public Color BindbtnInvBackColor // 20200925
        {
            get => backgroundInvColor;
            set
            {
                backgroundInvColor = value;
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
            ItemBackGroundColorName = CheckedData ? Color.FromHex("#FFB4AB") : Color.White;
        }
        //added by TTW 20200219
        public Color ItemBackGroundColor
        {
            get => itemBackGroundColor;
            set
            {
                // 引数は使わない
                itemBackGroundColor = itemBackGroundColorName == Color.White ? itemBackGroundColorFar : itemBackGroundColorName;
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
        //
        /// <summary>
        ///     明細一覧
        /// </summary>
        private ObservableCollection<InventoryCheckPageItemViewModel> items = new ObservableCollection<InventoryCheckPageItemViewModel>();

        private ObservableCollection<InventoryCheckSaveItem> saveitems = new ObservableCollection<InventoryCheckSaveItem>();

        /// <summary>
        ///     べージ
        /// </summary>
        private int currentRow = 0;
        private int rowQty = 0;
        private string pageCurrentByOverAll;

        private DateTime ordered;
        private DateTime selling;

        private DataRow rowCache;

        private WhereConditions whereCache;

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public InventoryCheckPageViewModel()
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

        public string Count // 20200925
        {
            get => textcount;
            set
            {
                textcount = value;
                OnPropertyChanged();
            }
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
        public string NumberOrder
        {
            get => numberorder;
            set
            {
                numberorder = value;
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

        public int? OrderLogDayBefore // 20200922
        {
            get => orderLogDayBefore;
            set
            {
                orderLogDayBefore = value;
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
        public ObservableCollection<InventoryCheckPageItemViewModel> Items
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
            get => new Command(() =>
            {
                //if (Save())
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        ClearAll();
                        JAN = string.Empty;
                        await Page.Navigation.PopModalAsync();
                    });
                }
            });
        }

        public ICommand Bind53 // 20200929
        {
            get => new Command(() =>
            {
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        FormatWhenMonthAndDay();
                        stffcode = "053";
                        aviodBarcodeChanging = false;
                        runningQuery = true;
                        Bindbtn53BackColor = Color.Red;
                        Bindbtn54BackColor = Color.FromHex("#339BFF");
                        Bindbtn55BackColor = Color.FromHex("#339BFF");
                        BindbtnInvBackColor = Color.FromHex("#339BFF"); // 20200925
                        SelectWithCondition();
                    });
                }
            });
        }
        public ICommand Bind54
        {
            get => new Command(() =>
            {
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        FormatWhenMonthAndDay();
                        stffcode = "054";
                        aviodBarcodeChanging = false;
                        runningQuery = true;
                        Bindbtn54BackColor = Color.Red;
                        Bindbtn53BackColor = Color.FromHex("#339BFF");// 20200929
                        Bindbtn55BackColor = Color.FromHex("#339BFF");
                        BindbtnInvBackColor = Color.FromHex("#339BFF"); // 20200925
                        SelectWithCondition();
                    });
                }
            });
        }
        public ICommand Bind55
        {
            get => new Command(() =>
            {
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        FormatWhenMonthAndDay();
                        stffcode = "055";
                        aviodBarcodeChanging = false;
                        runningQuery = true;
                        Bindbtn55BackColor = Color.Red;
                        Bindbtn53BackColor = Color.FromHex("#339BFF");// 20200929
                        Bindbtn54BackColor = Color.FromHex("#339BFF");
                        BindbtnInvBackColor = Color.FromHex("#339BFF");// 20200925
                        SelectWithCondition();
                    });
                }
            });
        }

        public ICommand BindInbentoryCheck // 20200925
        {
            get => new Command(() =>
            {
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        FormatWhenMonthAndDay();
                        aviodBarcodeChanging = false;
                        runningQuery = true;
                        BindbtnInvBackColor = Color.Red;
                        Bindbtn53BackColor = Color.FromHex("#339BFF");// 20200929
                        Bindbtn54BackColor = Color.FromHex("#339BFF");
                        Bindbtn55BackColor = Color.FromHex("#339BFF");
                        SelectWithInVentoryCheck();
                    });
                }
            });
        }

        public ICommand RunQuery
        {
            get => new Command(() =>
            {
                FormatWhenMonthAndDay();
                aviodBarcodeChanging = false;
                runningQuery = true;
                stffcode = "";
                Bindbtn53BackColor = Color.FromHex("#339BFF"); // 20200929
                Bindbtn54BackColor = Color.FromHex("#339BFF"); // 20200923
                Bindbtn55BackColor = Color.FromHex("#339BFF");
                BindbtnInvBackColor = Color.FromHex("#339BFF"); // 20200925
                SelectWithCondition();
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

            // 終了について
            if (sellingDate != null)
            {
                // 2文字の時
                if (sellingDate.Length == 2)
                {
                    SellingDate = currentYear + "/0" + sellingDate.Substring(0, 1) + "/0" + sellingDate.Substring(1);
                }
                // 3文字の時
                if (sellingDate.Length == 3)
                {
                    SellingDate = currentYear + "/0" + sellingDate.Substring(0, 1) + '/' + sellingDate.Substring(1);
                }
                // 4文字の時
                if (sellingDate.Length == 4)
                {
                    SellingDate = currentYear + '/' + sellingDate.Substring(0, 2) + '/' + sellingDate.Substring(2);
                }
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

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 受注日
        ///

        /// <summary>
        ///     受注日ラベルがタップされたとき。
        /// </summary>
        public ICommand OrderedDateLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     受注日が変更されたとき。
        /// </summary>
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

        /// <summary>
        ///     受注日の入力終了時。
        /// </summary>
        public ICommand OrderedDateReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 売上日
        ///

        /// <summary>
        ///     売上日ラベルがタップされたとき。
        /// </summary>
        public ICommand SellingDateLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     売上日が変更されたとき。
        /// </summary>
        public ICommand SellingDateChangedCommand
        {
            get => new Command((p) =>
            {
                if (sellingDate.Length == 5)
                {
                    // 一歩手前の文字が4文字だった場合
                    if (sellingDate.Substring(4) != "/")
                    {
                        SellingDate = sellingDate.Substring(0, 4) + '/' + sellingDate.Substring(4);
                    }
                }
                else if (sellingDate.Length == 8)
                {
                    // 一歩手前の文字が7文字だった場合
                    if (sellingDate.Substring(7) != "/")
                    {
                        SellingDate = sellingDate.Substring(0, 7) + '/' + sellingDate.Substring(7);
                    }
                }
            });
        }

        /// <summary>
        ///     売上日の入力終了時。
        /// </summary>
        public ICommand SellingDateReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 得意先コード
        ///

        /// <summary>
        ///     得意先コードがタップされたとき。
        /// </summary>
        public ICommand CustomerCodeLabelTappedCommand
        {
            get => new Command(async (p) =>
            {
                if (Items[0].PossibleNumber < Items[0].NumberOfOrder)
                {
                    Remark = "△";
                    return;
                }
                else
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
                                        scancount += 1;
                                        code = code.Replace("A", String.Empty);
                                        if (code.Length < 10)
                                        {
                                            CustomerCode = code;
                                            barcodeInputType = BarcodeInputType.Unknown; // 20200814
                                            if (CustomerCode == cdBackup)
                                            {
                                                if (items[0].NumberOfShipment != items[0].NumberOfOrder)
                                                {
                                                    InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
                                                    item.NumberOfOrder = (int?)decimal.Parse(rowCache["受注数"].ToString());
                                                    item.NumberOfPurchase = (int?)decimal.Parse(rowCache["仕入数"].ToString());
                                                    ShippingQty_Count += 1;
                                                    item.NumberOfShipment = ShippingQty_Count_R + ShippingQty_Count;
                                                    //  item.PossibleNumber = item.NumberOfPurchase - scancount;
                                                    item.PossibleNumber = item.PossibleNumber - 1;
                                                    item.Counting = 0;
                                                    item.ResidualNumber = (int?)decimal.Parse(rowCache["発残"].ToString());
                                                    items.Clear();
                                                    items.Add(item);
                                                    Items = items;
                                                    AddSaveItems(item);
                                                }
                                                else
                                                    return;
                                            }
                                            else
                                            {

                                                await Page.DisplayAlert("バーコード", "指示書の商品と違います！！\r\n" + "元　：" + cdBackup + "\r\n読取：" + CustomerCode, "OK");
                                                CustomerCode = cdBackup;
                                            }
                                        }
                                    }
                                }
                                else if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                                {
                                    scancount += 1;
                                    // 0をパディング(先頭0対策)
                                    JAN = result.Text.PadLeft(13, '0');
                                    if (CustomerCode != null && CustomerCode != "")
                                        OnBarcodeChanged(BarcodeInputType.Camera);
                                    else
                                        FocusCustomerCode();
                                }
                                // バーコード変更イベント
                                //await OnBarcodeChanged(BarcodeInputType.Camera);

                            });
                        };
                    }
                }
            });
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
                if (Items[0].PossibleNumber < Items[0].NumberOfOrder)
                {
                    Remark = "△";
                    return;
                }
                else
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
                                    // scancount += 1;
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

                            if (JAN == janBackup)
                            {
                                if (items[0].NumberOfShipment != items[0].NumberOfOrder)
                                {
                                    if (BindbtnInvBackColor != Color.Red)
                                    {
                                        scancount += 1;
                                        InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
                                        item.NumberOfOrder = (int?)decimal.Parse(rowCache["受注数"].ToString());
                                        item.NumberOfPurchase = (int?)decimal.Parse(rowCache["仕入数"].ToString());
                                        ShippingQty_Count += 1;
                                        item.NumberOfShipment = ShippingQty_Count_R + ShippingQty_Count;
                                        item.PossibleNumber = Items[0].PossibleNumber - 1;//20200923
                                        item.Counting = 0;
                                        item.ResidualNumber = (int?)decimal.Parse(rowCache["発残"].ToString());
                                        items.Clear();
                                        items.Add(item);
                                        Items = items;
                                        AddSaveItems(item);
                                    }
                                    else
                                    {
                                        scancount += 1;
                                        ShippingQty_Count += 1;
                                        InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
                                        item.NumberOfOrder = (int?)decimal.Parse(rowCache["受注数"].ToString());
                                        item.NumberOfPurchase = null;
                                        item.NumberOfShipment = ShippingQty_Count_R + ShippingQty_Count;
                                        item.PossibleNumber = (int?)decimal.Parse(rowCache["可能数"].ToString()) - scancount;
                                        RowQty = (int)item.PossibleNumber;
                                        item.Counting = (int?)decimal.Parse(rowCache["現在在庫数"].ToString());
                                        item.ResidualNumber = (int?)decimal.Parse(rowCache["発残"].ToString());
                                        items.Clear();
                                        items.Add(item);
                                        Items = items;
                                        AddSaveItems(item);
                                    }
                                }
                                else
                                    return;
                            }
                            else
                            {
                                await Page.DisplayAlert("バーコード", "指示書の商品と違います！！\r\n" + "元　：" + janBackup + "\r\n読取：" + JAN, "OK");
                                JAN = janBackup;
                            }
                        });
                    };
                }
            });
        }

        private void AddSaveItems(InventoryCheckPageItemViewModel item)
        {
            InventoryCheckSaveItem saveitm = new InventoryCheckSaveItem();
            saveitm.CustomerCode = CustomerCode;
            saveitm.JANCode = JAN;
            saveitm.StaffCode = StaffCode;
            saveitm.NumberOfShipment = item.NumberOfShipment;
            saveitm.OrderNum = OrderedId.Split('-')[0];
            saveitm.OrderLine = OrderedId.Split('-')[1];
            saveitems.Add(saveitm);
        }
        /// <summary>
        ///     JANコードが変更されたとき。
        /// </summary>
        public ICommand JanCodeChangedCommand
        {
            get => new Command(p =>
            {
                // ハードウェア入力の場合は処理をしない
                if (barcodeInputType == BarcodeInputType.Hardware
                 || barcodeInputType == BarcodeInputType.Camera)
                {
                    return;
                }

                // なぜか.が入ってくる場合があり、除去する
                // jan = jan.Replace(".", "");

                // コードが入力されていない場合はクリア
                if (string.IsNullOrEmpty(JAN))
                {
                    return;
                }

                // コードは最低限13桁必要
                if (JAN.Length < 13)
                {
                    scannedJan = string.Empty;
                    return;
                }

                //OnBarcodeChanged(BarcodeInputType.Keyboard);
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

        public bool isReadOnly = true;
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
        ///     初期化処理を実行します。
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        public string BarcodeData { get; set; }
        private void Initialize()
        {
            // スキャナを初期化
            scanner = DependencyService.Get<IScannerService>();

            // 物理スキャンイベントをハンドリング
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

            pushRegisterCount = 0;
            // フォーカスを設定
            //FocusJan();
        }
        private void OnScanned(string code)
        {
            bool res = IsAllLetters(code);
            if ((code.Length == 6 || code.Length == 7) && res == true)
            {
                CustomerCode = code;
                if (CustomerCode == cdBackup)
                {
                    SetInitialData();
                }
                else
                {
                    Page.DisplayAlert("CDコード", "得意先が違います！！\r\n" + "元　：" + cdBackup + "\r\n読取：" + CustomerCode, "OK");
                    CustomerCode = cdBackup;
                }
            }
            else if (code.Length == 11 && res == true)
            {
                ProductCode = code;
                if (ProductCode == dcBackup)
                {
                    SetInitialData();
                }
                else
                {
                    Page.DisplayAlert("DCコード", "指示書の商品と違います！！\r\n" + "元　：" + dcBackup + "\r\n読取：" + ProductCode, "OK");
                    ProductCode = dcBackup;
                }
            }
            else
            {
                JAN = res == true ? code.PadLeft(13, '0') : null;
                if (JAN == janBackup && res == true)
                {
                    SetInitialData();
                }
                else
                {
                    Page.DisplayAlert("バーコード", "指示書の商品と違います！！\r\n" + "元　：" + janBackup + "\r\n読取：" + JAN, "OK");
                    JAN = janBackup;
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

        private void SetInitialData()
        {
            if (Items[0].PossibleNumber < Items[0].NumberOfOrder)
            {
                Remark = "△";
                return;
            }
            else if (items[0].NumberOfShipment != items[0].NumberOfOrder)
            {
                if (BindbtnInvBackColor != Color.Red)
                {
                    scancount += 1;
                    InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
                    item.NumberOfOrder = (int?)decimal.Parse(rowCache["受注数"].ToString());
                    item.NumberOfPurchase = (int?)decimal.Parse(rowCache["仕入数"].ToString());
                    ShippingQty_Count += 1;
                    item.NumberOfShipment = ShippingQty_Count_R + ShippingQty_Count;
                    item.PossibleNumber = Items[0].PossibleNumber - 1;//20200923
                    item.Counting = null;
                    item.ResidualNumber = (int?)decimal.Parse(rowCache["発残"].ToString());
                    if (item.NumberOfOrder > item.PossibleNumber)
                        Remark = "△";
                    else if (item.NumberOfOrder <= item.PossibleNumber) // 20201123
                        Remark = "〇";
                    else
                        Remark = " ";
                    items.Clear();
                    items.Add(item);
                    Items = items;
                    AddSaveItems(item);
                }
                else
                {
                    scancount += 1;
                    ShippingQty_Count += 1;
                    InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
                    item.NumberOfOrder = (int?)decimal.Parse(rowCache["受注数"].ToString());
                    item.NumberOfPurchase = null;
                    item.NumberOfShipment = ShippingQty_Count_R + ShippingQty_Count;
                    item.PossibleNumber = (int?)decimal.Parse(rowCache["可能数"].ToString()) - scancount;
                    RowQty = (int)item.PossibleNumber;
                    item.Counting = (int?)decimal.Parse(rowCache["現在在庫数"].ToString());
                    item.ResidualNumber = (int?)decimal.Parse(rowCache["発残"].ToString());
                    items.Clear();
                    items.Add(item);
                    Items = items;
                    AddSaveItems(item);
                }
            }
        }
        /// <summary>
        ///     終了処理を実行します。
        /// </summary>
        private void Terminate()
        {
            // 物理スキャナイベントを開放
            // MessagingCenter.Unsubscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned");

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
                var detail = Page.FindByName<ShippingConfirmDetailView>("Detail");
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
        private async void FocusCustomerCode()
        {
            await Task.Delay(500);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<ShippingConfirmDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridCustomerCodeEntry>("CustomerCodeEntry");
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
                var detail = Page.FindByName<ShippingConfirmDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridLocationNumberEntry>("LocationNumberEntry");
                entry.Focus();
            });
        }

        /// <summary>
        ///     売上日入力欄にフォーカスを設定する。
        /// </summary>
        /// <returns></returns>



        /// <summary>
        ///     物理スキャンイベント処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnScanned(object sender, ScannerEventArgs e)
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

            // codabar読み込みだけ区別する
            if (e.Code.Length == 7)
            {
                CustomerCode = e.Code;
            }
            else if (e.Code.Contains("a")) // 20200616
            {
                ProductCode = e.Code.Replace("a", String.Empty);
                using (var connection = SqlServer.Connect())
                {
                    Task<string> task = Task.Run(() =>
                    {
                        return connection.GetJAN(ProductCode, (DateTime)rowCache["売上日"], rowCache["得意先コード"].ToString());
                    });
                    JAN = task.Result ?? "";
                    scannedJan = JAN;
                }
            }
            else
            {
                // バーコード処理
                // 13桁に補正(先頭0対策)
                JAN = e.Code.PadLeft(13, '0');
                scannedJan = JAN;
            }
            OnBarcodeChanged(BarcodeInputType.Hardware);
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
        public int? ShippingQty_Count = 0;
        public int? ShippingQty_Count_R = 0;
        public int? scancount = 0;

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
                var work = JAN;
                var dc = productCode;
                if (jan != janBackup)
                {
                    if (!string.IsNullOrWhiteSpace(janBackup))
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                            await Page.DisplayAlert("バーコード", "指示書の商品と違います！！\r\n" + "元　：" + janBackup + "\r\n読取：" + work, "OK");
                        });
                        JAN = janBackup;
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
                    }
                }
                DataRow row = rowCache;

                var localStoredQty = rowCache["在庫数"] is DBNull ? null : (int?)decimal.Parse(rowCache["在庫数"].ToString());
                var localOrderedQty = rowCache["受注数"] is DBNull ? null : (int?)decimal.Parse(rowCache["受注数"].ToString());
                var localShippingQty = rowCache["総検品数"] is DBNull ? null : (int?)decimal.Parse(rowCache["総検品数"].ToString());
                bool localChecked = rowCache["チェック"] is DBNull ? false : (bool)rowCache["チェック"];
                var localOrderedResting = rowCache["OrderedResting"] is DBNull ? null : (int?)decimal.Parse(rowCache["OrderedResting"].ToString());
                var localLatestOrderedQty = rowCache["LatestOrderedQty"] is DBNull ? null : (int?)decimal.Parse(rowCache["LatestOrderedQty"].ToString());
                var localStoredQtyRightNow = rowCache["StoredQtyRightNow"] is DBNull ? null : (int?)decimal.Parse(rowCache["StoredQtyRightNow"].ToString());
                int localCalculatedQty = 0;
                if (!(rowCache["売上日"] is DBNull))
                {
                    using (var connection = SqlServer.Connect())
                    {
                        Task<int?> task = Task.Run(() =>
                        {
                            return connection.SumInspedted(JAN, (DateTime)rowCache["売上日"], rowCache["得意先コード"].ToString());
                        });
                        localCalculatedQty = task.Result ?? 0;
                    }
                }
                localCalculatedQty = (localStoredQtyRightNow ?? 0) - (localOrderedResting ?? 0) - localCalculatedQty;
                var item = new InventoryCheckPageItemViewModel(this);
                item.NumberOfShipment = item.NumberOfShipment + 1;
                items.Clear();
                items.Add(item);
                Items = items;
            }
            else
            {
                if (rowCache != null)
                {
                    var localStoredQty = rowCache["在庫数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["在庫数"].ToString());
                    var localOrderedQty = rowCache["受注数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["受注数"].ToString());
                    var localShippingQty = rowCache["総検品数"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["総検品数"].ToString());
                    bool localChecked = rowCache["チェック"] is DBNull ? false : (bool)rowCache["チェック"];
                    var localOrderedResting = rowCache["OrderedResting"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["OrderedResting"].ToString());
                    var localLatestOrderedQty = rowCache["LatestOrderedQty"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["LatestOrderedQty"].ToString());
                    var localStoredQtyRightNow = rowCache["StoredQtyRightNow"] is DBNull ? 0 : (int?)decimal.Parse(rowCache["StoredQtyRightNow"].ToString());
                    int localCalculatedQty = 0;
                    if (!(rowCache["売上日"] is DBNull))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            Task<int?> task = Task.Run(() =>
                            {
                                return connection.SumInspedted(JAN, (DateTime)rowCache["売上日"], rowCache["得意先コード"].ToString());
                            });
                            localCalculatedQty = task.Result ?? 0;
                        }

                    }
                    localCalculatedQty = (localStoredQtyRightNow ?? 0) - (localOrderedQty ?? 0) - localCalculatedQty;
                    var item = new InventoryCheckPageItemViewModel(this);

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
        ///     すべての入力項目をリセットします。
        /// </summary>
        private void ClearAll()
        {
            OrderedDate = string.Empty;
            SellingDate = string.Empty;
            JAN = string.Empty;
            janBackup = ""; // 20200723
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
            cdBackup = "";
            dcBackup = "";
            ProductCode = "";
            MakerCode = "";
            GenuineCode = "";
            ProductName = "";
            OrderedId = "";
            DisplayNoCode = "";
            AnswerName = "";
            StaffCode = "";
            scancount = 0;
            ShippingQty_Count = 0;
            ShippingQty_Count_R = 0;
            CheckedData = false;
            CurrentRow = 1;
            Remark = "";
            OrderLogDayBefore = 0;
            InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
            item.NumberOfOrder = 0;
            item.NumberOfPurchase = 0;
            item.NumberOfShipment = 0;
            item.PossibleNumber = 0;
            item.Counting = 0;
            item.ResidualNumber = 0;
            items.Clear();
            items.Add(item);
            Items = items;
            saveitems.Clear();
        }

        /// <summary>
        ///     現在の情報を保存
        /// </summary>
   

        private bool SelectWithConditionold()
        {
            ShippingQty_Count = 0;
            ShippingQty_Count_R = 0;
            CurrentRow = 1;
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
                using (var connection = SqlServer.Connect())
                {
                    var code = GlobalSettings.Instance.Operator.Code;
                    DataRow task = connection.InventoryCheckGetRow(OrderedDate, 1, stffcode);
                    if (task != null)
                        rowCache = task;
                    else
                    {
                        Page.DisplayAlert("", "絞込み結果がありません。", "OK"); // 20200825 完了データです！
                        DisplayNoCode = "";
                        FocusCustomerCode();
                        return false;
                    }
                    int rowqty = connection.InventoryCheckRowCount(OrderedDate, stffcode);
                    if (rowCache != null)
                    {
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
                            DataRow task1 = connection.InventoryCheckGetData(OrderedDate, ProductCode);
                            if (task1 != null)
                                OrderLogDayBefore = (int?)decimal.Parse(task1["Val"].ToString());
                            else
                                OrderLogDayBefore = 0; // 20200922
                            Items[0].PossibleNumber = Items[0].NumberOfPurchase - OrderLogDayBefore - scancount; // 20200923
                            if (Items[0].NumberOfOrder > Items[0].PossibleNumber)
                                Remark = "△";
                            else
                                Remark = "";
                        }
                    }
                    RowQty = rowqty;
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

        private bool SelectWithCondition()
        {
            ShippingQty_Count = 0;
            ShippingQty_Count_R = 0;
            CurrentRow = 1;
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
                using (var connection = SqlServer.Connect())
                {
                    var code = GlobalSettings.Instance.Operator.Code;
                    DataRow task = connection.InventoryCheckGetRow(OrderedDate, 1, stffcode);
                    if (task != null)
                        rowCache = task;
                    else
                    {
                        Page.DisplayAlert("", "絞込み結果がありません。", "OK"); // 20200825 完了データです！
                        //DisplayNoCode = ""; //20201123
                        //FocusCustomerCode();
                        return false;
                    }
                    int rowqty = connection.InventoryCheckRowCount(OrderedDate, stffcode);
                    if (rowCache != null)
                    {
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
                            DataRow task1 = connection.InventoryCheckGetData(OrderedDate, ProductCode);
                            if (task1 != null)
                                OrderLogDayBefore = (int?)decimal.Parse(task1["Val"].ToString());
                            else
                                OrderLogDayBefore = 0; // 20200922
                            Items[0].PossibleNumber = Items[0].NumberOfPurchase - OrderLogDayBefore - scancount; // 20200923
                            if (Items[0].NumberOfOrder > Items[0].PossibleNumber)
                                Remark = "△";
                            else if (Items[0].NumberOfOrder <= Items[0].PossibleNumber) // 20201123
                                Remark = "〇";
                            else
                                Remark = "";
                        }
                    }
                    RowQty = rowqty;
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
        private bool SelectWithInVentoryCheck() // 20200925
        {
            ShippingQty_Count = 0;
            ShippingQty_Count_R = 0;
            CurrentRow = 1;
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
                using (var connection = SqlServer.Connect())
                {
                    var code = GlobalSettings.Instance.Operator.Code;
                    DataRow task = connection.InventoryCheckGetInvRow(OrderedDate, 1);
                    if (task != null)
                        rowCache = task;
                    else
                    {
                        Page.DisplayAlert("", "絞込み結果がありません。", "OK"); // 20200825 完了データです！
                        DisplayNoCode = "";
                        FocusCustomerCode();
                        return false;
                    }

                    if (rowCache != null)
                    {
                        SetInventoryRow(rowCache);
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
        public ICommand PrevCommand
        {
            get => new Command(() =>
            {
                if (rowQty == 0)
                    return;
                var row = CurrentRow;
                if (row != 0)
                    CurrentRow = row - 1;
                GetRow(CurrentRow, "Do");
            });
        }

        public ICommand RegisterCommand
        {
            get => new Command(() =>
            {
                if (!Save())
                    return;
                saveitems.Clear();
                var row = CurrentRow + 1;
                CurrentRow = row;
                if (BindbtnInvBackColor == Color.Red) // 20200925
                    GetInvRow(CurrentRow);
                else
                    GetRow(CurrentRow, "");
            });
        }
        /// <summary>
        ///     次へボタンコマンド
        /// </summary>
        public ICommand NextCommand
        {
            get => new Command(() =>
            {
                //if (Items[0].PossibleNumber < Items[0].NumberOfOrder)
                //{
                //    Remark = "△";
                //    return;
                //}
                //else
                {
                    scancount = 0;
                    if (RowQty == CurrentRow)
                    {
                        Page.DisplayAlert("", "これ以上対象データはありません！\n お疲れ様でした！", "Ok");
                        return;
                    }
                    else
                    {
                        var row = CurrentRow + 1;
                        CurrentRow = row;
                        if (BindbtnInvBackColor == Color.Red) // 20200925
                            GetInvRow(CurrentRow);
                        else
                            GetRow(CurrentRow, "");
                    }
                }
            });
        }

        public ICommand ClearCommand
        {
            get => new Command(() =>
            {
                ClearResult();
            });
        }

        private void SetMainViewold(DataRow row)
        {
            aviodBarcodeChanging = true;
            CustomerCode = row["得意先コード"].ToString();
            LocationNumber = row["棚番"].ToString();
            JAN = row["バーコード"].ToString();
            janBackup = jan;
            ProductCode = row["商品コード"].ToString();
            dcBackup = productCode; //20200911
            cdBackup = customerCode; // 20200917
            MakerCode = row["メーカーコード"].ToString();
            GenuineCode = row["メーカー品番"].ToString();
            ProductName = row["商名"].ToString();
            OrderedId = row["受注番号"].ToString() + "-" + row["受注行"].ToString();
            int? numorder = (int?)decimal.Parse(row["numorder"].ToString());
            NumberOrder = "(" + numorder.ToString() + ")";
            StaffCode = row["担当者コード"].ToString();
            ShippingQty_Count = 0;//20200612
            ShippingQty_Count_R = 0;
            InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
            item.NumberOfOrder = (int?)decimal.Parse(row["受注数"].ToString()); //
            item.NumberOfPurchase = (int?)decimal.Parse(row["仕入数"].ToString());
            item.NumberOfShipment = 0;
            // item.PossibleNumber = item.NumberOfPurchase - scancount;
            item.PossibleNumber = item.NumberOfPurchase - OrderLogDayBefore;
            item.Counting = null;
            item.ResidualNumber = (int?)decimal.Parse(row["発残"].ToString());
            NumberOrder = ""; // 20200923
            if (item.NumberOfOrder > item.PossibleNumber)
                Remark = "△";
            else
                Remark = " ";
            Count = "検数";
            items.Clear();
            items.Add(item);
            Items = items;
        }

        private void SetMainView(DataRow row)
        {
            aviodBarcodeChanging = true;
            CustomerCode = row["得意先コード"].ToString();
            LocationNumber = row["棚番"].ToString();
            JAN = row["バーコード"].ToString().Trim();
            janBackup = jan;
            ProductCode = row["商品コード"].ToString();//.Trim(); 
            dcBackup = productCode; //20200911
            cdBackup = customerCode; // 20200917
            MakerCode = row["メーカーコード"].ToString();
            GenuineCode = row["メーカー品番"].ToString();
            ProductName = row["商名"].ToString();
            OrderedId = row["受注番号"].ToString() + "-" + row["受注行"].ToString();
            int? numorder = row["numorder"] is DBNull ? 0 : (int?)decimal.Parse(row["numorder"].ToString());
            NumberOrder = "(" + numorder.ToString() + ")";
            StaffCode = row["担当者コード"].ToString();
            ShippingQty_Count = 0;//20200612
            ShippingQty_Count_R = 0;
            InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
            item.NumberOfOrder = row["受注数"] is DBNull ? 0 : (int?)decimal.Parse(row["受注数"].ToString());
            item.NumberOfPurchase = row["仕入数"] is DBNull ? 0 : (int?)decimal.Parse(row["仕入数"].ToString());
            item.NumberOfShipment = 0;
            item.PossibleNumber = item.NumberOfPurchase - OrderLogDayBefore;
            item.Counting = null;
            item.ResidualNumber = row["発残"] is DBNull ? 0 : (int?)decimal.Parse(row["発残"].ToString());
            NumberOrder = ""; // 20200923
            if (item.NumberOfOrder > item.PossibleNumber)
                Remark = "△";
            else if (item.NumberOfOrder <= item.PossibleNumber) // 20201123
                Remark = "〇";
            else
                Remark = " ";
            Count = "検数";
            items.Clear();
            items.Add(item);
            Items = items;
        }
        private void SetInventoryRow(DataRow row)
        {
            aviodBarcodeChanging = true;
            CustomerCode = row["得意先コード"].ToString();
            CustomerName = row["略名"].ToString();
            LocationNumber = row["棚番"].ToString();
            JAN = row["バーコード"].ToString();
            janBackup = jan;
            ProductCode = row["商品コード"].ToString();
            dcBackup = productCode; //20200911
            cdBackup = customerCode; // 20200917
            MakerCode = row["メーカーコード"].ToString();
            GenuineCode = row["メーカー品番"].ToString();
            ProductName = row["商名"].ToString();
            OrderedId = row["受注番号"].ToString() + "-" + row["受注行"].ToString();
            OrderLogDayBefore = 0;
            // int? numorder = (int?)decimal.Parse(row["numorder"].ToString());
            // NumberOrder = "( )";
            StaffCode = row["担当者コード"].ToString();
            ShippingQty_Count = 0;//20200612
            ShippingQty_Count_R = 0;
            InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
            item.NumberOfOrder = (int?)decimal.Parse(row["受注数"].ToString());
            item.NumberOfPurchase = null;
            item.NumberOfShipment = 0;
            item.PossibleNumber = (int?)decimal.Parse(row["可能数"].ToString()) - scancount;
            RowQty = (int)item.PossibleNumber;
            item.Counting = (int?)decimal.Parse(row["現在在庫数"].ToString());
            item.ResidualNumber = (int?)decimal.Parse(row["発残"].ToString());
            NumberOrder = ""; // 20200923
            if (item.NumberOfOrder > item.PossibleNumber)
                Remark = "△";
            else if (item.NumberOfOrder <= item.PossibleNumber) // 20201123
                Remark = "〇";
            else
                Remark = " ";
            Count = "在庫数";
            items.Clear();
            items.Add(item);
            Items = items;
        }
        private void InitializeStatus()
        {
#if DEBUG
            var today = string.Format("{0:yyyy/MM/dd}", DateTime.Now);
#else
            //var today = DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString() + "/" + DateTime.Now.Day.ToString();
            var today = string.Format("{0:yyyy/MM/dd}", DateTime.Now);
#endif
            int rowQty = 0;
            CurrentRow = 1;
            using (var connection = SqlServer.Connect())
            {
                // 現在の条件を保存
                this.OrderedDate = today;
                Count = "検数";
                var code = GlobalSettings.Instance.Operator.Code;
                Task<DataRow> task = Task.Run(() =>
                {
                    // return connection.ShipConfirmGetRow(today, 1, "");
                    return connection.InventoryCheckGetRow(OrderedDate, 1, ""); // 20201027
                });
                rowCache = task.Result;
            }
            if (rowCache != null)
            {
                SetMainView(rowCache);
                using (var connection = SqlServer.Connect())
                {
                    DataRow customer;
                    Task<DataRow> task2 = Task.Run(() =>
                    {
                        return connection.SearchCustomer(CustomerCode);
                    });
                    customer = task2.Result;
                    if (customer != null && !string.IsNullOrEmpty(customer["略名"].ToString()))
                    {
                        CustomerName = customer["略名"].ToString();
                    }
                }
            }
            else
            {
                InventoryCheckPageItemViewModel item = new InventoryCheckPageItemViewModel(this);
                item.NumberOfOrder = 0;
                item.NumberOfPurchase = 0;
                item.NumberOfShipment = 0;
                item.PossibleNumber = 0;
                item.Counting = null;
                item.ResidualNumber = 0;
                items.Clear();
                items.Add(item);
                Items = items;
            }
        }

        private void GetRow(int index, string conditon)
        {
            try
            {
                processing = true;

                using (var connection = SqlServer.Connect())
                {
                    Task<DataRow> task = Task.Run(() =>
                    {
                        return connection.InventoryCheckGetRow(OrderedDate, index, stffcode); // 20201027
                    });
                    rowCache = task.Result;

                    CurrentRow = index;

                    if (rowCache != null)
                    {
                        SetMainView(rowCache); // 20200923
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
                            DataRow task1 = connection.InventoryCheckGetData(OrderedDate, ProductCode);
                            if (task1 != null)
                                OrderLogDayBefore = (int?)decimal.Parse(task1["Val"].ToString());
                            else
                                OrderLogDayBefore = 0; // 20200922
                            Items[0].PossibleNumber = Items[0].NumberOfPurchase - OrderLogDayBefore - scancount; // 20200923
                            if (Items[0].NumberOfOrder > Items[0].PossibleNumber)
                                Remark = "△";
                            else if (Items[0].NumberOfOrder <= Items[0].PossibleNumber) // 20201123
                                Remark = "〇";
                            else
                                Remark = "";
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
                            //InitializeStatus();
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

        private void GetInvRow(int index)//20200925 //draft
        {
            try
            {
                processing = true;

                using (var connection = SqlServer.Connect())
                {
                    Task<DataRow> task = Task.Run(() =>
                    {
                        return connection.ShipConfirmGetInvRow(OrderedDate, index);    // 20200618                     
                    });
                    rowCache = task.Result;

                    CurrentRow = index;

                    if (rowCache != null)
                    {
                        SetInventoryRow(rowCache); // 20200923    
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
                        //InitializeStatus();
                        return;
                    }
                    else
                    {
                        // 確認バイブレーション
                        Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                    }
                });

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
        private bool Save()
        {
            try
            {
                if (rowCache == null)
                {
                    return true;
                }

                using (var connection = SqlServer.Connect())
                {
                    try
                    {
                        int rcount = saveitems.Count;
                        connection.BeginTransaction();
                        for (int i = 0; i < rcount; i++)
                        {
                            if (!connection.InventoryCheckInsert(saveitems[i]))
                            {
                                throw new Exception("データの保存に失敗しました。");
                            }
                            if (!connection.InventoryCheckUpdate(saveitems[i], ProductCode))
                            {
                                throw new Exception("データの保存に失敗しました。");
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
