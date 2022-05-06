using GoDaMobile.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

#pragma warning disable CS0414

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     売上検品明細データ
    /// </summary>
    public class EditPageItemViewModel : ViewModelBase
    {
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
        private EditPageViewModel parent;

        /// <summary>
        ///     行背景色
        /// </summary>
        private Color backgroundColor = Color.FromHex("#87CEFA");

        /// <summary>
        ///     読み取り専用かどうか
        /// </summary>
        private bool isReadOnly = false;


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        /// <param name="parent"></param>
        public EditPageItemViewModel(EditPageViewModel parent)
        {
            this.parent = parent;
        }


        /// <summary>
        ///     受注No+行番号を取得または設定します。
        /// </summary>
        public string ReceiveOrderNo { get; set; }

        /// <summary>
        ///     発注No+行番号を取得または設定します。
        /// </summary>
        public string PurchaseOrderNo { get; set; }

        /// <summary>
        ///     担当者名を取得または設定します。
        /// </summary>
        public string ChargerName { get; set; }


        /// <summary>
        ///     得意先コードを取得または設定します。
        /// </summary>
        public string CustomerCode { get; set; }

        /// <summary>
        ///     得意先名を取得または設定します。
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        ///     得意先コードを取得または設定します。
        /// </summary>
        public string ManufactureName { get; set; }

        /// <summary>
        ///     商品名を取得または設定します。
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        ///     仕入先名を取得または設定します。
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        ///     バーコードを取得または設定します。
        /// </summary>
        public string JanCode { get; set; }

        /// <summary>
        ///     発注残数を取得または設定します。
        /// </summary>
        public int? BackorderQty { get; set; }

        /// <summary>
        ///     受注残数を取得または設定します。
        /// </summary>
        public int? BacklogQty { get; set; }
        /// <summary>
        ///     受注残数を取得または設定します。
        /// </summary>
        private int? inspectionQty;
        public int? InspectionQty {
            get => inspectionQty;
            set {
                inspectionQty = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     発注連番を取得または設定します。
        /// </summary>
        public int? BackOrderId { get; set; }

        /// <summary>
        ///     検品連番を取得または設定します。
        /// </summary>
        public int? InspectionId { get; set; }

        /// <summary>
        ///     検品日を取得または設定します。
        /// </summary>
        public string InspectionDate { get; set; }

        /// <summary>
        ///     検品数++
        /// </summary>
        public ICommand CountUpCommand
        {
            get => new Command(() =>
            {
                // 制限なし
                InspectionQty = inspectionQty + 1;               

            });
        }

        /// <summary>
        ///     検品数--
        /// </summary>
        public ICommand CountDownCommand
        {
            get => new Command(() =>
            {
                // 制限なし
                InspectionQty = inspectionQty - 1;
            });
        }

        /// <summary>
        ///     検品数が変更されたとき。
        /// </summary>
        public ICommand InspectionQtyChangedCommand
        {
            get => new Command((p) =>
            {
                var entry = (Xamarin.Forms.Entry)p;
                inspectionQty = int.Parse(entry.Text);
            });
        }
    }
}
