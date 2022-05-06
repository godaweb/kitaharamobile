using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data
{
    /// <summary>
    ///     検品保留情報テーブル
    /// </summary>
    public class PickingHolderTable : ISqliteTable
    {
        public PickingHolderTable()
        {
        }

        public string Name => "PickingHolder";


        public Task InitializeAsync()
        {
            return Task.Run(async () =>
            {
                await Sqlite.Instance.AsyncConnection.CreateTableAsync<PickingHolderItem>();
//                await Sqlite.Instance.AsyncConnection.DeleteAllAsync<PickingHolderItem>();
            });
        }


        public Task<List<PickingHolderItem>> GetItemsAsync()
        {
            return Sqlite.Instance.AsyncConnection.Table<PickingHolderItem>().ToListAsync();
        }

        public Task<List<PickingHolderItem>> GetItemsByOperatorAsync(string @operator)
        {
            var sql = new StringBuilder();
            sql.Append("SELECT *");
            sql.Append(" FROM {0}");
            sql.Append(" WHERE OperatorCode = ?");

            var query = string.Format(sql.ToString(), Name);

            return Sqlite.Instance.AsyncConnection.QueryAsync<PickingHolderItem>(query, @operator);
        }

        public Task<List<PickingHolderItem>> GetGroupItemsAsync()
        {
            return Task.Run(async () =>
            {
                var sql = new StringBuilder();
                sql.Append("SELECT SUM(NumberOfInspection) AS NumberOfInspection");
                sql.Append(", OrderId, OrderType, ProductCode");
                sql.Append(", ReceiveOrderNo, ReceiveOrderLineNo, PurchaseOrderNo, PurchaseOrderLineNo");
                sql.Append(" FROM {0}");
                sql.Append(" GROUP BY OrderId, OrderType, ProductCode, ReceiveOrderNo, ReceiveOrderLineNo, PurchaseOrderNo, PurchaseOrderLineNo");

                var query = string.Format(sql.ToString(), Name);

                return await Sqlite.Instance.AsyncConnection.QueryAsync<PickingHolderItem>(query);
            });
        }

        public async Task<PickingHolderItem> GetItemByOrder(PickingHolderItemType type, int orderId)
        {
            var sql = new StringBuilder();
            sql.Append("SELECT SUM(NumberOfInspection) AS NumberOfInspection");
            sql.Append(", OrderId, OrderType, ProductCode");
            sql.Append(", ReceiveOrderNo, ReceiveOrderLineNo, PurchaseOrderNo, PurchaseOrderLineNo");
            sql.Append(" FROM {0}");
            sql.Append(" WHERE OrderType = ? AND OrderId = ?");
            sql.Append(" GROUP BY OrderId, OrderType, ProductCode, ReceiveOrderNo, ReceiveOrderLineNo, PurchaseOrderNo, PurchaseOrderLineNo");

            var query = string.Format(sql.ToString(), Name);

            return await Sqlite.Instance.AsyncConnection.FindWithQueryAsync<PickingHolderItem>(query, type, orderId);
        }

        public Task<List<PickingHolderItem>> GetItemsByOperatorAndProduct(string @operator, string product)
        {
            var sql = string.Format("SELECT * FROM {0} WHERE OperatorCode = ? AND ProductCode = ?", Name);
            return Sqlite.Instance.AsyncConnection.QueryAsync<PickingHolderItem>(sql, @operator, product);
        }

        public async Task<PickingHolderItem> GetItemByReceivedAsync(string @operator, string product, int? purchase, int? purchaseLine, int? receive, int? receiveLine)
        {
            var sql = string.Format("SELECT * FROM {0} WHERE ReceiveOrderNo = ? AND ReceiveOrderLineNo = ? AND PurchaseOrderNo = ? AND PurchaseOrderLineNo = ? AND OrderType = ? ORDER BY Id DESC", Name);
            var item = await Sqlite.Instance.AsyncConnection.QueryAsync<PickingHolderItem>(sql, receive, receiveLine, 0, 0, OrderType.Received);
            if (item.Count > 0)
            {
                await DeleteItemAsync(item[0]);
                return item[0];
            }
            return null;
        }

        public Task<PickingHolderItem> GetItemByReceivedAndPurchaseAsync(string @operator, string product, int? purchase, int? purchaseLine, int? receive, int? receiveLine)
        {
            return Task.Run(async () =>
            {
                var sql = string.Format("SELECT * FROM {0} WHERE ReceiveOrderNo = ? AND ReceiveOrderLineNo = ? AND PurchaseOrderNo = ? AND PurchaseOrderLineNo = ? ORDER BY Id DESC", Name);
                var item = await Sqlite.Instance.AsyncConnection.QueryAsync<PickingHolderItem>(sql, receive, receiveLine, purchase, purchaseLine);
                if (item.Count > 0)
                {
                    await DeleteItemAsync(item[0]);
                    return item[0];
                }
                return null;
            });
        }

        public async Task<PickingHolderItem> GetItemByPurchaseAsync(string @operator, string product, int? purchase, int? purchaseLine, int? receive, int? receiveLine)
        {
            var sql = string.Format("SELECT * FROM {0} WHERE ReceiveOrderNo = ? AND ReceiveOrderLineNo = ? AND PurchaseOrderNo = ? AND PurchaseOrderLineNo = ? AND OrderType = ? ORDER BY Id DESC", Name);
            var item = await Sqlite.Instance.AsyncConnection.QueryAsync<PickingHolderItem>(sql, 0, 0, purchase, purchaseLine, OrderType.Purchase);
            if (item.Count > 0)
            {
                await DeleteItemAsync(item[0]);
                return item[0];
            }
            return null;
        }

        public Task<int> SaveItemAsync(PickingHolderItem item)
        {
            return Task.Run(async () =>
            {
                if (item.Id != 0)
                {
                    await DeleteItemAsync(item);
                    return await Sqlite.Instance.AsyncConnection.UpdateAsync(item);
                }
                else
                {
                    await DeleteItemAsync(item);
                    return await Sqlite.Instance.AsyncConnection.InsertAsync(item);
                }
            });
        }

        public async Task<int> DeleteItemAsync(PickingHolderItem item)
        {
            var sql = new SqlBuilder();
            sql.Append("DELETE FROM {0}");
            sql.Append(" WHERE OrderType = ?");
            sql.Append(" AND ReceiveOrderNo = ?");
            sql.Append(" AND ReceiveOrderLineNo = ?");
            sql.Append(" AND PurchaseOrderNo = ?");
            sql.Append(" AND PurchaseOrderLineNo = ?");

            await Sqlite.Instance.AsyncConnection.ExecuteAsync(
                string.Format(sql.ToString(), Name),
                item.OrderType,
                item.ReceiveOrderNo,
                item.ReceiveOrderLineNo,
                item.PurchaseOrderNo,
                item.PurchaseOrderLineNo
            );

            return await Sqlite.Instance.AsyncConnection.DeleteAsync(item);
        }

        public async Task<int> DeleteItemAsync(ReceivePageItemViewModel item)
        {
            var sql = new SqlBuilder();
            sql.Append("DELETE FROM {0}");
            sql.Append(" WHERE OrderType = ?");
            sql.Append(" AND ReceiveOrderNo = ?");
            sql.Append(" AND ReceiveOrderLineNo = ?");
            sql.Append(" AND PurchaseOrderNo = ?");
            sql.Append(" AND PurchaseOrderLineNo = ?");

            return await Sqlite.Instance.AsyncConnection.ExecuteAsync(
                string.Format(sql.ToString(), Name),
                item.GetOrderType(),
                item.ReceiveOrderNo,
                item.ReceiveOrderLineNo,
                item.PurchaseOrderNo,
                item.PurchaseOrderLineNo
            );
        }
    }
}
