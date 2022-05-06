using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class EditInspectionData
    {
        public static DataRow[] QueryInspectionDataEditing(this ISqlServerConnection connection, string operatorCode, string beginingDate, string endingDate, string jan)
        {
            var sql = new StringBuilder();

            sql.Append("SELECT ");
#if DEBUG
            //sql.Append(" TOP (20)");
#endif
            sql.Append("T発注ファイル.受注番号, T発注ファイル.発注行, T発注ファイル.得意先コード, T発注ファイル.得名, Tメーカーマスタ.メーカー名, T発注ファイル.商名, ");
            sql.Append("T発注ファイル.発注番号, T発注ファイル.仕名, T商品マスタ.バーコード, T検品データ.処理日, T発注ファイル.発注残数, T発注ファイル.受注残数, T検品データ.検品数, ");
            sql.Append("T発注ファイル.オペレーターコード, T発注ファイル.発注連番, T検品データ.連番, T発注ファイル.得意先担当者コード, T担当者マスタ.担当者名 ");
            sql.Append("FROM T発注ファイル INNER JOIN T検品データ ON T発注ファイル.発注番号 = T検品データ.発注番号 LEFT OUTER JOIN ");
            sql.Append("T商品マスタ ON T発注ファイル.商品コード = T商品マスタ.商品コード LEFT OUTER JOIN ");
            sql.Append("T担当者マスタ ON T発注ファイル.得意先担当者コード = T担当者マスタ.担当者コード LEFT OUTER JOIN ");
            sql.Append("Tメーカーマスタ ON T発注ファイル.メーカーコード = Tメーカーマスタ.メーカーコード");

            var conditionWhere = "";
            if (operatorCode != null && operatorCode != "")
            {
                conditionWhere = " WHERE (T検品データ.オペレーターコード = '" + operatorCode + "')";
            }
            if (beginingDate != null && beginingDate != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (T検品データ.処理日 >= CONVERT(DATETIME, '" + beginingDate + " 00:00:00', 102))";
                }
                else
                {
                    conditionWhere += " AND (T検品データ.処理日 >= CONVERT(DATETIME, '" + beginingDate + " 00:00:00', 102))";
                }
            }
            if (endingDate != null && endingDate != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (T検品データ.処理日 <= CONVERT(DATETIME, '" + endingDate + " 23:59:59.999', 102))";
                }
                else
                {
                    conditionWhere += " AND (T検品データ.処理日 <= CONVERT(DATETIME, '" + endingDate + " 23:59:59.999', 102))";
                }
            }
            if (jan != null && jan != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (T商品マスタ.バーコード = '" + jan + "')";
                }
                else
                {
                    conditionWhere += " AND (T商品マスタ.バーコード = '" + jan + "')";
                }
            }

            // 条件文字列の追加
            if (conditionWhere != "")
            {
                sql.Append(conditionWhere);
            }

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif

            using (var dt = connection.ExecuteQuery(sql))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                return rows;
            }
        }
    }
}
