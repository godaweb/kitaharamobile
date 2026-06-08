using GoDaMobile.Data;
using GoDaMobile.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;
using GoDaMobile.Barcode;
using GoDaMobile.Controls;
using GoDaMobile.Services;
using System.Threading.Tasks;
using Xamarin.Essentials;
using GoDaMobile.Data.Sql.Server;
using System.ComponentModel;

namespace GoDaMobile.ViewModel
{
    public class ReceivePageViewModel : PageViewModel<ReceivePage>
    {
        private string customerCode;
        private string customerName;

        private string staffCode1;
        private string staffCode2;
        private string staffCode3;
        private string staffCode4;

        private string jan;
        private string makerCode;
        private string productCode;
        private string productName;
        private string locationNumber;

        private List<ReceivePageItemViewModel> latestItems = new List<ReceivePageItemViewModel>();

        private int numberOfStock;
        private int numberOfFree;
        private int numberOfRemaining;

        private ObservableCollection<ReceivePageItemViewModel> items = new ObservableCollection<ReceivePageItemViewModel>();

        private IScannerService scanner;

        private BarcodeInputType changingBarcodeInputType = BarcodeInputType.Unknown;

        private BatteryPowerSource batteryPowerSource = BatteryPowerSource.Unknown;

        private bool sendProcessing = false;

        private DateTime lastScanTime = DateTime.Now;

        private string janbackup; // added by TTW 20200603
        private string janbak;  // added by TTW 20200603
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        public string BarcodeData { get; set; }
        public ReceivePageViewModel()
        {
            MessagingCenter.Subscribe<App, string>(this, "barcode", (s, e) =>
            {
                Task.Delay(2000); // 20201117
                BarcodeData = e;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BarcodeData)));
                changingBarcodeInputType = BarcodeInputType.Hardware;
                bool res = IsAllLetters(BarcodeData);
                if (res == true)
                {                  
                    if (BarcodeData.Length == 11)
                    {
                        ProductCode = BarcodeData;
                    }
                    else
                    {
                        JAN = BarcodeData.PadLeft(13, '0');
                        if (janbak == null) // added by TTW 20200603
                            janbak = JAN;
                        else if (janbak == JAN)
                            janbackup = janbak;
                        else
                            janbackup = JAN;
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

        public static bool IsAllLetters(string s)
        {
            foreach (char c in s)
            {
                if (Char.IsLetter(c))
                    return false;
            }
            return true;
        }
        protected override async void OnBindPage()
        {
            await Sqlite.Instance.Get<PickingHolderTable>().InitializeAsync();          
        }
        private void Terminate()
        {
            MessagingCenter.Unsubscribe<App, string>(this, "barcode");
        }
      

        /// <summary>
        ///     JANラベルがタップされたとき。
        /// </summary>
        public ICommand JanLabelTapped
        {
            get
            {
                return new Command(async (obj) =>
                {
                    var jan = obj as Entry;

                    // バーコードリーダーオプション
                    var options = new MobileBarcodeScanningOptions
                    {
                        PossibleFormats = new List<ZXing.BarcodeFormat>()
                        {
                            ZXing.BarcodeFormat.EAN_13,
                            ZXing.BarcodeFormat.CODABAR,    // NW-7
                        }
                    };

                    // バーコードリーダーページ
                    var scanPage = new ZXingScannerPage(options);
                    await jan.Navigation.PushAsync(scanPage);

                    scanPage.OnScanResult += (result) =>
                    {
                        scanPage.IsScanning = false;

                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await jan.Navigation.PopAsync();

                            changingBarcodeInputType = BarcodeInputType.Camera;
                            if (result.BarcodeFormat == ZXing.BarcodeFormat.CODABAR)
                            {
                                // JAN = string.Format("A{0}A", result.Text);
                                string code = string.Format("A{0}A", result.Text);
                                if (code.Contains("A"))
                                {
                                    code = code.Replace("A", String.Empty);
                                    if (code.Length > 10)
                                    {
                                        ProductCode = code;
                                        await OnBarcodeChanged(BarcodeInputType.Camera);
                                    }
                                }
                            }
                            else if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                            {
                                JAN = result.Text.PadLeft(13, '0');
                                if (janbak == null) // added by TTW 20200603
                                    janbak = JAN;
                                else if (janbak == JAN)
                                    janbackup = janbak;
                                else
                                    janbackup = JAN;
                            }
                          
                            await OnBarcodeChanged(BarcodeInputType.Camera);
                        });
                    };
                });
            }
        }


        /// <summary>
        ///     JANコードが変更されたとき。
        /// </summary>
        public ICommand JanChanged
        {
            get
            {
                return new Command(async (obj) =>
                {
                    // ハードウェア入力の場合は処理をしない
                    if (changingBarcodeInputType == BarcodeInputType.Hardware
                     || changingBarcodeInputType == BarcodeInputType.Camera)
                    {
                        return;
                    }

                    // コードが入力されていない場合はクリア
                    if (string.IsNullOrEmpty(JAN))
                    {
                        ClearAll();
                        return;
                    }

                    if (JAN.Length < 13)
                    {
                        return;
                    }
                    if (janbak == null) // added by TTW 20200603
                        janbak = JAN;
                    else if (janbak == JAN)
                        janbackup = janbak;
                    else
                        janbackup = JAN;
                    await OnBarcodeChanged(BarcodeInputType.Keyboard);
                });
            }
        }

        /// <summary>
        ///     JANコード入力欄がダブルタップされたとき。
        /// </summary>
        public ICommand JanDoubleTapped
        {
            get
            {
                return new Command(() =>
                {
                    ClearAll();
                    JAN = string.Empty;
                });
            }
        }

        /// <summary>
        ///     終了ボタンがタップされたとき。
        /// </summary>
        public ICommand EndTapped
        {
            get
            {
                return new Command(async () =>
                {
                    await SendAsync(() =>
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            var page = new CheckHolderPage();
                            await Page.Navigation.PushAsync(page);

                            JAN = string.Empty;
                            ClearAll();
                        });
                    });
                });
            }
        }

        public ICommand MenuTapped // 20220817
        {
            get
            {
                return new Command(async () =>
                {
                    var page = new MainPage();
                    await Page.Navigation.PushAsync(page);
                });
            }
        }

        /// <summary>
        ///     確定ボタンがタップされたとき。
        /// </summary>
        public ICommand SendTapped
        {
            get
            {
                return new Command(async (obj) =>
                {
                    await SendAsync(() =>
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            ClearAll();
                            JAN = string.Empty;
                            var view = (View)obj;
                            view.Focus();
                        });
                    });
                });
            }
        }

        /// <summary>
        ///     オペレーター変更ボタンがタップされたとき。
        /// </summary>
        public ICommand ChangeOperator
        {
            get
            {
                return new Command(async() =>
                {
                    await OperatorPopupPage.PushPopupAsync(Page.Navigation);
                });
            }
        }

        /// <summary>
        ///     設定ボタンがタップされたとき。
        /// </summary>
        public ICommand OpenSetting
        {
            get
            {
                return new Command(async () =>
                {
                    var settingPage = new SettingPage();
                    await Page.Navigation.PushAsync(settingPage);
                    await settingPage.PageClosedTask;
                });
            }
        }

        /// <summary>
        ///     バージョン情報を表示
        /// </summary>
        public ICommand OpenVersion
        {
            get
            {
                return new Command(async() =>
                {
                    var versionPage = new VersionPage();
                    await Page.Navigation.PushAsync(versionPage);
                });
            }
        }

        public ICommand Exit
        {
            get => new Command(() =>
            {
                MessagingCenter.Unsubscribe<App, string>(this, "barcode");
                DependencyService.Get<IApplicationService>().Exit();
            });
        }

        private async Task OnBarcodeChanged(BarcodeInputType input)
        {
            if (sendProcessing)
            {
                return;
            }
            sendProcessing = true;

            try
            {
                // 20200603

                if (janbackup != janbak)
                {
                    // 現在の情報を保存
                    await SendAsync(() => { });
                }
                else if (janbak != null)
                {
                    if (Items.Count != 0)
                    {
                        Items[0].NumberOfInspection += 1;
                        return;
                    }
                }
                //
                // 現在の情報を送信(保存)
                //await SendAsync(() => { }); // command by TTW 2020063

                // バーコード以外のデータを消去
                Device.BeginInvokeOnMainThread(() =>
                {
                    ClearAll();
                });

                // 直送データ
                var items = new List<ReceivePageItemViewModel>();
                var directItems = new List<ReceivePageItemViewModel>();

                using (var connection = SqlServer.Connect())
                {
                    DataTable tb = new DataTable();
                    if (!string.IsNullOrEmpty(JAN))
                    {
                        // 商品情報を取得表示
                        tb = connection.ExecuteQuery(
                           "SELECT バーコード,商品コード, メーカー品番, 規格, 商品名, 棚番, 現在在庫数, 受注残数, 発注残数 FROM T商品マスタ WHERE バーコード = @JAN",
                           new[] { new SqlParameter("@JAN", JAN) }
                       );
                    }
                    else if (!string.IsNullOrEmpty(ProductCode))
                    {
                        tb = connection.ExecuteQuery(
                            "SELECT バーコード,商品コード, メーカー品番, 規格, 商品名, 棚番, 現在在庫数, 受注残数, 発注残数 FROM T商品マスタ WHERE 商品コード = @CODE",
                            new[] { new SqlParameter("@CODE", ProductCode) }
                        );
                    }
                    // JANコードの重複チェック
                    if (tb.Rows.Count > 1)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            Page.DisplayAlert("重複", "JANコードが重複しています。", "OK");
                        });
                        sendProcessing = false;
                        return;
                    }
                    else if (tb.Rows.Count == 0) // 20201201
                    {
                        await Page.DisplayAlert("", "データが ありません !", "OK");                    
                        return;
                    }
                    else
                    {
                        var productCode = tb.Rows[0]["商品コード"].ToString();
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            var row = tb.Rows[0];
                            JAN = row["バーコード"].ToString().Trim();
                            MakerCode = row["規格"].ToString();
                            ProductCode = row["商品コード"].ToString();
                            ProductName = row["商品名"].ToString();
                            LocationNumber = row["棚番"].ToString();
                            NumberOfStock = (int)decimal.Parse(row["現在在庫数"].ToString());
                            NumberOfFree = NumberOfStock - (int)decimal.Parse(row["受注残数"].ToString());
                            NumberOfRemaining = (int)decimal.Parse(row["発注残数"].ToString());
                        });

                        var sql = new SqlBuilder();

                        // 発注情報を取得
                        sql.Clear();
                        sql.Append("SELECT 発注連番, 受注番号, T.略名 AS 得名, 発注数, 入荷累計数, 発注番号, 発注行番号, 発注連番, S2.略名 AS 仕名, H.仕入担当者コード AS 担当者コード, 担当者名");
                        sql.Append(", (発注数 - 仕入累計数) AS 数量, 発注数");
                        sql.Append(", (0.0) AS 受注残数");
                        sql.Append(", (発注数 - H.仕入累計数) AS 発注残数");
                        sql.Append(", ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE ISNULL(H.発注番号, 0) = I.発注番号 AND ISNULL(H.発注行番号, 0) = I.発注行番号 AND ISNULL(H.受注番号, 0) = I.受注番号), 0) AS 検品数");
                        sql.Append(", (SELECT MAX(処理日) FROM T検品データ AS I WHERE H.発注番号 = I.発注番号 AND H.発注行番号 = I.発注行番号 AND H.受注番号 = I.受注番号) AS 最終処理日");
                        sql.Append(", (SELECT MIN(処理日) FROM T検品データ AS I WHERE H.発注番号 = I.発注番号 AND H.発注行番号 = I.発注行番号 AND H.受注番号 = I.受注番号) AS 初回処理日");
                        sql.Append(", 0.0 AS 売上累計数");
                        sql.Append(" FROM T発注ファイル AS H");
                        sql.Append("  JOIN T商品マスタ AS P ON H.商品コード = P.商品コード");
                        sql.Append("  LEFT JOIN T担当者マスタ AS S ON H.仕入担当者コード = S.担当者コード");
                        sql.Append("  LEFT JOIN T得意先マスタ AS T ON H.得意先コード = T.得意先コード");
                        sql.Append("  LEFT JOIN T仕入先マスタ AS S2 ON H.仕入先コード = S2.仕入先コード");

                        sql.Append(" WHERE P.商品コード = @CODE");
                        sql.Append(" AND H.完了フラグ = 0"); // 20210105
                        sql.Append("  AND (H.得意先コード IS NULL OR H.得意先コード = '')");
                        sql.Append("  AND 発注数 > (仕入累計数 + ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE H.発注番号 = I.発注番号 AND H.発注行番号 = I.発注行番号), 0))");
                        sql.Append("  AND (発注数 - 仕入累計数) > 0");

                        sql.Append(" ORDER BY 発注番号 ASC");

                        var table = connection.ExecuteQuery(
                            sql.ToString(),
                            new SqlParameter("@CODE", productCode)
                        );

                        System.Diagnostics.Debug.WriteLine(sql);

                        foreach (DataRow row in table.Rows)
                        {
                            var item = new ReceivePageItemViewModel(this)
                            {
                                Type = PickingHolderItemType.Purchase,
                                Id = (int)row["発注連番"],

                                OperatorCode = row["担当者コード"].ToString(),
                                OperatorName = row["担当者名"].ToString(),

                                ReceiveOrderNo = (int?)row["受注番号"],
                                ReceiveOrderLineNo = 0,

                                CustomerName = row["得名"].ToString(),
                                PurchaseName = row["仕名"].ToString(),

                                NumberOfReceived = null,
                                NumberOfPurchase = (int)(decimal)row["発注残数"],
                                NumberOfRealReceived = 0,

                                PurchaseOrderNo = (int?)row["発注番号"],
                                PurchaseOrderLineNo = (int?)row["発注行番号"],

                                NumberOfInspection = (int)(decimal)row["検品数"],
                                NumberOfSales = (int?)(decimal)row["売上累計数"],
                            };
                            item.IsChecked = item.NumberOfInspection > 0;
                            if (!row.IsNull("最終処理日"))
                            {
                                item.LastTimestamp = (DateTime)row["最終処理日"];
                            }
                            if (!row.IsNull("初回処理日"))
                            {
                                item.FirstTimestamp = (DateTime)row["初回処理日"];
                            }

                            item.CustomerName = "在庫 " + row["担当者名"].ToString();

                            var holder = await Sqlite.Instance.Get<PickingHolderTable>().GetItemByPurchaseAsync(GlobalSettings.Instance.Operator.Code, productCode, item.PurchaseOrderNo, item.PurchaseOrderLineNo, item.ReceiveOrderNo, item.ReceiveOrderLineNo);
                            if (holder != null)
                            {
                                item.IsHolder = latestItems.Contains(item);
                                item.NumberOfInspection = holder.NumberOfInspection;
                            }

                            items.Add(item);
                        }

                        // 発注＆受注情報を取得表示
                        sql.Clear();
                        sql.Append("SELECT 受注連番, R.受注番号, R.受注行番号, T.略名 AS 得名, 受注数, 売上累計数, R.発注番号, R.発注連番, S2.略名 AS 仕名, 売上区分コード, S.担当者コード, 担当者名");
                        sql.Append(", (R.受注数 - 仕入累計数) AS 数量, R.受注数");
                        sql.Append(", (R.受注数 - 売上累計数) AS 受注残数");
                        //  sql.Append(", (R.受注数 - 仕入累計数) AS 発注残数");
                        sql.Append(", (H.発注数 - H.仕入累計数) AS 発注残数"); // 20201217
                        sql.Append(", R.売上累計数");
                        sql.Append(", ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.発注番号 = I.発注番号 AND R.受注行番号 = I.発注行番号 AND R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), 0) AS 検品数");
                        sql.Append(", ISNULL((SELECT MAX(処理日) FROM T検品データ AS I WHERE R.発注番号 = I.発注番号 AND R.受注行番号 = I.発注行番号 AND R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), '2000-01-01') AS 最終処理日");
                        sql.Append(", ISNULL((SELECT MIN(処理日) FROM T検品データ AS I WHERE R.発注番号 = I.発注番号 AND R.受注行番号 = I.発注行番号 AND R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), '2000-01-01') AS 初回処理日");
                        sql.Append(" FROM T受注ファイル AS R");
                        sql.Append("  JOIN T商品マスタ AS P ON R.商品コード = P.商品コード");
                        sql.Append("  LEFT JOIN T発注ファイル AS H ON R.発注番号 = H.発注番号 AND R.受注行番号 = H.発注行番号 "); 
                        sql.Append("  LEFT JOIN T担当者マスタ AS S ON R.担当者コード = S.担当者コード");
                        sql.Append("  LEFT JOIN T得意先マスタ AS T ON R.得意先コード = T.得意先コード");
                        sql.Append("  LEFT JOIN T仕入先マスタ AS S2 ON R.仕入先コード = S2.仕入先コード");
                        sql.Append("  WHERE P.商品コード = @CODE");
                        sql.Append("  And (R.回答名  not like '!!%' or R.回答名 is null)"); // 20200723
                        sql.Append("  AND R.完了フラグ = 0");
                        sql.Append("  AND R.発注有無区分 <> 0");
                        sql.Append("  AND (R.受注数 - 仕入累計数) > 0");
                        sql.Append("  AND (R.仕入先コード IS NOT NULL OR R.仕入先コード <> '')");

                        sql.Append("  AND 受注数 > (仕入累計数 + ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), 0))");

                        sql.Append(" ORDER BY R.発注番号 ASC");

                        table = connection.ExecuteQuery(
                           sql.ToString(),
                           new SqlParameter("@CODE", productCode)
                       );

                        System.Diagnostics.Debug.WriteLine(sql);

                        foreach (DataRow row in table.Rows)
                        {
                            var item = new ReceivePageItemViewModel(this)
                            {
                                Type = PickingHolderItemType.Received,
                                Id = (int)row["受注連番"],

                                OperatorCode = string.Format("{0}", row["担当者コード"]),
                                OperatorName = row["担当者名"].ToString(),

                                ReceiveOrderNo = (int?)row["受注番号"],
                                ReceiveOrderLineNo = int.Parse(row["受注行番号"].ToString()),
                                CustomerName = string.Format("{0}", row["得名"]),

                                NumberOfReceived = (int)(decimal)row["受注残数"],
                                NumberOfPurchase = (int)(decimal)row["発注残数"],
                                NumberOfRealReceived = (int)(decimal)row["受注数"],

                                PurchaseOrderNo = (int?)row["発注番号"],
                                PurchaseOrderLineNo = int.Parse(row["受注行番号"].ToString()),
                                PurchaseName = row["仕名"].ToString(),

                                NumberOfInspection = (int)(decimal)row["検品数"],
                                NumberOfSales = (int?)(decimal)row["売上累計数"],
                            };
                            item.IsChecked = item.NumberOfInspection > 0;

                            if (!row.IsNull("最終処理日"))
                            {
                                item.LastTimestamp = (DateTime)row["最終処理日"];
                            }
                            if (!row.IsNull("初回処理日"))
                            {
                                item.FirstTimestamp = (DateTime)row["初回処理日"];
                            }

                            var holder = await Sqlite.Instance.Get<PickingHolderTable>().GetItemByReceivedAndPurchaseAsync(GlobalSettings.Instance.Operator.Code, productCode, item.PurchaseOrderNo, item.PurchaseOrderLineNo, item.ReceiveOrderNo, item.ReceiveOrderLineNo);
                            if (holder != null)
                            {
                                item.IsHolder = latestItems.Contains(item);
                                item.NumberOfInspection = holder.NumberOfInspection;
                            }

                            // 直送
                            if (row["売上区分コード"].ToString() == "4")
                            {
                                directItems.Add(item);
                                continue;
                            }
                            items.Add(item);
                        }


                        // 発注番号順に並び替え
                        items.Sort(new ReceivePageItemComparer());


                        // 受注情報を取得表示
                        sql.Clear();
                        sql.Append("SELECT 受注連番, R.受注番号, 受注行番号, T.略名 AS 得名, 受注数, 売上累計数, H.発注番号, 受注行番号, H.発注連番, S2.略名 AS 仕名, 売上区分コード, S.担当者コード, 担当者名");
                        sql.Append(", (R.受注数 - 売上累計数) AS 数量, R.受注数");
                        sql.Append(", (R.受注数 - 売上累計数) AS 受注残数");
                        sql.Append(", (0.0) AS 発注残数");
                        sql.Append(", ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.発注番号 = I.発注番号 AND R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), 0) AS 検品数");
                        sql.Append(", (SELECT MAX(処理日) FROM T検品データ AS I WHERE R.発注番号 = I.発注番号 AND R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数) AS 最終処理日");
                        sql.Append(", (SELECT MIN(処理日) FROM T検品データ AS I WHERE R.発注番号 = I.発注番号 AND R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数) AS 初回処理日");
                        sql.Append(", R.売上累計数");

                        sql.Append(" FROM T受注ファイル AS R");
                        sql.Append("  JOIN T商品マスタ AS P ON R.商品コード = P.商品コード");
                        sql.Append("  LEFT JOIN T発注ファイル AS H ON R.発注番号 = H.発注番号 and R.受注行番号 = H.発注行番号 ");//20260524
                        sql.Append("  LEFT JOIN T担当者マスタ AS S ON R.担当者コード = S.担当者コード");
                        sql.Append("  LEFT JOIN T得意先マスタ AS T ON R.得意先コード = T.得意先コード");
                        sql.Append("  LEFT JOIN T仕入先マスタ AS S2 ON R.仕入先コード = S2.仕入先コード");

                        sql.Append(" WHERE P.商品コード = @CODE");
                        sql.Append("  And (R.回答名  not like '!!%' or R.回答名 is null)"); // 20200723
                        sql.Append("  AND R.完了フラグ = 0");
                        sql.Append("  AND (R.仕入先コード IS NULL OR R.仕入先コード = '')");
                        sql.Append("  AND R.受注数 > (売上累計数 + ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), 0))");

                        sql.Append(" ORDER BY R.受注番号 ASC");

                        table = connection.ExecuteQuery(
                            sql.ToString(),
                            new SqlParameter("@CODE", productCode)
                        );

                        System.Diagnostics.Debug.WriteLine(sql);

                        foreach (DataRow row in table.Rows)
                        {
                            var item = new ReceivePageItemViewModel(this)
                            {
                                Type = PickingHolderItemType.Received,
                                Id = (int)row["受注連番"],

                                OperatorCode = row["担当者コード"].ToString(),
                                //OperatorName = row["担当者名"].ToString(),

                                ReceiveOrderNo = (int?)row["受注番号"],
                                ReceiveOrderLineNo = int.Parse(row["受注行番号"].ToString()),
                                CustomerName = string.Format("{0}", row["得名"]),

                                NumberOfReceived = !row.IsNull("受注残数") ? (int?)(decimal)row["受注残数"] : null,
                                NumberOfPurchase = null,
                                NumberOfRealReceived = (int)(decimal)row["受注数"],

                                PurchaseOrderLineNo = null,
                                PurchaseName = row["仕名"].ToString(),

                                NumberOfInspection = (int)(decimal)row["検品数"],
                                NumberOfSales = (int?)(decimal)row["売上累計数"],
                            };
                            item.IsChecked = item.NumberOfInspection > 0;
                            if (!row.IsNull("最終処理日"))
                            {
                                item.LastTimestamp = (DateTime)row["最終処理日"];
                            }
                            if (!row.IsNull("初回処理日"))
                            {
                                item.FirstTimestamp = (DateTime)row["初回処理日"];
                            }

                            var holder = await Sqlite.Instance.Get<PickingHolderTable>().GetItemByReceivedAsync(GlobalSettings.Instance.Operator.Code, productCode, item.PurchaseOrderNo, item.PurchaseOrderLineNo, item.ReceiveOrderNo, item.ReceiveOrderLineNo);
                            if (holder != null)
                            {
                                item.IsHolder = latestItems.Contains(item);
                                item.NumberOfInspection = holder.NumberOfInspection;
                            }

                            if (row["売上区分コード"].ToString() == "4")
                            {
                                directItems.Add(item);
                                continue;
                            }
                            items.Add(item);
                        }

                        // 直送データを最後に追加
                        foreach (var item in directItems)
                        {
                            item.IsDirect = true;
                            items.Add(item);
                        }
                       
                        // 検品済みデータを読み込む
                        Inspection.LoadScannedPurchaseItems(connection, productCode, items, this);
                        Inspection.LoadScannedItems(connection, productCode, items, this);
                        Inspection.LoadScannedReceiveItems(connection, productCode, items, this);
                    }

                    Device.BeginInvokeOnMainThread(() =>
                    {
                        foreach (var item in items)
                        {
                            item.NumberOfCheckedInspection = item.NumberOfInspection;
                        }

                        // 先頭のデータの検品数に1加算
                        if (items.Count > 0)
                        {
                            var item = items[0];

                            // 直送ではなくスキャン済みでもない
                            if (!item.IsDirect && item.IsUnchecked && item.NumberOfInspection == 0
                                    /*&& (latestItems.Count == 0 || latestItems.Contains(item))*/)
                            {
                                // 受注データ以外
                                if (item.GetOrderType() != OrderType.Received)
                                {
                                    if (item.NumberOfPurchase > item.NumberOfInspection)//20200513 TTW
                                        item.NumberOfInspection++;
                                }
                            }
                        }

                        // 明細データをリストに表示
                        Items = new ObservableCollection<ReceivePageItemViewModel>(items);


                        if (Items.Count == 0)
                        {
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(500));
                            Page.DisplayAlert("検索", "受注残、発注残がありません", "OK");
                        }
                        else
                        {
                            // 確認バイブレーション
                            Vibration.Vibrate(TimeSpan.FromMilliseconds(100));
                        }

                        // 明細スクロール
                        var inspection = Page.FindByName("inspection") as InspectionGridView;
                        inspection.ScrollView.ScrollToAsync(0, 0, false);

                        // バーコード欄を選択状態に設定
                        if (Page.FindByName("JANEntry") is DataGridJanEntry entry)
                        {
                            if (!string.IsNullOrEmpty(entry.Text))
                            {
                                entry.CursorPosition = 0;
                                entry.SelectionLength = entry.Text.Length;
                            }

                            // フォーカスを逃がしてキーボードを隠す
                            entry.Unfocus();
                        }

                        // 入力種別を初期化
                        changingBarcodeInputType = BarcodeInputType.Unknown;

                        sendProcessing = false;
                    });
                }
            }
            finally
            {
                sendProcessing = false;
            }
        }


        /// <summary>
        ///     現在の検品状況を登録
        /// </summary>
        private Task SendAsync(Action completed = null)
        {
            return Task.Run(async () =>
            {
                try
                {
                    latestItems.Clear();
                    if (Items.Count == 0)
                    {
                        return;
                    }

                    using (var connection = SqlServer.Connect())
                    {
                        try
                        {
                            connection.BeginTransaction();
                            await Inspection.SendInspectionsAsync(connection, Items, ProductCode, latestItems);
                            connection.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            connection.RollbackTransaction();

                            Device.BeginInvokeOnMainThread(() =>
                            {
                                Page.DisplayAlert("エラー", ex.Message, "OK");
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    completed?.Invoke();
                }
            });
        }

        /// <summary>
        ///     入力ボックスなど全ての表示をリセットします。
        /// </summary>
        private void ClearAll()
        {
            MakerCode = string.Empty;
            CustomerCode = string.Empty;
            CustomerName = string.Empty;
            StaffCode1 = string.Empty;
            StaffCode2 = string.Empty;
            StaffCode3 = string.Empty;
            StaffCode4 = string.Empty;
            ProductCode = string.Empty;
            ProductName = string.Empty;
            LocationNumber = string.Empty;
            NumberOfStock = 0;
            NumberOfFree = 0;
            NumberOfRemaining = 0;
            Items.Clear();
        }


        /// <summary>
        ///     得意先コード
        /// </summary>
        public string CustomerCode
        {
            get { return this.customerCode; }
            set
            {
                this.customerCode = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        ///     得意先名
        /// </summary>
        public string CustomerName
        {
            get { return customerName; }
            set
            {
                customerName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     担当者コード1
        /// </summary>
        public string StaffCode1
        {
            get { return staffCode1; }
            set
            {
                staffCode1 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     担当者コード2
        /// </summary>
        public string StaffCode2
        {
            get { return staffCode2; }
            set
            {
                staffCode2 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     担当者コード3
        /// </summary>
        public string StaffCode3
        {
            get { return staffCode3; }
            set
            {
                staffCode3 = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     担当者コード4
        /// </summary>
        public string StaffCode4
        {
            get { return staffCode4; }
            set
            {
                staffCode4 = value;
                OnPropertyChanged();
            }
        }


        /// <summary>
        ///     JANコード
        /// </summary>
        public string JAN
        {
            get { return jan; }
            set
            {
                jan = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     メーカー品番
        /// </summary>
        public string MakerCode
        {
            get { return makerCode; }
            set
            {
                makerCode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     棚番
        /// </summary>
        public string LocationNumber
        {
            get { return locationNumber; }
            set
            {
                locationNumber = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     商品コード
        /// </summary>
        public string ProductCode
        {
            get { return productCode; }
            set
            {
                productCode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     商品名
        /// </summary>
        public string ProductName
        {
            get { return productName; }
            set
            {
                productName = value;
                OnPropertyChanged();
            }
        }


        /// <summary>
        ///     在庫数
        /// </summary>
        public int NumberOfStock
        {
            get { return numberOfStock; }
            set
            {
                numberOfStock = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     可能数
        /// </summary>
        public int NumberOfFree
        {
            get { return numberOfFree; }
            set
            {
                numberOfFree = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     発注残
        /// </summary>
        public int NumberOfRemaining
        {
            get { return numberOfRemaining; }
            set
            {
                numberOfRemaining = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     明細一覧
        /// </summary>
        public ObservableCollection<ReceivePageItemViewModel> Items
        {
            get { return items; }
            private set
            {
                items = value;
                OnPropertyChanged();
            }
        }
    }
}
