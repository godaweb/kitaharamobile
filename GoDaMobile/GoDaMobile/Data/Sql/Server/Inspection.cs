using GoDaMobile.Data.Sql.Lite;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data.Sql.Server
{
    /// <summary>
    ///     検品データ操作クラス
    /// </summary>
    public static class Inspection
    {
        /// <summary>
        ///     検品済みデータから発注データを取得します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="productCode"></param>
        /// <param name="items"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        public static List<ReceivePageItemViewModel> LoadScannedPurchaseItems(ISqlServerConnection connection, string productCode, List<ReceivePageItemViewModel> items, ReceivePageViewModel parent)
        {
            var sql = new SqlBuilder();
            sql.Append("SELECT H.発注連番 AS 連番, H.発注番号, H.発注行番号, 0 AS 受注番号, 0 AS 受注行番号");
            sql.Append(", T2.略名 AS 得名, S2.略名 AS 仕名");
            //sql.Append(", 売上区分コード");
            sql.Append(", H.仕入担当者コード AS 担当者コード, T.担当者名");
            sql.Append(", (H.発注数 - H.仕入累計数) AS 数量");
            sql.Append(", C.検品数, 0 AS 受注数");
            sql.Append(", C.処理日 AS 最終処理日");
            sql.Append(", (0.0) AS 受注残数");
            sql.Append(", (H.発注数 - H.仕入累計数) AS 発注残数");
            sql.Append(", 0.0 AS 売上累計数");

            sql.Append(" FROM T検品データ AS C");
            sql.Append("  LEFT JOIN T発注ファイル AS H ON C.発注番号 = H.発注番号 AND C.発注行番号 = H.発注行番号");
            //sql.Append("  LEFT JOIN T受注ファイル AS R ON C.受注番号 = R.受注番号 AND C.受発注行数 = R.受注行番号");
            sql.Append("  LEFT JOIN T商品マスタ AS P ON H.商品コード = P.商品コード");
            sql.Append("  LEFT JOIN T担当者マスタ AS T ON H.仕入担当者コード = T.担当者コード");
            sql.Append("  LEFT JOIN T得意先マスタ AS T2 ON H.得意先コード = T2.得意先コード");
            sql.Append("  LEFT JOIN T仕入先マスタ AS S2 ON H.仕入先コード = S2.仕入先コード");

            sql.Append(" WHERE P.商品コード = @CODE");
            sql.Append("  AND (H.得意先コード IS NULL OR H.得意先コード = '')");
            sql.Append("  AND H.完了フラグ = 0");
            sql.Append("  AND (H.発注数 - 仕入累計数) > 0");
            //sql.Append("  AND C.処理日 > @SDATE AND C.処理日 < @NDATE");
            //sql.Append("  AND (R.仕入先コード IS NOT NULL OR R.仕入先コード <> '')");

            sql.Append(" ORDER BY C.処理日 DESC");

            var table = connection.ExecuteQuery(
                sql.ToString(),
                new SqlParameter("@CODE", productCode),
                new SqlParameter("@SDATE", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")),
                new SqlParameter("@NDATE", DateTime.Now.AddDays(1d).ToString("yyyy-MM-dd"))
            );

            System.Diagnostics.Debug.WriteLine(sql);

            var models = ConvertTableToList(table, parent);
            var list = new List<ReceivePageItemViewModel>();
            foreach (var model in models)
            {
                model.Type = PickingHolderItemType.Purchase;

                // 既にリストにある
                if (items.Contains(model))
                {
                    // 検品済み
                    var index = items.IndexOf(model);
                    var item = items[index];

                    //item.NumberOfInspection += model.NumberOfInspection;

                    // 検品済みなのでリストの最後に回す
                    if (item.NumberOfInspection == item.NumberOfReceived)
                    {
                        item.IsChecked = true;
                        items.RemoveAt(index);
                        items.Add(item);
                    }

                    continue;
                }

                if (list.Contains(model))
                {
                    var index = list.IndexOf(model);

                    // 検品数を加算
                    list[index].NumberOfInspection += model.NumberOfInspection;
                    if (list[index].MaxInspection == list[index].NumberOfInspection)
                    {
                    }
                    list[index].IsChecked = true;

                    // 最終処理日を算出
                    var ticks = Math.Max(model.LastTimestamp.Ticks, list[index].LastTimestamp.Ticks);
                    list[index].LastTimestamp = new DateTime(ticks);

                    ticks = Math.Min(model.FirstTimestamp.Ticks, list[index].FirstTimestamp.Ticks);
                    list[index].FirstTimestamp = new DateTime(ticks);
                }
                else
                {
                    model.CustomerName = "在庫 " + model.CustomerName;
                    list.Add(model);
                }
            }

            // リストに追加
            foreach (var model in list)
            {
                model.NumberOfReceived = null;
                items.Add(model);
            }

            return items;
        }


        public static List<ReceivePageItemViewModel> LoadScannedItems(ISqlServerConnection connection, string productCode, List<ReceivePageItemViewModel> items, ReceivePageViewModel parent)
        {
            var sql = new SqlBuilder();
            sql.Append("SELECT H.発注連番 AS 連番, H.発注番号, H.発注行番号, R.受注番号, R.受注行番号");
            sql.Append(", T2.略名 AS 得名, S2.略名 AS 仕名");
            sql.Append(", 売上区分コード");
            sql.Append(", T.担当者コード, T.担当者名");
            sql.Append(", (R.受注数 - 仕入累計数) AS 数量");
            sql.Append(", C.検品数, H.発注数 AS 受注数");
            sql.Append(", C.処理日 AS 最終処理日");
            sql.Append(", (R.受注数 - 売上累計数) AS 受注残数");
            sql.Append(", (R.受注数 - 仕入累計数) AS 発注残数"); // H.発注数
            sql.Append(", R.売上累計数");

            sql.Append(" FROM T検品データ AS C");
            sql.Append("  LEFT JOIN T発注ファイル AS H ON C.発注番号 = H.発注番号 AND C.発注行番号 = H.発注行番号");
            sql.Append("  LEFT JOIN T受注ファイル AS R ON C.受注番号 = R.受注番号 AND C.受発注行数 = R.受注行番号");
            sql.Append("  LEFT JOIN T商品マスタ AS P ON H.商品コード = P.商品コード");
            sql.Append("  LEFT JOIN T担当者マスタ AS T ON R.担当者コード = T.担当者コード");
            sql.Append("  LEFT JOIN T得意先マスタ AS T2 ON H.得意先コード = T2.得意先コード");
            sql.Append("  LEFT JOIN T仕入先マスタ AS S2 ON H.仕入先コード = S2.仕入先コード");

            sql.Append(" WHERE P.商品コード = @CODE");
            sql.Append("  AND (R.仕入先コード IS NOT NULL OR R.仕入先コード <> '')");
            sql.Append("  And (R.回答名  not like '!!%' or R.回答名 is null)"); // 20200723
            sql.Append("  AND H.完了フラグ = 0");
            sql.Append("  AND (H.発注数 - 仕入累計数) > 0");
            //sql.Append("  AND C.処理日 > @SDATE AND C.処理日 < @NDATE");
            //sql.Append("  AND 受注数 > (仕入累計数 + ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), 0))");

            sql.Append(" ORDER BY C.処理日 DESC");

            var table = connection.ExecuteQuery(
                sql.ToString(),
                new SqlParameter("@CODE", productCode),
                new SqlParameter("@SDATE", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")),
                new SqlParameter("@NDATE", DateTime.Now.AddDays(1d).ToString("yyyy-MM-dd"))
            );

            System.Diagnostics.Debug.WriteLine(sql);

            var models = ConvertTableToList(table, parent);
            var list = new List<ReceivePageItemViewModel>();
            foreach (var model in models)
            {
                model.Type = PickingHolderItemType.Received;

                // 既にリストにあればスキップ
                if (items.Contains(model))
                {
                    // 検品済み
                    var index = items.IndexOf(model);
                    var item = items[index];

                    //item.NumberOfInspection += model.NumberOfInspection;

                    // 検品済みなのでリストの最後に回す
                    if (item.NumberOfInspection == item.NumberOfReceived)
                    {
                        item.IsChecked = true;
                        items.RemoveAt(index);
                        items.Add(item);
                    }

                    continue;
                }

                if (list.Contains(model))
                {
                    var index = list.IndexOf(model);

                    // 検品数を加算
                    list[index].NumberOfInspection += model.NumberOfInspection;
                    if (list[index].MaxInspection == list[index].NumberOfInspection)
                    {
                    }
                    list[index].IsChecked = true;

                    // 最終処理日を算出
                    var ticks = Math.Max(model.LastTimestamp.Ticks, list[index].LastTimestamp.Ticks);
                    list[index].LastTimestamp = new DateTime(ticks);

                    ticks = Math.Min(model.FirstTimestamp.Ticks, list[index].FirstTimestamp.Ticks);
                    list[index].FirstTimestamp = new DateTime(ticks);
                }
                else
                {
                    list.Add(model);
                }
            }

            // リストに追加
            foreach (var model in list)
            {
                items.Add(model);
            }

            return items;
        }


        /// <summary>
        ///     検品済みデータから受注データを取得します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="productCode"></param>
        /// <param name="items"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        public static List<ReceivePageItemViewModel> LoadScannedReceiveItems(ISqlServerConnection connection, string productCode, List<ReceivePageItemViewModel> items, ReceivePageViewModel parent)
        {
            var sql = new StringBuilder();
            sql.Append("SELECT R.受注連番 AS 連番, R.受注番号, R.受注行番号, H.発注番号, H.発注行番号");
            sql.Append(", T1.略名 AS 得名, S2.略名 AS 仕名");
            sql.Append(", 売上区分コード, T.担当者コード, T.担当者名");
            sql.Append(", (R.受注数 - 売上累計数) AS 数量");
            sql.Append(", C.検品数, H.発注数 AS 受注数");
            sql.Append(", C.処理日 AS 最終処理日");
            sql.Append(", (R.受注数 - 売上累計数) AS 受注残数");
            sql.Append(", (0.0) AS 発注残数");
            sql.Append(", R.売上累計数");

            sql.Append(" FROM T検品データ AS C");
            sql.Append("  LEFT JOIN T受注ファイル AS R ON C.受注番号 = R.受注番号 AND C.受発注行数 = R.受注行番号");
            sql.Append("  LEFT JOIN T発注ファイル AS H ON C.発注番号 = H.発注番号 AND C.発注行番号 = H.発注行番号");
            sql.Append("  LEFT JOIN T商品マスタ AS P ON R.商品コード = P.商品コード");
            sql.Append("  LEFT JOIN T担当者マスタ AS T ON R.担当者コード = T.担当者コード");
            sql.Append("  LEFT JOIN T得意先マスタ AS T1 ON R.得意先コード = T1.得意先コード");
            sql.Append("  LEFT JOIN T仕入先マスタ AS S2 ON R.仕入先コード = S2.仕入先コード");

            sql.Append(" WHERE P.商品コード = @CODE");
            sql.Append("  AND R.完了フラグ = 0");
            sql.Append("  And (R.回答名  not like '!!%' or R.回答名 is null)"); // 20200723
            sql.Append("  AND (R.仕入先コード IS NULL OR R.仕入先コード = '')");
            sql.Append("  AND (R.受注数 - 売上累計数) > 0");
            //sql.Append("  AND C.処理日 > @SDATE AND C.処理日 < @NDATE");
            //sql.Append("  AND R.受注数 > (売上累計数 + ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数), 0))");

            sql.Append(" ORDER BY C.処理日 DESC");

            var table = connection.ExecuteQuery(
                sql,
                new SqlParameter("@CODE", productCode),
                new SqlParameter("@SDATE", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")),
                new SqlParameter("@NDATE", DateTime.Now.AddDays(1d).ToString("yyyy-MM-dd"))
            );

            System.Diagnostics.Debug.WriteLine(sql);

            var models = ConvertTableToList(table, parent);
            var list = new List<ReceivePageItemViewModel>();
            foreach (var model in models)
            {
                model.Type = PickingHolderItemType.Received;

                // 既にリストにある
                if (items.Contains(model))
                {
                    // 検品済み
                    var index = items.IndexOf(model);
                    var item = items[index];

                    //item.NumberOfInspection += model.NumberOfInspection;

                    // 検品済みなのでリストの最後に回す
                    if (item.NumberOfInspection == item.NumberOfReceived)
                    {
                        item.IsChecked = true;
                        items.RemoveAt(index);
                        items.Add(item);
                    }

                    continue;
                }

                if (list.Contains(model))
                {
                    var index = list.IndexOf(model);

                    // 検品数を加算
                    list[index].NumberOfInspection += model.NumberOfInspection;
                    if (list[index].MaxInspection == list[index].NumberOfInspection)
                    {
                    }
                    list[index].IsChecked = true;

                    // 最終処理日を算出
                    var ticks = Math.Max(model.LastTimestamp.Ticks, list[index].LastTimestamp.Ticks);
                    list[index].LastTimestamp = new DateTime(ticks);

                    ticks = Math.Min(model.FirstTimestamp.Ticks, list[index].FirstTimestamp.Ticks);
                    list[index].FirstTimestamp = new DateTime(ticks);
                }
                else
                {
                    list.Add(model);
                }
            }

            // リストに追加
            foreach (var item in list)
            {
                item.NumberOfPurchase = null;
                items.Add(item);
            }

            return items;
        }

        /// <summary>
        ///     DataTableをモデルのリストに変換します。
        /// </summary>
        /// <param name="table"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        public static IList<ReceivePageItemViewModel> ConvertTableToList(DataTable table, ReceivePageViewModel parent)
        {
            var list = new List<ReceivePageItemViewModel>();

            var columnMapping = new Dictionary<string, string>()
            {
                { "Id", "連番" },
                { "ReceiveOrderNo", "受注番号"  },
                { "ReceiveOrderLineNo", "受注行番号" },
                { "PurchaseOrderNo", "発注番号" },
                { "PurchaseOrderLineNo", "発注行番号" },
                { "OperatorCode", "担当者コード" },
                { "OperatorName", "担当者名" },
                { "CustomerName", "得名" },
                { "PurchaseName", "仕名" },
                //{ "NumberOfReceived", "数量" },
                { "NumberOfRealReceived", "受注数" },
                { "NumberOfInspection", "検品数" },
                { "LastTimestamp", "最終処理日" },
                { "NumberOfReceived", "受注残数" },
                { "NumberOfPurchase", "発注残数" },
                { "NumberOfSales", "売上累計数" },
            };

            foreach (DataRow row in table.Rows)
            {
                var model = new ReceivePageItemViewModel(parent)
                {
                    //IsChecked = true,   // 検品済みデータフラグ
                };

                try
                {
                    foreach (var column in columnMapping)
                    {
                        var prop = model.GetType().GetProperty(column.Key);
                        if (!row.IsNull(column.Value))
                        {
                            if (prop.PropertyType != table.Columns[column.Value].DataType)
                            {
                                var type = table.Columns[column.Value].DataType;
                                if (type == typeof(decimal))
                                {
                                    prop.SetValue(model, (int)(decimal)row[column.Value]);
                                }
                                else
                                {
                                    prop.SetValue(model, row[column.Value]);
                                }
                            }
                            else
                            {
                                prop.SetValue(model, row[column.Value]);
                            }
                        }
                        else
                        {
                            // nullの場合
                            prop.SetValue(model, null);
                        }
                    }
                    model.IsChecked = model.MaxInspection == model.NumberOfInspection;
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                list.Add(model);
            }

            return list;
        }


        public static async Task SendInspectionsAsync(ISqlServerConnection connection, ObservableCollection<ReceivePageItemViewModel> items, string productCode, List<ReceivePageItemViewModel> latestItems)
        {
            foreach (var item in items)
            {
                // 検品数が変更され発注数と同じときのみサーバーに確定送信する
                if (item.NumberOfInspection != item.NumberOfCheckedInspection
                    && item.NumberOfInspection == item.MaxInspection)
                {
                    var result = false;
                    switch (item.GetOrderType())
                    {
                        case OrderType.Received:
                            result = SendReceiveItem(connection, item);
                            break;

                        case OrderType.Purchase:
                            result = SendPurchaseItem(connection, item);
                            break;

                        case OrderType.ReceivedAndPurchase:
                            result = SendReceivedAndPurchaseItem(connection, item);
                            break;
                    }

                    if (!result)
                    {
                        throw new InvalidOperationException("検品数の登録に失敗しました");
                    }

                    await Sqlite.Instance.Get<PickingHolderTable>().DeleteItemAsync(item);
                }
                // 保留保存
                else if (item.NumberOfInspection != item.NumberOfCheckedInspection)
                {
                    latestItems.Add(item);
                    await Sqlite.Instance.Get<PickingHolderTable>().DeleteItemAsync(item);
                    var result = await Holder.SaveToHolderAsync(item, productCode);

                    await History.SaveToHistoryAsync(item, productCode);
                }
            }
        }


        /// <summary>
        ///     発注情報を送信
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool SendPurchaseItem(ISqlServerConnection connection, ReceivePageItemViewModel item)
        {
            var row = QueryPurchaseItem(connection, item.Id);
            if (row == null)
            {
                return false;
            }

            var result = connection.ExecuteNonQuery(
                GetInsertSQL(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@PURCHASE_NO", ConvertNo(row, "発注番号")),
                new SqlParameter("@PURCHASE_LINE_NO", ConvertLineNo(row, "発注番号", "発注行番号")),
                new SqlParameter("@RECEIVE_NO", ConvertNo(row, "受注番号")),
                new SqlParameter("@RECEIVE_LINE_NO", ConvertLineNo(row, "受注番号", "受注行番号")),
                new SqlParameter("@INSPECTION", item.NumberOfInspection - (decimal)row["検品数"])
            );

            return result == 1;
        }

        public static bool SendReceivedAndPurchaseItem(ISqlServerConnection connection, ReceivePageItemViewModel item)
        {
            var row = QueryReceiveAndPurchaseItem(connection, item.Id);
            if (row == null)
            {
                return false;
            }

            var result = connection.ExecuteNonQuery(
                GetInsertSQL(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@PURCHASE_NO", ConvertNo(row, "発注番号")),
                new SqlParameter("@PURCHASE_LINE_NO", ConvertLineNo(row, "発注番号", "発注行番号")),
                new SqlParameter("@RECEIVE_NO", ConvertNo(row, "受注番号")),
                new SqlParameter("@RECEIVE_LINE_NO", ConvertLineNo(row, "受注番号", "受注行番号")),
                new SqlParameter("@INSPECTION", item.NumberOfInspection - (decimal)row["検品数"])
            );

            return result == 1;
        }

        /// <summary>
        ///     受注情報を送信
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool SendReceiveItem(ISqlServerConnection connection, ReceivePageItemViewModel item)
        {
            var row = QueryReceiveItem(connection, item.Id);
            if (row == null)
            {
                return false;
            }

            var result = connection.ExecuteNonQuery(
                GetInsertSQL(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@PURCHASE_NO", ConvertNo(row, "発注番号")),
                new SqlParameter("@PURCHASE_LINE_NO", ConvertLineNo(row, "発注番号", "発注行番号")),
                new SqlParameter("@RECEIVE_NO", ConvertNo(row, "受注番号")),
                new SqlParameter("@RECEIVE_LINE_NO", ConvertLineNo(row, "受注番号", "受注行番号")),
                new SqlParameter("@INSPECTION", item.NumberOfInspection - (decimal)row["検品数"])
            );

            return result == 1;
        }

        /// <summary>
        ///     発注情報を送信
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool SendPurchaseItem(ISqlServerConnection connection, CheckHolderPageItemViewModel item)
        {
            var row = QueryPurchaseItem(connection, item.ItemId);
            if (row == null)
            {
                return false;
            }

            var result = connection.ExecuteNonQuery(
                GetInsertSQL(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@PURCHASE_NO", ConvertNo(row, "発注番号")),
                new SqlParameter("@PURCHASE_LINE_NO", ConvertLineNo(row, "発注番号", "発注行番号")),
                new SqlParameter("@RECEIVE_NO", ConvertNo(row, "受注番号")),
                new SqlParameter("@RECEIVE_LINE_NO", ConvertLineNo(row, "受注番号", "受注行番号")),
                new SqlParameter("@INSPECTION", item.NumberOfInspection - (decimal)row["検品数"])
            );

            return result == 1;
        }

        public static bool SendReceivedAndPurchaseItem(ISqlServerConnection connection, CheckHolderPageItemViewModel item)
        {
            var row = QueryReceiveAndPurchaseItem(connection, item.ItemId);
            if (row == null)
            {
                return false;
            }

            var result = connection.ExecuteNonQuery(
                GetInsertSQL(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@PURCHASE_NO", ConvertNo(row, "発注番号")),
                new SqlParameter("@PURCHASE_LINE_NO", ConvertLineNo(row, "発注番号", "発注行番号")),
                new SqlParameter("@RECEIVE_NO", ConvertNo(row, "受注番号")),
                new SqlParameter("@RECEIVE_LINE_NO", ConvertLineNo(row, "受注番号", "受注行番号")),
                new SqlParameter("@INSPECTION", item.NumberOfInspection - (decimal)row["検品数"])
            );

            return result == 1;
        }

        /// <summary>
        ///     受注情報を送信
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool SendReceiveItem(ISqlServerConnection connection, CheckHolderPageItemViewModel item)
        {
            var row = QueryReceiveItem(connection, item.ItemId);
            if (row == null)
            {
                return false;
            }

            var result = connection.ExecuteNonQuery(
                GetInsertSQL(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@PURCHASE_NO", ConvertNo(row, "発注番号")),
                new SqlParameter("@PURCHASE_LINE_NO", ConvertLineNo(row, "発注番号", "発注行番号")),
                new SqlParameter("@RECEIVE_NO", ConvertNo(row, "受注番号")),
                new SqlParameter("@RECEIVE_LINE_NO", ConvertLineNo(row, "受注番号", "受注行番号")),
                new SqlParameter("@INSPECTION", item.NumberOfInspection - (decimal)row["検品数"])
            );

            return result == 1;
        }


        private static int? ConvertNo(DataRow row, string numberColumnName)
        {
            var number = (int?)row[numberColumnName];

            if (!number.HasValue)
            {
                number = 0;
            }
            return number;
        }

        private static int? ConvertLineNo(DataRow row, string numberColumnName, string lineNumberColumnName)
        {
            if (!row.Table.Columns.Contains(lineNumberColumnName))
            {
                return 0;
            }

            var number = (int?)row[numberColumnName];
            var line = row.IsNull(lineNumberColumnName) ? 0 : (int?)row[lineNumberColumnName];

            // nullまたは0の場合
            if (!number.HasValue || number == 0)
            {
                line = 0;
            }

            return line;
        }


        private static string GetInsertSQL()
        {
            var sql = new StringBuilder();
            sql.Append("INSERT INTO T検品データ (");
            sql.Append(" オペレーターコード");
            sql.Append(",発注番号");
            sql.Append(",発注行番号");
            sql.Append(",受注番号");
            sql.Append(",受発注行数");
            sql.Append(",処理日");
            sql.Append(",検品数");
            sql.Append(") VALUES (");
            sql.Append(" @OPERATOR_CODE");
            sql.Append(",@PURCHASE_NO");
            sql.Append(",@PURCHASE_LINE_NO");
            sql.Append(",@RECEIVE_NO");
            sql.Append(",@RECEIVE_LINE_NO");
            sql.Append(",GETDATE()");
            sql.Append(",@INSPECTION");
            sql.Append(")");

            return sql.ToString();
        }


        /// <summary>
        ///     受注情報を取得
        /// </summary>
        /// <param name="receiveId"></param>
        /// <returns></returns>
        private static DataRow QueryReceiveItem(ISqlServerConnection connection, int receiveId)
        {
            var sql = "SELECT R.*, 0 AS 発注行番号";
            sql += ", ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数 AND I.発注番号 = 0 AND I.発注行番号 = 0), 0) AS 検品数";
            sql += " FROM T受注ファイル AS R";
            //sql += " LEFT JOIN T発注ファイル AS H ON R.発注番号 = H.発注番号 AND R.受注行番号 = H.発注行番号";
            sql += " WHERE 受注連番 = @Id";

            var table = connection.ExecuteQuery(sql, new SqlParameter("@Id", receiveId));
            return table.Rows.Count == 1 ? table.Rows[0] : null;
        }

        private static DataRow QueryReceiveAndPurchaseItem(ISqlServerConnection connection, int receiveId)
        {
            var sql = "SELECT R.*, H.発注行番号";
            sql += ", ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数 AND H.発注番号 = I.発注番号 AND H.発注行番号 = I.発注行番号), 0) AS 検品数";
            sql += " FROM T受注ファイル AS R";
            sql += " LEFT JOIN T発注ファイル AS H ON R.発注番号 = H.発注番号 AND R.受注行番号 = H.発注行番号";
            sql += " WHERE 受注連番 = @Id";

            var table = connection.ExecuteQuery(sql, new SqlParameter("@Id", receiveId));
            return table.Rows.Count == 1 ? table.Rows[0] : null;
        }

        /// <summary>
        ///     発注情報を取得
        /// </summary>
        /// <param name="purchaseId"></param>
        /// <returns></returns>
        private static DataRow QueryPurchaseItem(ISqlServerConnection connection, int purchaseId)
        {
            var sql = "SELECT 発注番号, 発注行番号, 受注番号, 発注行番号 AS 受注行番号";
            sql += ", ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE H.発注番号 = I.発注番号 AND H.発注行番号 = I.発注行番号 AND I.受注番号 = 0 AND I.受発注行数 = 0), 0) AS 検品数";
            sql += " FROM T発注ファイル AS H";
            sql += " WHERE 発注連番 = @Id";

            var table = connection.ExecuteQuery(sql, new SqlParameter("@Id", purchaseId));
            return table.Rows.Count == 1 ? table.Rows[0] : null;
        }
    }
}
