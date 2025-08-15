using GoDaMobile.Pages;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Data.Sql.Server
{
    public static class UpdateWebOrderEntry
    {
        public static bool WebOrderEntrySave(this ISqlServerConnection connection, DataRow row, string remark, int orderReceived, string opcode, string customercd, string staffcd, string jan)
        {
            var sql = new SqlBuilder();
            DateTime date = DateTime.Now;
            sql.Append("INSERT INTO[dbo].[T受注ハンディデータ] ");
            sql.Append("([オペレータ],[バーコード],[受注数],[処理時間],[得意先コード],[担当者],[商品コード],[商品名],[MC],[備考],[更新区分]) ");
            sql.Append("VALUES('" + opcode + "','" + jan + "'," + orderReceived + ",'" + date.ToString("yyyy/MM/dd") + "','" + customercd + "','" + staffcd + "','" + row["商品コード"] + "','" + row["商品名"] + "','" + row["メーカー品番"] + "','" + remark + "',0)");

            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
    }
}
