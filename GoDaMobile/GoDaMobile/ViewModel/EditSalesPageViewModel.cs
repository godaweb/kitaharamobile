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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using ZXing.Mobile;
using ZXing.Net.Mobile.Forms;

namespace GoDaMobile.ViewModel
{
    class EditSalesPageItemViewModelLite
    {
        public int? id;
        public int? qty;
    }

    public class EditSalesPageViewModel : PageViewModel<EditPage>
    {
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


        /// <summary>
        ///     オペレーターコード
        /// </summary>
        private string operatorCode;

        /// <summary>
        ///     オペレーター名
        /// </summary>
        private string operatorName;

        /// <summary>
        ///     検索対象期間開始日
        /// </summary>
        private string beginingDate;

        /// <summary>
        ///     検索対象期間終了日
        /// </summary>
        private string endingDate;

        /// <summary>
        ///     JANコード
        /// </summary>
        private string jan;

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

        /// <summary>
        ///     明細一覧
        /// </summary>
        private ObservableCollection<EditSalesPageItemViewModel> items = new ObservableCollection<EditSalesPageItemViewModel>();

        /// <summary>
        ///     明細一覧変更比較用
        /// </summary>
        private List<EditSalesPageItemViewModelLite> backups = new List<EditSalesPageItemViewModelLite>();

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public EditSalesPageViewModel()
        {
            //ems = new ObservableCollection<EditPageItemViewModel>()
            var end = DateTime.Now;
            var begin = end.Subtract(new TimeSpan(2, 0, 0, 0)); // 二日前

            beginingDate = string.Format("{0:yyyy/MM/dd}", begin);
            endingDate = string.Format("{0:yyyy/MM/dd}", end);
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
        ///     オペレーターコードを取得または設定します。
        /// </summary>
        public string OperatorCode
        {
            get => operatorCode;
            set
            {
                operatorCode = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     オペレーター名を取得または設定します。
        /// </summary>
        public string OperatorName
        {
            get => operatorName;
            set
            {
                operatorName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     検索対象期間開始日を取得または設定します。
        /// </summary>
        public String BeginingDate
        {
            get => beginingDate;
            set
            {
                beginingDate = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     検索対象期間終了日を取得または設定します。
        /// </summary>
        public string EndingDate
        {
            get => endingDate;
            set
            {
                endingDate = value;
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
        public ObservableCollection<EditSalesPageItemViewModel> Items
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
        ///     更新ボタンがタップされたとき。
        /// </summary>
        public ICommand UpdateTappedCommand
        {
            get => new Command(async (p) =>
            {
                if (await Save(false))
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        ClearAll();
                        JAN = string.Empty;
                        FocusOperatorCode();
                    });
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
                if (await Save(false))
                {
                    Device.BeginInvokeOnMainThread(async() =>
                    {
                        ClearAll();
                        JAN = string.Empty;

                        await Page.Navigation.PopModalAsync();
                    });
                }
            });
        }

        /// <summary>
        ///     表示ボタンがタップされたとき。
        /// </summary>
        public ICommand RunQuery
        {
            get => new Command(async () =>
            {
                FormatWhenMonthAndDay();

                if (await SelectWithCondition())
                {
                    /*Device.BeginInvokeOnMainThread(() =>
                    {
                        ClearAll();
                        JAN = string.Empty;

                        //await Page.Navigation.PopModalAsync();
                    });*/
                }
            });
        }

        void FormatWhenMonthAndDay()
        {
            var currentYear = DateTime.Now.Year.ToString();
            // 開始について
            if (beginingDate != null)
            {
                // 2文字の時
                if (beginingDate.Length == 2)
                {
                    BeginingDate = currentYear + "/0" + beginingDate.Substring(0, 1) + "/0" + beginingDate.Substring(1);
                }
                // 3文字の時
                if (beginingDate.Length == 3)
                {
                    BeginingDate = currentYear + "/0" + beginingDate.Substring(0, 1) + '/' + beginingDate.Substring(1);
                }
                // 4文字の時
                if (beginingDate.Length == 4)
                {
                    BeginingDate = currentYear + '/' + beginingDate.Substring(0, 2) + '/' + beginingDate.Substring(2);
                }
            }

            // 終了について
            if (endingDate != null)
            {
                // 2文字の時
                if (endingDate.Length == 2)
                {
                    EndingDate = currentYear + "/0" + endingDate.Substring(0, 1) + "/0" + endingDate.Substring(1);
                }
                // 3文字の時
                if (endingDate.Length == 3)
                {
                    EndingDate = currentYear + "/0" + endingDate.Substring(0, 1) + '/' + endingDate.Substring(1);
                }
                // 4文字の時
                if (endingDate.Length == 4)
                {
                    EndingDate = currentYear + '/' + endingDate.Substring(0, 2) + '/' + endingDate.Substring(2);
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
        /// フィールドアクション - OPコード
        ///

        /// <summary>
        ///     OPコードラベルがタップされたとき。
        /// </summary>
        public ICommand OperatorCodeLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     OPコードが変更されたとき。
        /// </summary>
        public ICommand OperatorCodeChangedCommand
        {
            get => new Command((p) =>
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(operatorCode))
                    {
                        using (var connection = SqlServer.Connect())
                        {
                            var operator_ = connection.SearchOperator(operatorCode);
                            if (operator_ != null && !string.IsNullOrEmpty(operator_["オペレーター名"].ToString()))
                            {
                                OperatorName = operator_["オペレーター名"].ToString();
                                OperatorCode = operator_["オペレーターコード"].ToString();
                                FocusOperatorCode();
                                return;
                            }
                            else
                            {
                                if (operatorCode.Length == 2)
                                {
                                    OperatorName = "該当なし";
                                    //operatorCode = null;
                                }
                                else
                                {
                                    OperatorName = "";
                                }
                                return;
                            }
                        }
                    }
                }
                finally
                {
                }
                OperatorName = string.Empty;
            });
        }

        /// <summary>
        ///     OPコードの入力終了時。
        /// </summary>
        public ICommand OperatorCodeReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 検品日開始
        ///

        /// <summary>
        ///     検品日開始ラベルがタップされたとき。
        /// </summary>
        public ICommand BeginingDateLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     検品日開始が変更されたとき。
        /// </summary>
        public ICommand BeginingDateChangedCommand
        {
            get => new Command((p) =>
            {
                // 5文字の時
                if (beginingDate.Length == 5)
                {
                    // 末尾が/でない場合
                    if (beginingDate.Substring(4) != "/")
                    {
                        BeginingDate = beginingDate.Substring(0, 4) + '/' + beginingDate.Substring(4);
                    }
                }
                else if (beginingDate.Length == 8)
                {
                    // 末尾が/でない場合
                    if (beginingDate.Substring(7) != "/")
                    {
                        BeginingDate = beginingDate.Substring(0, 7) + '/' + beginingDate.Substring(7);
                    }
                }
            });
        }

        /// <summary>
        ///     検品日開始の入力終了時。
        /// </summary>
        public ICommand BeginingDateReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - 検品日終了
        ///

        /// <summary>
        ///     検品日終了ラベルがタップされたとき。
        /// </summary>
        public ICommand EndingDateLabelTappedCommand { get => OnCommonFocusAction(); }

        /// <summary>
        ///     検品日終了が変更されたとき。
        /// </summary>
        public ICommand EndingDateChangedCommand
        {
            get => new Command((p) =>
            {
                if (endingDate.Length == 5)
                {
                    // 一歩手前の文字が3文字だった場合
                    if (endingDate.Substring(4) != "/")
                    {
                        EndingDate = endingDate.Substring(0, 4) + '/' + endingDate.Substring(4);
                    }
                }
                else if (endingDate.Length == 8)
                {
                    // 一歩手前の文字が3文字だった場合
                    if (endingDate.Substring(7) != "/")
                    {
                        EndingDate = endingDate.Substring(0, 7) + '/' + endingDate.Substring(7);
                    }
                }
            });
        }

        /// <summary>
        ///     検品日終了の入力終了時。
        /// </summary>
        public ICommand EndingDateReturnCommand { get => OnCommonFocusAction(); }

        ////////////////////////////////////////////////////////////////////////
        ///
        /// フィールドアクション - JANコード
        ///

        /// <summary>
        ///     JANコードラベルがタップされたとき。
        /// </summary>
        public ICommand JanCodeLabelTappedCommand
        {
            get => new Command(async(p) =>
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
                            JAN = string.Format("A{0}A", result.Text);
                        }
                        else if (result.BarcodeFormat == ZXing.BarcodeFormat.EAN_13)
                        {
                            // 0をパディング(先頭0対策)
                            JAN = result.Text.PadLeft(13, '0');
                        }

                        // バーコード変更イベント
                        //await OnBarcodeChanged(BarcodeInputType.Camera);
                        OnBarcodeChanged(BarcodeInputType.Camera);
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
                // ハードウェア入力の場合は処理をしない
                if (barcodeInputType == BarcodeInputType.Hardware
                 || barcodeInputType == BarcodeInputType.Camera)
                {
                    return;
                }

                // なぜか.が入ってくる場合があり、除去する
                jan = jan.Replace(".", "");

                // コードが入力されていない場合はクリア
                if (string.IsNullOrEmpty(JAN))
                {
                    ClearResult();
                    return;
                }

                // コードは最低限13桁必要
                if (JAN.Length < 13)
                {
                    scannedJan = string.Empty;
                    return;
                }

                //await OnBarcodeChanged(BarcodeInputType.Keyboard);
                OnBarcodeChanged(BarcodeInputType.Keyboard);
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
            get => new Command(async() =>
            {
                await OperatorPopupPage.PushPopupAsync(Page.Navigation);
            });
        }

        /// <summary>
        ///     設定画面表示コマンド。
        /// </summary>
        public ICommand OpenSettingCommand
        {
            get => new Command(async() =>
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
            get => new Command(async() =>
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
            // MessagingCenter.Subscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned", OnScanned);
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

            // フォーカスを設定
            FocusOperatorCode();
        }

        private void OnScanned(string code)
        {
            bool res = IsAllLetters(code);
            if (code.Length == 11 && res == true)
            {
                ProductCode = code;
                if (JAN != null)
                    OnBarcodeChanged(BarcodeInputType.Hardware);
            }
            else
            {
                JAN = res == true? code.PadLeft(13, '0'): String.Empty;

                if (JAN.Length == 13 && res == true)//20200710
                {
                    scannedJan = JAN;
                    OnBarcodeChanged(BarcodeInputType.Hardware);
                }
                else
                    JAN = String.Empty;//20200710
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
            //   MessagingCenter.Unsubscribe<IScannerService, ScannerEventArgs>(scanner, "Scanned");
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
        private async void FocusOperatorCode()
        {
            await Task.Delay(500);
            Device.BeginInvokeOnMainThread(() =>
            {
                var detail = Page.FindByName<EditSalesProductDetailView>("Detail");
                if (detail == null)
                {
                    return;
                }
                var entry = detail.FindByName<DataGridJanEntry>("OperatorCode");
                //entry.Focus();
            });
        }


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

            // 13桁に補正(先頭0対策)
            JAN = e.Code.PadLeft(13, '0');
            scannedJan = JAN;

            // バーコード処理
            //await OnBarcodeChanged(BarcodeInputType.Hardware);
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

            Device.BeginInvokeOnMainThread(async () =>
            {
                FormatWhenMonthAndDay();

                if (await SelectWithCondition())
                {
                    /*Device.BeginInvokeOnMainThread(() =>
                    {
                        ClearAll();
                        JAN = string.Empty;

                        //await Page.Navigation.PopModalAsync();
                    });*/
                }
            });

            processing = false;

            // 入力種別を初期化
            barcodeInputType = BarcodeInputType.Unknown;
        }

        /// <summary>
        ///     現在の情報を保存
        /// </summary>
        private async Task<bool> Save(bool checkCount)
        {
            try
            {
                if (Items.Count == 0)
                {
                    return true;
                }

                // 差分検出
                var targets = new List<EditSalesPageItemViewModel>();
                var length = backups.Count;
                for (int index = 0; index < length; index++)
                {
                    var item = items[index];
                    var backup = backups[index];

                    if (backup.id != item.InspectionId)
                        continue;

                    if (item.InspectionQty != backup.qty)
                        targets.Add(item);
                }

                if (checkCount && targets.Count == 0)
                {
                    await Page.DisplayAlert("情報", "更新の必要がありません。", "OK");
                    return false;
                }

                using (var connection = SqlServer.Connect())
                {
                    try
                    {
                        connection.BeginTransaction();
                        foreach (var target in targets)
                        {
                            if (!connection.UpdateSalesSave(this, target))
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


        /// <summary>
        ///     すべての入力項目をリセットします。
        /// </summary>
        private void ClearAll()
        {
            OperatorCode = string.Empty;
            OperatorName = string.Empty;
            BeginingDate = string.Empty;
            EndingDate = string.Empty;
            JAN = string.Empty;
            ClearResult();
        }

        /// <summary>
        ///     すべての検索結果をリセットします。
        /// </summary>
        private void ClearResult()
        {
            //MakerCode = string.Empty;
            //ProductCode = string.Empty;
            //ProductName = string.Empty;
            //LocationNumber = string.Empty;
            //NumberOfStock = 0;
            //NumberOfFree = 0;
            //NumberOfRemaining = 0;
            //Barcode = null;

            Items?.Clear(); // 明細一覧
            backups.Clear();
        }

        /// <summary>
        ///     現在の情報を保存
        /// </summary>
        private async Task<bool> SelectWithCondition()
        {
            if (processing)
            {
                return false;
            }
            if ((operatorCode + beginingDate + endingDate + jan) == "")
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Page.DisplayAlert("検索", "全検索は時間がかかるので出来ません。\r\nいずれか一つの入力が必須です。", "OK");
                });
                return false;
            }
            processing = true;

            try
            {
                // 現在の情報を保存
                if (!await Save(false))
                {
                    return false;
                }

                using (var connection = SqlServer.Connect())
                {
                    // JANコードの入力がある場合はチェックする
                    if (JAN != null && JAN != "")
                    {
                        // JANコードおよび商品コードによる商品検索
                        System.Data.DataRow row = connection.SearchProduct(JAN);
                        if (row == null)
                        {
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                await Page.DisplayAlert("検索", "JANコードまたは商品コードが見つかりませんでした。", "OK");
                            });
                            return false;
                        }
                    }

                    var items = new ObservableCollection<EditSalesPageItemViewModel>();
                    //items.Clear();
                    backups.Clear();
                    Task<System.Data.DataRow[]> task = Task.Run(() => {
                         return connection.QuerySalesDataEditing(operatorCode, beginingDate, endingDate, jan);
                    });
                    System.Data.DataRow[] rows = task.Result;
                    foreach (var rs in rows)
                    {
                        // モデルを生成
                        var item = new EditSalesPageItemViewModel(this)
                        {
                            ReceiveOrderNo = rs["受注番号"].ToString() + "-" + rs["受注行"].ToString(),
                            PurchaseOrderNo = rs["発注番号"].ToString() + "-" + rs["受注行"].ToString(),
                            ChargerName = rs["担当者コード"].ToString() + rs["担当者名"].ToString(),
                            CustomerCode = rs["得意先コード"].ToString(),
                            CustomerName = rs["得名"].ToString(),
                            ManufactureName = rs["メーカー名"].ToString(),
                            ProductName = rs["商名"].ToString(),
                            SupplierName = rs["仕名"].ToString(),
                            JanCode = rs["バーコード"].ToString(),
                            BackorderQty = (int?)(rs["発注残数"] is DBNull ? null : (int?)decimal.Parse(rs["発注残数"].ToString())),
                            BacklogQty = (int?)(rs["受注残数"] is DBNull ? null : (int?)decimal.Parse(rs["受注残数"].ToString())),
                            InspectionQty = (int?)(rs["検品数"] is DBNull ? null : (int?)decimal.Parse(rs["検品数"].ToString())),
                            InspectionId = (int?)(rs["連番"] is DBNull ? null : (int?)decimal.Parse(rs["連番"].ToString())),
                            InspectionDate = rs["処理時間"] is DBNull ? "" : rs["処理時間"].ToString()
                        };

                        // 末尾に追加
                        items.Add(item);
                        var backup = new EditSalesPageItemViewModelLite();
                        backup.id = item.InspectionId;
                        backup.qty = item.InspectionQty;
                        backups.Add(backup);
                    }

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        // 明細一覧を更新
                        Items = items;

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
                        var inspection = Page.FindByName<EditSalesScrollView>("Details");
                        var scrollView = inspection.FindByName<ScrollView>("ScrollView");
                        await scrollView.ScrollToAsync(0, 0, false);

                        // バーコード欄を選択状態に設定
                        var detail = Page.FindByName<EditSalesProductDetailView>("Detail");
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
    }
}
