using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class EditSalesData
    {
        //public static DataRow[] SearchSendData(this ISqlServerConnection connection, string productCode, string customerCode, string staffCode)
        public static DataRow[] QuerySalesDataEditing(this ISqlServerConnection connection, string operatorCode, string beginingDate, string endingDate, string jan)
        {
            var sql = new SqlBuilder();

            sql.Append("SELECT");
#if DEBUG
            sql.Append(" TOP (20)");
#endif
            sql.Append("T受注ファイル.受注番号, T受注ファイル.受注行, T受注ファイル.担当者コード, T担当者マスタ.担当者名, T受注ファイル.得意先コード, T受注ファイル.得名, ");
            sql.Append("T受注ファイル.メーカー名, T受注ファイル.商名, T受注ファイル.発注番号, T受注ファイル.仕名, T商品マスタ.バーコード, T売上検品データ.処理時間, ");
            sql.Append("T受注ファイル.発注残数, T受注ファイル.受注残数, T売上検品データ.検品数, T売上検品データ.連番 ");
            sql.Append("FROM T受注ファイル INNER JOIN T売上検品データ ON T受注ファイル.受注番号 = T売上検品データ.受注番号 AND T受注ファイル.受注行 = T売上検品データ.受注行番号 LEFT OUTER JOIN ");
            sql.Append("T商品マスタ ON T受注ファイル.商品コード = T商品マスタ.商品コード LEFT OUTER JOIN ");
            sql.Append("T担当者マスタ ON T受注ファイル.担当者コード = T担当者マスタ.担当者コード LEFT OUTER JOIN ");
            sql.Append("Tメーカーマスタ ON T受注ファイル.メーカーコード = Tメーカーマスタ.メーカーコード");

            var conditionWhere = " WHERE T受注ファイル.受注残数 <> 0";
            if (operatorCode != null && operatorCode != "")
            {
                conditionWhere += " AND (T売上検品データ.オペレータコード = '" + operatorCode + "')";
            }
            if (beginingDate != null && beginingDate != "")
            {
                conditionWhere += " AND (T売上検品データ.処理時間 >= CONVERT(DATETIME, '" + beginingDate + " 00:00:00', 102))";
            }
            if (endingDate != null && endingDate != "")
            {
                conditionWhere += " AND (T売上検品データ.処理時間 <= CONVERT(DATETIME, '" + endingDate + " 23:59:59.999', 102))";
            }
            if (jan != null && jan != "")
            {
                conditionWhere += " AND (T商品マスタ.バーコード = '" + jan + "')";
            }

            // 条件文字列の追加
            if (conditionWhere != "")
            {
                sql.Append(conditionWhere);
            }

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif

            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                return rows;
            }
        }
    }
}
