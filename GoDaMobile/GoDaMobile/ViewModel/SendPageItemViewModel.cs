using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Essentials;
using System.Collections.ObjectModel;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     売上検品明細データ
    /// </summary>
    public class SendPageItemViewModel : ViewModelBase
    {
        private Color backgroundColor = Color.FromHex("#87CEFA");
        private Color numberOfSoldTextColor = Color.Black;
        private Color numberOfSoldBackgroundColor = Color.Transparent; 
        private Color purchaseBackgroundColor = Color.White;// 20200710
        private Color numberOfSoldBorderColor = Color.Black;
        public int chkcountup = 0, chkcountdown = 0;
        public string str = "", str1="";
        /// <summary>
        ///     得意先と同じとき
        /// </summary>
        private static readonly Color EqualsCustomerColor = Color.FromHex("#9BC2E6");

        /// <summary>
        ///     検品と同じとき
        /// </summary>
        private static readonly Color EqualsInspectionColor = Color.FromHex("#FFFF00");

        /// <summary>
        ///     直送のとき
        /// </summary>
        private static readonly Color DirectDeliveryColor = Color.FromHex("#FFB7B7");

        /// <summary>
        ///     得意先が異なるとき
        /// </summary>
        private static readonly Color DifferentCustomerColor = Color.FromHex("#FF6666"); // 赤
        public static Color differentCustomColor
        {
            get => DifferentCustomerColor;
        }

        /// <summary>
        ///     検品済で受注残があるとき
        /// </summary>
        private static readonly Color InspectedAndRemainingColor = Color.FromHex("#FF9933"); // オレンジ

        
        /// <summary>
        ///     親モデル
        /// </summary>
        private SendPageViewModel parent;

        /// <summary>
        ///     売数
        /// </summary>
        private int numberOfSold;

        /// <summary>
        ///     行背景色
        /// </summary>
        //private Color backgroundColor = Color.FromHex("#87CEFA");

        /// <summary>
        ///     読み取り専用かどうか
        /// </summary>
        private bool isReadOnly = false;

      //  private bool isEnabled = true;


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        /// <param name="parent"></param>
        public SendPageItemViewModel(SendPageViewModel parent)
        {
            this.parent = parent;
        }

        /// <summary>
        ///     受注Noを取得または設定します。
        /// </summary>
        public int? ReceiveOrderNo { get; set; }

        /// <summary>
        ///     受注行番号を取得または設定します。
        /// </summary>
        public int? ReceiveOrderLineNo { get; set; }

        /// <summary>
        ///     発注Noを取得または設定します。
        /// </summary>
        public int? PurchaseOrderNo { get; set; }

        /// <summary>
        ///     発注行番号を取得または設定します。
        /// </summary>
        public int? PurchaseOrderLineNo { get; set; }

        /// <summary>
        ///     担当者コードを取得または設定します。
        /// </summary>
        public string OperatorCode { get; set; }
        public string AnsName { get; set; } // 20220422

        /// <summary>
        ///     担当者名を取得または設定します。
        /// </summary>
        private string operatorName;
        public string OperatorName {
            get {
                if (operatorName == null)
                    return "";
                else if (operatorName.Length < 6)
                    return operatorName.Substring(0, operatorName.Length);
                else
                    return operatorName.Substring(0, 6);
            }
            set => operatorName = value;
        }

        /// <summary>
        ///     得意先コードを取得または設定します。
        /// </summary>
        public string CustomerCode { get; set; }

        /// <summary>
        ///     得意先名を取得または設定します。
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        ///     仕入先名を取得または設定します。
        /// </summary>
        public string PurchaseName { get; set; }

        /// <summary>
        ///     発注残数を取得または設定します。
        /// </summary>
        public int? NumberOfOrderRemaining { get; set; }

        /// <summary>
        ///     検品数を取得または設定します。
        /// </summary>
        public int? NumberOfInspection { get; set; }

        /// <summary>
        ///     仕入数を取得または設定します。
        /// </summary>
        public int? NumberOfPurchase { get; set; }

        /// <summary>
        ///     受注数を取得または設定します。
        /// </summary>
        public int? NumberOfReceived { get; set; }

        /// <summary>
        ///     受注残数を取得または設定します。
        /// </summary>
        public int? NumberOfRemaining { get; set; }

        /// <summary>
        ///     売数を取得または設定します。
        /// </summary>
        /// 
        public string Note { get; set; }

        public string Sign { get; set; }

        public string StaffStr { get; set; } // 20200702
        public int NumberOfSold
        {
            get => numberOfSold;
            set
            {
                if (value > NumberOfRemaining)
                {
                    numberOfSold = (int)NumberOfRemaining;
                    OnPropertyChanged();                    
                    return;
                }
                numberOfSold = value;
                OnPropertyChanged();
                NumberOfSoldData();
                OnNumberOfSoldChanged();
            }
        }

        public int? NumberOfCheckedSold { get; set; }
        /// <summary>
        ///     売上区分コードを取得または設定します。
        /// </summary>
        public int SalesTypeCode { get; set; }

        /// <summary>
        ///     明細行の背景色を取得または設定します。
        /// </summary>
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
        ///     読み取り専用かどうかを取得または設定します。
        /// </summary>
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
        ///     指定された得意先と同じかどうか(背景ブルー)
        /// </summary>
        public bool IsEqualsCustomer { get; set; } = false;

        /// <summary>
        ///     発注種別を表す文字を取得します。
        /// </summary>
        public string PurchaseTypeName
        {
            get
            {
                if (!ReceiveOrderNo.HasValue || !ReceiveOrderLineNo.HasValue || ReceiveOrderLineNo == 0)
                {
                    return "M";
                }
                else
                {
                    if (!PurchaseOrderNo.HasValue || PurchaseOrderNo == 0 || !PurchaseOrderLineNo.HasValue || PurchaseOrderLineNo == 0)
                    {
                        return string.Empty;
                    }
                    else
                    {
                        return "E";
                    }
                }
            }
        }



        /// <summary>
        ///     売数が変更されたとき。
        /// </summary>
        public ICommand NumberOfSoldChangedCommand
        {
            get => new Command(() =>
            {
               // OnNumberOfSoldTxtChanged(); // 20200430
            });
        }

        public ICommand DoubleTapLabelCommand /// 20200603 added by TTW
        {
            get => new Command(() =>
             {
                 ChangedMaxNumberOfSold();
                 CheckNumberOfSoldData();
             });
        }
        /// <summary>
        ///     明細行がタップされたとき。
        /// </summary>
        //public ICommand ItemTappedCommand // 20200604
        //{
        //    get => CountUpCommand;
        //}
        public ICommand ItemTappedCommand
        {
            get => DoubleTapLabelCommand;
        }

        /// <summary>
        ///     明細行が右にスワイプされたとき。
        /// </summary>
        public ICommand ItemSwipeRightCommand
        {
            get => CountUpCommand;
        }

        /// <summary>
        ///     明細行が左にスワイプされたとき。
        /// </summary>
        public ICommand ItemSwipeLeftCommand
        {
            get => CountDownCommand;
        }

        /// <summary>
        ///     加算処理コマンド
        /// </summary>
        public ICommand CountUpCommand
        {
            get => new Command(() =>
            {
                if (IsReadOnly)
                {
                    return;
                }
                if (NumberOfSold < NumberOfRemaining)
                {
                    NumberOfSold++;
                    chkcountup++;
                    chkcountdown = 0;
                }
                //if (chkcountup == 2) // 20200529
                //    NumberOfSold = (int)NumberOfRemaining;
                CheckNumberOfSoldData();
            },
            () => !IsReadOnly);
            
        }

        /// <summary>
        ///     減算処理コマンド
        /// </summary>
        public ICommand CountDownCommand
        {
            get => new Command(() =>
            {
                if (IsReadOnly)
                {
                    return;
                }
                if (NumberOfSold > 0)
                {
                    NumberOfSold--;
                    chkcountup = 0;
                    chkcountdown++;
                }
                if (chkcountdown == 2)// 20200529
                    NumberOfSold = 0;
                CheckNumberOfSoldData();
            },
            () => !IsReadOnly);
        }

        private void CheckNumberOfSoldData() // control + - button click in GridTemplate
        {
            var itens = parent.Items;
            foreach (var i in itens)
            {
                if (string.IsNullOrEmpty(CustomerCode)) // 20200624
                    i.IsReadOnly = true;
                else if (NumberOfSold > 0 && ReceiveOrderNo == i.ReceiveOrderNo && ReceiveOrderLineNo == i.ReceiveOrderLineNo)
                    i.IsReadOnly = false;
                //else if (i.NumberOfSold == i.NumberOfRemaining && i.Note == "売上検品済です！")
                //    i.IsReadOnly = true;
                else if ((i.NumberOfSold == 0 && NumberOfSold == 0) || (i.NumberOfSold > 0 && NumberOfSold > 0 && i.Note == "") || (i.NumberOfSold > 0 && NumberOfSold == 0))
                    i.IsReadOnly = false;
                else if (i.NumberOfSold == 0 && NumberOfSold > 0)
                    i.IsReadOnly = true;
                else if (NumberOfSold > 0 && i.Note != "")
                    i.IsReadOnly = true;
            }
        }

        private void NumberOfSoldData() // 20200527 TTW
        {
            var itens = parent.Items;

            foreach (var i in itens)
            {
                if (i.NumberOfSold > 0 && i.NumberOfRemaining != i.NumberOfSold)
                    str = "data";
                else if (i.NumberOfSold == i.NumberOfRemaining) // 20200528
                    str1 = "orange";
            }
        }

        /// <summary>
        ///     発注種別を取得します。
        /// </summary>
        /// <returns></returns>
        public OrderType GetOrderType()
        {
            if (ReceiveOrderNo.HasValue && ReceiveOrderNo > 0)
            {
                if (PurchaseOrderNo.HasValue && PurchaseOrderNo > 0)
                {
                    return OrderType.ReceivedAndPurchase;
                }
                else
                {
                    return OrderType.Received;
                }
            }
            else
            {
                if (PurchaseOrderNo.HasValue && PurchaseOrderNo > 0)
                {
                    return OrderType.Purchase;
                }
                else
                {
                    return OrderType.Invalid;
                }
            }
        }


        /// <summary>
        ///     背景色を選択します。
        /// </summary>
        public virtual void ChoiceBackgroundColor()
        {
            // 得意先が指定されているとき
            if (!string.IsNullOrEmpty(parent.CustomerCode))
            {
                
                // 指定された得意先と同じ時は無条件で水色
                if (parent.CustomerCode == CustomerCode)
                {
                    BackgroundColor = EqualsCustomerColor;
                    IsEqualsCustomer = true;
                    return;
                }
                //else if (NumberOfRemaining == NumberOfSold)
                //{
                //    BackgroundColor = Color.Orange;
                //    IsEqualsCustomer = true;
                //    return;
                //}
                else
                {
                    // 指定された得意先と異なる時は入力不可
                    IsReadOnly = true;
                }
            }

            if (NumberOfRemaining > 0 && NumberOfRemaining == NumberOfInspection)
            {
                BackgroundColor = EqualsInspectionColor;
            }
            else if (SalesTypeCode == 4)
            {
                BackgroundColor = DirectDeliveryColor;
            }
            else if (!string.IsNullOrWhiteSpace(parent.CustomerCode) && parent.CustomerCode != CustomerCode)
            {
                BackgroundColor = DifferentCustomerColor;
            }
            //else if (NumberOfRemaining == NumberOfSold)
            //{
            //    BackgroundColor = Color.FromHex("#FFA500");
            //}
            else if (NumberOfRemaining == NumberOfSold) //20211206
            {
                BackgroundColor = Color.FromHex("#FE642E");
                Note = "売上検品済です！";
            }
            else if (NumberOfInspection == 0 && NumberOfRemaining > 0)
            {
                BackgroundColor = InspectedAndRemainingColor;
            }

            else
            {
                BackgroundColor = EqualsCustomerColor;
                IsEqualsCustomer = true;
            }
        }

        public bool IsDirect { get; set; }

        public bool IsHolder { get; set; } = false;

        public bool IsChecked { get; set; } = false;
        public bool IsUnchecked { get => !IsChecked; }


        protected virtual void OnNumberOfSoldChanged()
        {
            var IsChecked = true;
           // chkcountup++;
            NumberOfSoldTextColor = (NumberOfSold > 0 && MaxInspection != NumberOfSold)
                ? Color.Red : Color.Black;
            //NumberOfSoldBackgroundColor = (NumberOfSold > 0 && NumberOfSold != NumberOfRemaining ? Color.FromHex("#FFB4AB") : Color.White);
            NumberOfSoldBackgroundColor = NumberOfSold > 0 ? Color.FromHex("#FFB4AB") : Color.White;
            //NumberOfSoldBorderColor = (NumberOfSold > 0 && NumberOfSold != NumberOfRemaining ? Color.Red : Color.Black);
            NumberOfSoldBorderColor = NumberOfSold > 0 ? Color.Red : Color.Black;
            if (SalesTypeCode == 4)
                BackgroundColor = Color.LightSalmon;
            else if (AnsName.Contains("$")) // 20220422
                BackgroundColor= Color.Red;
            else
                BackgroundColor = (IsChecked && NumberOfRemaining == NumberOfCheckedSold) ? Color.FromHex("#FE642E") : IsDirect ? Color.LightSalmon : IsHolder
                  ? Color.Yellow : (NumberOfSold > 0 && NumberOfRemaining != NumberOfSold) ? Color.Yellow : Color.FromHex("#87CEFA"); // 20220422
            Note = (IsChecked && NumberOfRemaining == NumberOfCheckedSold) ? "売上検品済です！" : "";

            //BackgroundColor = (IsChecked && MaxInspection == NumberOfCheckedSold) ? Color.FromHex("#FE642E") : IsDirect ? Color.LightSalmon : IsHolder
            //    ? Color.Yellow : (NumberOfRemaining != NumberOfSold) ? Color.Yellow : Color.FromHex("#FE642E"); //20211202
            //                                                                                                    //BackgroundColor = (IsChecked && MaxInspection == NumberOfCheckedSold) ? Color.FromHex("#FE642E") : IsDirect ? Color.LightSalmon : IsHolder
            //    ? Color.Yellow : (NumberOfSold > 0 && MaxInspection != NumberOfSold) ? Color.Yellow : Color.FromHex("#87CEFA");

            //     BackgroundColor = (IsChecked && MaxInspection == NumberOfRemaining) ? Color.FromHex("#FE642E") :                
            //    (NumberOfRemaining == NumberOfSold) ? Color.Orange :
            //    (NumberOfSold > 0 && (MaxInspection != NumberOfSold) && (NumberOfRemaining != NumberOfSold)) ? Color.Yellow : Color.FromHex("#87CEFA");
            //Note = (IsChecked && MaxInspection == NumberOfCheckedSold) ? "売上検品済です！" : "";

            // IsReadOnly = (MaxInspection == NumberOfCheckedSold) ? true : NumberOfSoldBorderColor == Color.Red ? false : true; // 20200525
            if (!String.IsNullOrEmpty(parent.CustomerCode)) // 20200527 TTW
            {
                //  IsReadOnly = NumberOfSold > 0 && Note == "" ? false : true;
                IsReadOnly = NumberOfSold > 0 && Note == "" ? false : str1 == "orange" ? false : true; // 20200528
            }
            else if (String.IsNullOrEmpty(parent.CustomerCode)) // 20200624
                IsReadOnly = true;
            else
            {
                // IsReadOnly = (NumberOfSold == 0 && str != "data") ? false : true;                
                // IsReadOnly = (str == "data" && NumberOfSold == 0) ? true : (str == "data" && Note!="") ? true : false;
                if (str == "data")
                    IsReadOnly = NumberOfSold == 0 ? true : Note != "" ? true : false;
            }
        }
        
        protected virtual void ChangedMaxNumberOfSold() // 20200604
        {
            chkcountdown = 0;
            NumberOfSold = (int)NumberOfRemaining;
        }
        /// <summary>
        ///     検品数に設定できる最大値を取得します。
        /// </summary>
        public int MaxInspection
        {
            get
            {
                var received = NumberOfReceived ?? 0;
                var purchase = NumberOfPurchase ?? 0;
                return Math.Max(received, purchase);
            }
        }

        public Color NumberOfSoldTextColor
        {
            get => numberOfSoldTextColor;
            set
            {
                numberOfSoldTextColor = value;
                OnPropertyChanged();
            }
        }

        public Color NumberOfSoldBackgroundColor
        {
            get => numberOfSoldBackgroundColor;
            set
            {
                numberOfSoldBackgroundColor = value;
                OnPropertyChanged();
            }
        }
        
        public Color PurchaseBackgroundColor // 20200710
        {
            get => purchaseBackgroundColor;
            set
            {
                purchaseBackgroundColor = value;
                OnPropertyChanged();
            }
        }
        public Color NumberOfSoldBorderColor
        {
            get => numberOfSoldBorderColor;
            set
            {
                numberOfSoldBorderColor = value;
                OnPropertyChanged();
            }
        }
    }
}
