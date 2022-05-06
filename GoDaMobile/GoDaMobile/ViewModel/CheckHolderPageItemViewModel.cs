using GoDaMobile.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     保留データ明細行
    /// </summary>
    public class CheckHolderPageItemViewModel : ViewModelBase
    {
        private int numberOfInspection;

        /// <summary>
        ///     検品数が変更されたとき。
        /// </summary>
        public ICommand InspectionChanged
        {
            get => new Command(() =>
            {
                if (MaxInspection < NumberOfInspection)
                {
                    NumberOfInspection = MaxInspection ;
                    return;
                }
                else if (NumberOfInspection < 0)
                {
                    NumberOfInspection = 0;
                }
            });
        }

        public ICommand CountUpCommand
        {
            get => new Command(() =>
            {
                if (NumberOfInspection < MaxInspection)
                {
                    NumberOfInspection++;
                }
            });
        }

        public ICommand CountDownCommand
        {
            get => new Command(() =>
            {
                if (NumberOfInspection > 0)
                {
                    NumberOfInspection--;
                }
            });
        }


        /// <summary>
        ///     受注連番または、発注連番
        /// </summary>
        public int ItemId
        {
            get;
            set;
        }

        /// <summary>
        ///     メーカー品番
        /// </summary>
        public string MakerProductNo
        {
            get;
            set;
        }

        public OrderType OrderType
        {
            get;
            set;
        }

        /// <summary>
        ///     発注種別を取得する。
        /// </summary>
        public PickingHolderItemType PurchaseType
        {
            get;
            set;
        }

        /// <summary>
        ///     JANコードを取得します。
        /// </summary>
        public string JAN
        {
            get;
            set;
        }

        /// <summary>
        ///     商品規格
        /// </summary>
        public string Specification
        {
            get;
            set;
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
                    if (!PurchaseOrderNo.HasValue || !PurchaseOrderLineNo.HasValue || PurchaseOrderLineNo == 0)
                    {
                        return "E";
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }
        }

        /// <summary>
        ///     メーカー名
        /// </summary>
        public string MakerName
        {
            get;
            set;
        }

        /// <summary>
        ///     自社品番
        /// </summary>
        public string ProductCode
        {
            get;
            set;
        }

        /// <summary>
        ///     商品名
        /// </summary>
        public string ProductName
        {
            get;
            set;
        }

        /// <summary>
        ///     受注No
        /// </summary>
        public int? ReceiveOrderNo
        {
            get;
            set;
        }

        /// <summary>
        ///     受注行番号
        /// </summary>
        public int? ReceiveOrderLineNo
        {
            get;
            set;
        }

        /// <summary>
        ///     得意先名
        /// </summary>
        public string CustomerName
        {
            get;
            set;
        }

        /// <summary>
        ///     受注残数
        /// </summary>
        public int? NumberOfReceived
        {
            get;
            set;
        }

        /// <summary>
        ///     発注残数
        /// </summary>
        public int? NumberOfPurchase
        {
            get;
            set;
        }

        /// <summary>
        ///     検品数
        /// </summary>
        public int NumberOfInspection
        {
            get => numberOfInspection;
            set
            {
                numberOfInspection = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     検品数に設定できる最大値を取得します。
        /// </summary>
        public int MaxInspection
        {
            get => NumberOfReceived.HasValue & NumberOfReceived > 0 ? NumberOfReceived.Value : (NumberOfPurchase ?? 0);
        }

        /// <summary>
        ///     検品数
        /// </summary>
        public int NumberOfCheckedInspection
        {
            get;
            set;
        }

        /// <summary>
        ///     発注No
        /// </summary>
        public int? PurchaseOrderNo
        {
            get;
            set;
        }

        /// <summary>
        ///     発注行番号
        /// </summary>
        public int? PurchaseOrderLineNo
        {
            get;
            set;
        }

        /// <summary>
        ///     仕入先名
        /// </summary>
        public string PurchaseName
        {
            get;
            set;
        }

        /// <summary>
        ///     担当者コード
        /// </summary>
        public string StaffCode
        {
            get;
            set;
        }

        /// <summary>
        ///     担当者名
        /// </summary>
        public string StaffName
        {
            get;
            set;
        }
    }
}
