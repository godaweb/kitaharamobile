using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data
{
    /// <summary>
    ///     検品作業の履歴を保持するテーブル
    /// </summary>
    class PickingHistoryTable : ISqliteTable
    {
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public PickingHistoryTable()
        {
            Sqlite.Instance.AsyncConnection.CreateTableAsync<PickingHistoryItem>().Wait();
        }

        /// <summary>
        ///     テーブル名を取得します。
        /// </summary>
        public string Name => "PickingHistory";


        /// <summary>
        ///     指定された日付の履歴を取得します。
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public Task<List<PickingHistoryItem>> GetHistoriesAsync(DateTime date)
        {
            var sql = new StringBuilder();
            sql.Append("SELECT * FROM {0}");

            var query = string.Format(sql.ToString(), Name);

            return Sqlite.Instance.AsyncConnection.QueryAsync<PickingHistoryItem>(query);
        }

        /// <summary>
        ///     データを登録します。
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public Task<int> InsertAsync(PickingHistoryItem item)
        {
            return Sqlite.Instance.AsyncConnection.InsertAsync(item);
        }
    }
}
