using GoDaMobile.ViewModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    [Table("PickingHolder")]
    public class PickingHolderItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        ///     受注連番または発注連番
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        ///     種類
        /// </summary>
        public OrderType OrderType { get; set; }

        /// <summary>
        ///     商品コード
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        ///     受注No
        /// </summary>
        public int? ReceiveOrderNo { get; set; }

        /// <summary>
        ///     受注行番号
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
        ///     検品数
        /// </summary>
        public int NumberOfInspection { get; set; }

        /// <summary>
        ///     オペレーターコード
        /// </summary>
        public string OperatorCode { get; set; }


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
