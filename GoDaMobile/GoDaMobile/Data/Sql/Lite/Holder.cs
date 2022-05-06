using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data.Sql.Lite
{
    public class Holder
    {
        /// <summary>
        ///     保留データを保存する
        /// </summary>
        /// <param name="item"></param>
        public static Task<int> SaveToHolderAsync(ReceivePageItemViewModel item, string productCode)
        {
            return Task.Run(async () =>
            {
                var holder = new PickingHolderItem()
                {
                    OrderType = item.GetOrderType(),
                    OrderId = item.Id,
                    OperatorCode = GlobalSettings.Instance.Operator.Code,
                    ProductCode = productCode,
                    ReceiveOrderNo = item.ReceiveOrderNo > 0 ? item.ReceiveOrderNo : 0,
                    ReceiveOrderLineNo = item.ReceiveOrderNo > 0 && item.ReceiveOrderLineNo > 0 ? item.ReceiveOrderLineNo : 0,
                    PurchaseOrderNo = item.PurchaseOrderNo > 0 ? item.PurchaseOrderNo : 0,
                    PurchaseOrderLineNo = item.PurchaseOrderNo > 0 && item.PurchaseOrderLineNo > 0 ? item.PurchaseOrderLineNo : 0,
                    NumberOfInspection = item.NumberOfInspection,
                };
                return await Sqlite.Instance.Get<PickingHolderTable>().SaveItemAsync(holder);
            });
        }


        /// <summary>
        ///     発注情報明細を取得します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public static CheckHolderPageItemViewModel LoadPurchaseOrderItemDetails(ISqlServerConnection connection, PickingHolderItem item)
        {
            var sql = new SqlBuilder();
            sql.Append("SELECT H.発注連番 AS 連番");
            sql.Append("  , P.メーカー品番, P.規格, P.バーコード, M.メーカー名, P.商品コード");
            sql.Append("  , (H.発注数 - 仕入累計数) AS 数量");
            sql.Append("  , (0.0) AS 受注残数");
            sql.Append("  , (H.発注数 - H.仕入累計数) AS 発注残数");
            sql.Append("  , T.略名 AS 得名");
            sql.Append("  , S2.略名 AS 仕名");
            sql.Append("  , S.担当者名, S.担当者コード");
            sql.Append("  , P.商品名");
            sql.Append(" FROM T商品マスタ AS P");
            sql.Append("  LEFT JOIN Tメーカーマスタ AS M");
            sql.Append("   ON P.メーカーコード = M.メーカーコード");
            sql.Append("  LEFT JOIN T発注ファイル AS H");
            sql.Append("   ON P.商品コード = H.商品コード");
            //sql.Append("  LEFT JOIN T受注ファイル AS R");
            //sql.Append("   ON H.発注番号 = R.発注番号 AND H.発注行番号 = R.受注行番号"); // 発注行番号
            sql.Append("  LEFT JOIN T得意先マスタ AS T");
            sql.Append("   ON H.得意先コード = T.得意先コード");
            sql.Append("  LEFT JOIN T仕入先マスタ AS S2");
            sql.Append("   ON H.仕入先コード = S2.仕入先コード");
            sql.Append("  LEFT JOIN T担当者マスタ AS S");
            sql.Append("   ON H.仕入担当者コード = S.担当者コード");
            sql.Append(" WHERE H.完了フラグ = 0");
            sql.Append("  AND P.商品コード = @PRODUCT_CODE");
            //sql.Append("  AND ISNULL(R.受注番号, 0) = @RECEIVE_ORDER_NO");
            //sql.Append("  AND ISNULL(R.受注行番号, 0) = @RECEIVE_ORDER_LINE_NO");
            sql.Append("  AND H.発注番号 = @PURCHASE_ORDER_NO");
            sql.Append("  AND H.発注行番号 = @PURCHASE_ORDER_LINE_NO");

            var table = connection.ExecuteQuery(
                sql.ToString(),
                new SqlParameter("@PRODUCT_CODE", item.ProductCode),
                new SqlParameter("@RECEIVE_ORDER_NO", item.ReceiveOrderNo == null ? 0 : item.ReceiveOrderNo),
                new SqlParameter("@RECEIVE_ORDER_LINE_NO", item.ReceiveOrderLineNo == null ? 0 : item.ReceiveOrderLineNo),
                new SqlParameter("@PURCHASE_ORDER_NO", item.PurchaseOrderNo == null ? 0 : item.PurchaseOrderNo),
                new SqlParameter("@PURCHASE_ORDER_LINE_NO", item.PurchaseOrderLineNo == null ? 0 : item.PurchaseOrderLineNo)
            );

            var model = ConvertToModel(table, item);

            System.Diagnostics.Debug.WriteLine(sql);

            return model;
        }


        public static CheckHolderPageItemViewModel LoadReceivedAndPurchaseItemDetails(ISqlServerConnection connection, PickingHolderItem item)
        {
            var sql = new StringBuilder();
            sql.Append("SELECT 受注連番 AS 連番");
            sql.Append("  , P.メーカー品番, P.規格, P.バーコード, M.メーカー名, P.商品コード");
            sql.Append("  , (R.受注数 - 売上累計数) AS 数量");
            sql.Append("  , (R.受注数 - 売上累計数) AS 受注残数");
            sql.Append("  , (H.発注数 - H.仕入累計数) AS 発注残数");
            sql.Append("  , T.略名 AS 得名");
            sql.Append("  , S2.略名 AS 仕名");
            sql.Append("  , S.担当者名, S.担当者コード");
            sql.Append("  , P.商品名");
            sql.Append(" FROM T商品マスタ AS P");
            sql.Append("  LEFT JOIN Tメーカーマスタ AS M");
            sql.Append("   ON P.メーカーコード = M.メーカーコード");
            sql.Append("  LEFT JOIN T受注ファイル AS R");
            sql.Append("   ON P.商品コード = R.商品コード");
            sql.Append("  LEFT JOIN T発注ファイル AS H");
            sql.Append("   ON R.発注番号 = H.発注番号 AND R.受注行番号 = H.発注行番号"); // 発注行番号
            sql.Append("  LEFT JOIN T得意先マスタ AS T");
            sql.Append("   ON R.得意先コード = T.得意先コード");
            sql.Append("  LEFT JOIN T仕入先マスタ AS S2");
            sql.Append("   ON R.仕入先コード = S2.仕入先コード");
            sql.Append("  LEFT JOIN T担当者マスタ AS S");
            sql.Append("   ON R.担当者コード = S.担当者コード");
            sql.Append(" WHERE R.完了フラグ = 0");
            sql.Append("  AND P.商品コード = @PRODUCT_CODE");
            sql.Append("  AND R.受注番号 = @RECEIVE_ORDER_NO");
            sql.Append("  AND R.受注行番号 = @RECEIVE_ORDER_LINE_NO");
            sql.Append("  AND H.発注番号 = @PURCHASE_ORDER_NO");
            sql.Append("  AND H.発注行番号 = @PURCHASE_ORDER_LINE_NO");

            var table = connection.ExecuteQuery(
                sql,
                new SqlParameter("@PRODUCT_CODE", item.ProductCode),
                new SqlParameter("@RECEIVE_ORDER_NO", item.ReceiveOrderNo ?? -1),
                new SqlParameter("@RECEIVE_ORDER_LINE_NO", item.ReceiveOrderLineNo ?? -1),
                new SqlParameter("@PURCHASE_ORDER_NO", item.PurchaseOrderNo ?? -1),
                new SqlParameter("@PURCHASE_ORDER_LINE_NO", item.PurchaseOrderLineNo ?? -1)
            );

            var model = ConvertToModel(table, item);

            System.Diagnostics.Debug.WriteLine(sql);

            return model;
        }

        /// <summary>
        ///     受注情報明細を取得します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public static CheckHolderPageItemViewModel LoadReceiveOrderItemDetails(ISqlServerConnection connection, PickingHolderItem item)
        {
            var sql = new StringBuilder();
            sql.Append("SELECT 受注連番 AS 連番");
            sql.Append("  , P.メーカー品番, P.規格, P.バーコード, M.メーカー名, P.商品コード");
            sql.Append("  , (R.受注数 - 売上累計数) AS 数量");
            sql.Append("  , (R.受注数 - 売上累計数) AS 受注残数");
            sql.Append("  , (0.0) AS 発注残数");
            sql.Append("  , T.略名 AS 得名");
            sql.Append("  , S2.略名 AS 仕名");
            sql.Append("  , S.担当者名, S.担当者コード");
            sql.Append("  , P.商品名");
            sql.Append(" FROM T商品マスタ AS P");
            sql.Append("  LEFT JOIN Tメーカーマスタ AS M");
            sql.Append("   ON P.メーカーコード = M.メーカーコード");
            sql.Append("  LEFT JOIN T受注ファイル AS R");
            sql.Append("   ON P.商品コード = R.商品コード");
            //sql.Append("  LEFT JOIN T発注ファイル AS H");
            //sql.Append("   ON R.発注番号 = H.発注番号 AND R.受注行番号 = H.発注行番号"); // 発注行番号
            sql.Append("  LEFT JOIN T得意先マスタ AS T");
            sql.Append("   ON R.得意先コード = T.得意先コード");
            sql.Append("  LEFT JOIN T仕入先マスタ AS S2");
            sql.Append("   ON R.仕入先コード = S2.仕入先コード");
            sql.Append("  LEFT JOIN T担当者マスタ AS S");
            sql.Append("   ON R.担当者コード = S.担当者コード");
            sql.Append(" WHERE R.完了フラグ = 0");
            sql.Append("  AND P.商品コード = @PRODUCT_CODE");
            sql.Append("  AND R.受注番号 = @RECEIVE_ORDER_NO");
            sql.Append("  AND R.受注行番号 = @RECEIVE_ORDER_LINE_NO");
            //sql.Append("  AND ISNULL(H.発注番号, 0) = @PURCHASE_ORDER_NO");
            //sql.Append("  AND ISNULL(H.発注行番号, 0) = @PURCHASE_ORDER_LINE_NO");

            var table = connection.ExecuteQuery(
                sql,
                new SqlParameter("@PRODUCT_CODE", item.ProductCode),
                new SqlParameter("@RECEIVE_ORDER_NO", item.ReceiveOrderNo == null ? 0 : item.ReceiveOrderNo),
                new SqlParameter("@RECEIVE_ORDER_LINE_NO", item.ReceiveOrderLineNo == null ? 0 : item.ReceiveOrderLineNo),
                new SqlParameter("@PURCHASE_ORDER_NO", item.PurchaseOrderNo == null ? 0 : item.PurchaseOrderNo),
                new SqlParameter("@PURCHASE_ORDER_LINE_NO", item.PurchaseOrderLineNo == null ? 0 : item.PurchaseOrderLineNo)
            );

            var model = ConvertToModel(table, item);

            System.Diagnostics.Debug.WriteLine(sql);

            return model;
        }

        private static CheckHolderPageItemViewModel ConvertToModel(DataTable table, PickingHolderItem item)
        {
            if (table.Rows.Count == 1)
            {
                var row = table.Rows[0];
                var columns = new Dictionary<string, string> {
                    { "JAN", "バーコード" },
                    { "Specification", "規格" },
                    { "MakerProductNo", "メーカー品番" },
                    { "MakerName", "メーカー名" },
                    { "ProductCode", "商品コード" },
                    { "CustomerName", "得名" },
                    { "PurchaseName", "仕名" },
                    { "StaffName", "担当者名" },
                    { "StaffCode", "担当者コード" },
                    { "ProductName", "商品名" },
                    { "NumberOfReceived", "受注残数" },
                    { "NumberOfPurchase", "発注残数" },
                };

                var model = new CheckHolderPageItemViewModel()
                {
                    ItemId = int.Parse(row["連番"].ToString()),
                };

                foreach (var column in columns)
                {
                    if (!row.IsNull(column.Value))
                    {
                        var prop = model.GetType().GetProperty(column.Key);
                        if (table.Columns[column.Value].DataType == typeof(decimal))
                        {
                            if (prop.PropertyType == typeof(int?))
                            {
                                prop.SetValue(model, (int?)(decimal)row[column.Value]);
                            }
                            else
                            {
                                prop.SetValue(model, (int)(decimal)row[column.Value]);
                            }
                        }
                        else
                        {
                            prop.SetValue(model, row[column.Value]);
                        }
                    }
                }

                //if (!row.IsNull("受注残数"))
                //{
                //    model.NumberOfPurchase = (int)(decimal?)row["数量"];
                //    model.NumberOfCheckedInspection = model.NumberOfInspection;
                //}

                model.OrderType = item.GetOrderType();

                model.OrderType = item.OrderType;
                model.ReceiveOrderNo = item.ReceiveOrderNo;
                model.ReceiveOrderLineNo = item.ReceiveOrderLineNo;
                model.PurchaseOrderNo = item.PurchaseOrderNo;
                model.PurchaseOrderLineNo = item.PurchaseOrderLineNo;
                model.NumberOfInspection = item.NumberOfInspection;

                if (model.OrderType == OrderType.Purchase
                    && model.ReceiveOrderNo == 0)
                {
                    model.ReceiveOrderNo = null;
                    model.ReceiveOrderLineNo = null;
                }

                return model;
            }
            return null;
        }
    }
}
