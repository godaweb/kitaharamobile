using GoDaMobile.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     検品済みデータ確認画面明細データモデル
    /// </summary>
    public class CheckReceivedPageItemViewModel : ViewModelBase
    {
        /// <summary>
        ///     検品数
        /// </summary>
        private int numberOfInspection;


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public CheckReceivedPageItemViewModel()
        {
        }


        /// <summary>
        ///     注文種別
        /// </summary>
        public PickingHolderItemType OrderType { get; set; }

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
        ///     受注数
        /// </summary>
        public int NumberOfReceived { get; set; }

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
            }
        }
    }
}
