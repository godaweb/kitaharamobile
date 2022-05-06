using GoDaMobile.Pages;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class DriversStandTransact1
    {
        public static bool UpdateDriversStaff1(this ISqlServerConnection connection, EditDriversStandPageViewModel model, DataRow row, int? shippingQty, bool? statChecked)
        {
            var sql = new SqlBuilder();
            var sql1 = new SqlBuilder();
            bool? checkdata = model.CheckedData;
            sql.Append("UPDATE Tドラスタ指示書データ ");
            sql.Append("SET 総検品数=" + shippingQty.ToString() + ", チェック=" + ((statChecked ?? false) ? "1" : "0") + " ");
            sql.Append("WHERE 受注連番=" + row["受注連番"] + " ");
#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();

            if(checkdata != null) // added by TTW 20200219
            {
                sql1.Append("UPDATE Tドラスタ指示書データ ");
                sql1.Append("SET エラーフラグ=" + ((checkdata ?? true) ? "1" : "0") + " ");
                sql1.Append("WHERE 受注日 = CONVERT(DATETIME, '" + model.OrderedDate + "', 102) and 得意先コード='" + model.CustomerCode + "' ");
#if DEBUG
                System.Diagnostics.Debug.WriteLine(sql1.ToString());
#endif
                String strSQL1 = sql1.ToString();
                connection.ExecuteNonQuery(strSQL1);
            }

            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            int result = connection.ExecuteNonQuery(strSQL);
            return result != 0;
        }

        public static bool InsertDriversStaff1(this ISqlServerConnection connection, EditDriversStandPageViewModel model, DataRow row, string operatorId, int? shippingQty)
        {
            if ((row["ＪＡＮコード"] == null) || (row["ＪＡＮコード"] is DBNull) || (row["ＪＡＮコード"] as string == ""))
                throw new Exception("ＪＡＮコードが必要です。");

            var Jan = row["ＪＡＮコード"].ToString().Split('.')[0];
            var sql = new SqlBuilder();
            sql.Append("INSERT INTO[dbo].[T売上検品データ] ");
            sql.Append("([オペレータコード],[受注番号],[受注行番号],[バーコード],[検品数],[処理時間],[得意先コード],[担当者コード]) ");
            sql.Append("VALUES('" + operatorId + "'," + row["受注番号"] + "," + row["受注行"] + "," + Jan + "," + shippingQty + ",GETDATE()," + row["得意先コード"] + ",'" + row["担当者コード"] + "')");
#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
  
    }
}
