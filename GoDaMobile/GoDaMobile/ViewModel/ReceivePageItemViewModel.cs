using GoDaMobile.Data;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     入荷検品明細データ
    /// </summary>
    public class ReceivePageItemViewModel : ViewModelBase
    {
        private ReceivePageViewModel parent;

        private Color backgroundColor = Color.FromHex("#87CEFA");

        private int numberOfInspection;

        private Color numberOfInspectionTextColor = Color.Black;
        private Color numberOfInspectionBackgroundColor = Color.Transparent;
        private Color numberOfInspectionBorderColor = Color.Black;

        private bool firstItemTapped = true;
        public int chkcountup = 0, chkcountdown = 0; // 20200603 TTW

        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        /// <param name="parent"></param>
        public ReceivePageItemViewModel(ReceivePageViewModel parent)
        {
            this.parent = parent;
        }


        public override bool Equals(object item)
        {
            if (item is ReceivePageItemViewModel model)
            {
                return ((ReceiveOrderNo == model.ReceiveOrderNo) || (!ReceiveOrderNo.HasValue || !model.ReceiveOrderNo.HasValue))
                    && ((ReceiveOrderLineNo == model.ReceiveOrderLineNo) || (!ReceiveOrderLineNo.HasValue || !model.ReceiveOrderLineNo.HasValue))
                    && ((PurchaseOrderNo == model.PurchaseOrderNo) || (!PurchaseOrderNo.HasValue || !model.PurchaseOrderNo.HasValue))
                    && ((PurchaseOrderLineNo == model.PurchaseOrderLineNo) || (!PurchaseOrderLineNo.HasValue || !model.PurchaseOrderLineNo.HasValue));
            }
            return false;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }


        protected virtual void OnNumberOfInspectionChanged()
        {
            NumberOfInspectionTextColor = (NumberOfInspection > 0 && MaxInspection != NumberOfInspection)
                ? Color.Red : Color.Black;
            NumberOfInspectionBackgroundColor = (NumberOfInspection > 0 && NumberOfInspection != NumberOfCheckedInspection ? Color.FromHex("#FFB4AB") : Color.White);
            NumberOfInspectionBorderColor = (NumberOfInspection > 0 && NumberOfInspection != NumberOfCheckedInspection ? Color.Red : Color.Black);

            BackgroundColor = (IsChecked && MaxInspection == NumberOfCheckedInspection) ? Color.FromHex("#FE642E") : IsDirect ? Color.LightSalmon : IsHolder
                ? Color.Yellow : (NumberOfInspection > 0 && MaxInspection != NumberOfInspection) ? Color.Yellow : Color.FromHex("#87CEFA");
        }

        /// <summary>
        ///     明細行がタップされたとき。
        /// </summary>
        public ICommand ItemTapped
        {
            //get => new Command(() =>
            //{
            //    // CountUp.Execute(null);                
            //});
            get => DoubleTapLabelCommand;
        }

        public ICommand DoubleTapLabelCommand // 20200604
        {
            get => new Command(() =>
            {
                chkcountdown = 0;
                NumberOfInspection = MaxInspection;
            });
        }

       
        public ICommand SwipeRight
        {
            get => CountUp;
        }

        public ICommand SwipeLeft
        {
            get => CountDown;
        }

        /// <summary>
        ///     検品数が変更されたとき。
        /// </summary>
        public ICommand InspectionChanged
        {
            get => new Command(() =>
            {
                if (MaxInspection < NumberOfInspection)
                {
                    NumberOfInspection = MaxInspection;
                }
                if (NumberOfInspection < 0)
                {
                    NumberOfInspection = 0;
                }

                if (firstItemTapped && parent.Items.Count > 0 && parent.Items[0].IsUnchecked && parent.Items[0].NumberOfInspection == 1)
                {
                    parent.Items[0].NumberOfInspection = 0;
                }
                firstItemTapped = false;

                OnNumberOfInspectionChanged();
            });
        }

        public ICommand CountUp
        {
            get => new Command(() =>
            {
                if (NumberOfInspection < MaxInspection)
                {
                    NumberOfInspection++;
                    chkcountup++; // 20200603
                    chkcountdown = 0;
                }
                //if (chkcountup == 2) // 20200603
                //    NumberOfInspection = MaxInspection;
            });
        }

        public ICommand CountDown
        {
            get => new Command(() =>
            {
                if (NumberOfInspection > 0)
                {
                    NumberOfInspection--;
                    chkcountup = 0;
                    chkcountdown++;
                }
                if (chkcountdown == 2)// 20200603
                    NumberOfInspection = 0;
            });
        }

        /// <summary>
        ///     発注種別
        /// </summary>
        public PickingHolderItemType Type { get; set; }

        /// <summary>
        ///     発注または受注番号
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     担当者コード
        /// </summary>
        public string OperatorCode { get; set; }

        /// <summary>
        ///     担当者名
        /// </summary>
        public string OperatorName { get; set; }
        
        /// <summary>
        ///     受注No
        /// </summary>
        public int? ReceiveOrderNo { get; set; }

        /// <summary>
        ///     受注No
        /// </summary>
        public int? ReceiveOrderLineNo { get; set; }

        /// <summary>
        ///     発注No
        /// </summary>
        public int? PurchaseOrderNo { get; set; }

        /// <summary>
        ///     発注No
        /// </summary>
        public int? PurchaseOrderLineNo { get; set; }

        /// <summary>
        ///     得意先名
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        ///     仕入れ先名
        /// </summary>
        public string PurchaseName { get; set; }

        /// <summary>
        ///     受注残数
        /// </summary>
        public int? NumberOfReceived { get; set; }

        /// <summary>
        ///     発注残数
        /// </summary>
        public int? NumberOfPurchase { get; set; }

        /// <summary>
        ///     受注数
        /// </summary>
        public int NumberOfRealReceived { get; set; }

        /// <summary>
        ///     検品数の初期値
        /// </summary>
        public int NumberOfCheckedInspection { get; set; }

        /// <summary>
        ///     累計売上数
        /// </summary>
        public int? NumberOfSales { get; set; }

        /// <summary>
        ///     検品数に設定できる最大値を取得します。
        /// </summary>
        public int MaxInspection
        {
            get
            {
                var received = NumberOfReceived ?? 0;
                var purchase = NumberOfPurchase ?? 0;
                if (purchase > 0)
                    return purchase;
                else
                    return received;
                //return Math.Max(received, purchase);
            }
        }

        /// <summary>
        ///     検品数
        /// </summary>
        public int NumberOfInspection
        {
            get { return numberOfInspection; }
            set
            {
                numberOfInspection = value;
                OnPropertyChanged();

                OnNumberOfInspectionChanged();
            }
        }

        /// <summary>
        ///     直送データかどうかを取得します。
        /// </summary>
        public bool IsDirect { get; set; }


        /// <summary>
        ///     背景色を取得または設定します。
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
        ///     保留データかどうかを取得します。
        /// </summary>
        public bool IsHolder { get; set; } = false;

        /// <summary>
        ///     スキャン済みデータかどうかを取得または設定します。
        /// </summary>
        public bool IsChecked { get; set; } = false;

        /// <summary>
        ///     スキャン済みデータではないかどうかを取得します。
        /// </summary>
        public bool IsUnchecked { get => !IsChecked; }

        /// <summary>
        ///     最終処理日
        /// </summary>
        public DateTime LastTimestamp { get; set; }

        /// <summary>
        ///     初回処理日
        /// </summary>
        public DateTime FirstTimestamp { get; set; }

        public bool IsPurchaseOnly
        {
            get
            {
                return (!ReceiveOrderNo.HasValue || !ReceiveOrderLineNo.HasValue || ReceiveOrderLineNo == 0)
                    && PurchaseOrderNo.HasValue && PurchaseOrderNo > 0 && PurchaseOrderLineNo.HasValue && PurchaseOrderLineNo > 0;
            }
        }

        /// <summary>
        ///     発注種別を示す文字を取得する。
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
        ///     発注数の表示行番号を取得します。
        /// </summary>
        public int NumberOfReceivedGridRowNumber
        {
            get => (NumberOfReceivedTextColor == Color.Black) ? 1 : 0;
        }

        /// <summary>
        ///     発注数の文字色を取得します。
        /// </summary>
        public Color NumberOfReceivedTextColor
        {
            get
            {
                return (!PurchaseOrderNo.HasValue || PurchaseOrderNo == 0) || (!PurchaseOrderLineNo.HasValue || PurchaseOrderLineNo == 0)
                    ? Color.Black : Color.Red;
            }
        }

        /// <summary>
        ///     検品数の文字色を取得または設定します。
        /// </summary>
        public Color NumberOfInspectionTextColor
        {
            get => numberOfInspectionTextColor;
            set
            {
                numberOfInspectionTextColor = value;
                OnPropertyChanged();
            }
        }

        public Color NumberOfInspectionBackgroundColor
        {
            get => numberOfInspectionBackgroundColor;
            set
            {
                numberOfInspectionBackgroundColor = value;
                OnPropertyChanged();
            }
        }

        public Color NumberOfInspectionBorderColor
        {
            get => numberOfInspectionBorderColor;
            set
            {
                numberOfInspectionBorderColor = value;
                OnPropertyChanged();
            }
        }


        public OrderType GetOrderType()
        {
            if (ReceiveOrderNo.HasValue && ReceiveOrderNo > 0)
            {
                if (PurchaseOrderNo.HasValue && PurchaseOrderNo > 0)
                {
                    return ViewModel.OrderType.ReceivedAndPurchase;
                }
                else
                {
                    return ViewModel.OrderType.Received;
                }
            }
            else
            {
                if (PurchaseOrderNo.HasValue && PurchaseOrderNo > 0)
                {
                    return ViewModel.OrderType.Purchase;
                }
                else
                {
                    return ViewModel.OrderType.Invalid;
                }
            }
        }
    }
}
