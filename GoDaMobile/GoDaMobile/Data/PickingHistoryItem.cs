using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    [Table("PickingHistory")]
    public class PickingHistoryItem
    {
        /// <summary>
        ///     連番
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }


        /// <summary>
        ///     受注連番または発注連番
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        ///     種類
        /// </summary>
        public PickingHolderItemType OrderType { get; set; }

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

        /// <summary>
        ///     操作日時
        /// </summary>
        public DateTime Timestamp { get; set; }
    }
}
