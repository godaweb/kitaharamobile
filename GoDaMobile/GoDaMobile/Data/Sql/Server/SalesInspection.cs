using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class SalesInspection
    {
        public static bool SalesInspectionSave(this ISqlServerConnection connection, SendPageViewModel model, SendPageItemViewModel item)
        {
            var sql = new SqlBuilder();
            var upsql = new SqlBuilder();
            sql.Append("INSERT INTO T売上検品データ (");
            sql.Append("オペレータコード, 受注番号, 受注行番号, バーコード, 検品数, 処理時間, 得意先コード, 担当者コード");
            sql.Append(") VALUES (");
            sql.Append("@OPERATOR_CODE, @RECEIVE_NO, @RECEIVE_LINE_NO, @BARCODE, @INSPECTION_NUMBER, @TIMESTAMP, @CUSTOMER_CODE, @STAFF_CODE");
            sql.Append(")");
            // 20200804
            if (item.NumberOfSold > 0)
                upsql.Append("update T受注ファイル set 出荷指示発行フラグ=1 where 受注番号='" + item.ReceiveOrderNo + "' and 受注行番号='" + item.ReceiveOrderLineNo + "'");
            else
                upsql.Append("update T受注ファイル set 出荷指示発行フラグ=0 where 受注番号='" + item.ReceiveOrderNo + "' and 受注行番号='" + item.ReceiveOrderLineNo + "'");
            connection.ExecuteNonQuery(upsql.ToString());
            //
            return connection.ExecuteNonQuery(
                sql.ToString(),
                new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                new SqlParameter("@RECEIVE_NO", item.ReceiveOrderNo),
                new SqlParameter("@RECEIVE_LINE_NO", item.ReceiveOrderLineNo),
                new SqlParameter("@BARCODE", model.Barcode),
                new SqlParameter("@INSPECTION_NUMBER", item.NumberOfSold),
                new SqlParameter("@TIMESTAMP", DateTime.Now),
                new SqlParameter("@CUSTOMER_CODE", item.CustomerCode),
                new SqlParameter("@STAFF_CODE", item.OperatorCode)
            ) == 1;
        }

        public static bool CheckCondition(this ISqlServerConnection connection, SendPageViewModel model, SendPageItemViewModel item)
        {
            bool res = false;
            var sql = new SqlBuilder();
            sql.Append("select * from T売上検品データ as A where A.受注番号='"+item.ReceiveOrderNo+ "' and 受注行番号='"+item.ReceiveOrderLineNo+ "' and 更新区分 is null");
            DataTable dt = connection.ExecuteQuery(sql.ToString());
            res = dt.Rows.Count > 0 ? true : false;
            return res;
        }

        public static bool SaleInspectionUpdate(this ISqlServerConnection connection, SendPageViewModel model, SendPageItemViewModel item)
        {
            var sql = new SqlBuilder();
            var upsql = new SqlBuilder(); // 20200804
            DateTime date = DateTime.Now;
            sql.Append("update T売上検品データ set 検品数="+item.NumberOfSold+", 処理時間='"+date+"' where 受注番号='"+item.ReceiveOrderNo+"' and 受注行番号='"+item.ReceiveOrderLineNo+"'");
            connection.ExecuteNonQuery(sql.ToString());
            // 20200804
            if (item.NumberOfSold > 0)
                upsql.Append("update T受注ファイル set 出荷指示発行フラグ=1 where 受注番号='" + item.ReceiveOrderNo + "' and 受注行番号='" + item.ReceiveOrderLineNo + "'");
            else
                upsql.Append("update T受注ファイル set 出荷指示発行フラグ=0 where 受注番号='" + item.ReceiveOrderNo + "' and 受注行番号='" + item.ReceiveOrderLineNo + "'");
            connection.ExecuteNonQuery(upsql.ToString());
            //
            return true;
        }
    }

}
