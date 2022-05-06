using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class BarCodeIssuance
    {
        public static DataRow GetBarcodeIssueJAN(this ISqlServerConnection connection, string jan, string storeno)
        { // JANコードによる検索
            string str = "";
            if (storeno == "4")
                str = "SELECT バーコード as ＪＡＮコード, * FROM T商品マスタ WHERE バーコード='" + jan + "'";
            else
            {
                storeno = storeno == "1" ? "450099" : storeno == "2" ? "910599" : storeno == "3" ? "612300" : "000000";
                str = "SELECT * FROM T商品変換マスタ WHERE ＪＡＮコード='" + jan + "' and 得意先コード='" + storeno + "'";
            }
            using (var tb = connection.ExecuteQuery(str))
            {
                // 1件のみ該当
                if (tb.Rows.Count == 1)
                {
                    return tb.Rows[0];
                }
                // 重複登録の検出
                if (tb.Rows.Count > 1)
                {
                    throw new NotSupportedException("Duplicated JAN code.");
                }
            }
            return null;
        }

        public static DataRow GetBarcodeIssueDC(this ISqlServerConnection connection, string dc, string storeno)
        {
            string str = "";
            if (storeno == "4")
                str = "SELECT バーコード as ＪＡＮコード, * FROM T商品マスタ WHERE 商品コード='" + dc + "'";
            else
            {
                storeno = storeno == "1" ? "450099" : storeno == "2" ? "910599" : storeno == "3" ? "612300" : "000000";
                str = "SELECT * FROM T商品変換マスタ WHERE 商品コード='" + dc + "' and 得意先コード='" + storeno + "'";
            }
            using (var tb = connection.ExecuteQuery(str))
            {
                // 1件のみ該当
                if (tb.Rows.Count == 1)
                {
                    return tb.Rows[0];
                }
                // 重複登録の検出
                if (tb.Rows.Count > 1)
                {
                    throw new NotSupportedException("Duplicated DC code.");
                }
            }
            return null;
        }

        public static DataRow SearchBarcodeData(this ISqlServerConnection connection, string dc, string storeno)
        {
            string str = "";
            if (storeno == "4")
            {
                str = @"select  A.バーコード, A.商品コード,A.商品名,A.規格 as メーカー品番,A.受注残数,(A.現在在庫数-A.受注残数) as 可能数,A.現在在庫数,A.発注残数,A.棚番 from T商品マスタ as A
                where A.商品コード = '" + dc + "' ";
            }
            else
            {
                storeno = storeno == "1" ? "450099" : storeno == "2" ? "910599" : storeno == "3" ? "612300" : "000000";
                str = @"select  B.ＪＡＮコード, B.商品コード,A.商品名,A.規格 as メーカー品番,A.受注残数,(A.現在在庫数-A.受注残数) as 可能数,A.現在在庫数,A.発注残数,A.棚番 from T商品マスタ as A
                left join T商品変換マスタ as B on A.商品コード = B.商品コード
                where B.得意先コード = '" + storeno + @"' and
                B.商品コード = '" + dc + "' ";
            }
            using (var tb = connection.ExecuteQuery(str))
            {
                // 1件のみ該当
                if (tb.Rows.Count == 1)
                {
                    return tb.Rows[0];
                }
                // 重複登録の検出
                if (tb.Rows.Count > 1)
                {
                    throw new NotSupportedException("Duplicated DC code.");
                }
            }
            return null;
        }

        public static bool InsertBarcodeIssuance(this ISqlServerConnection connection, BarcodeIssuancePageViewModel model, int sheetno)
        {
            var sql = new SqlBuilder();
            sql.Append("INSERT INTO[dbo].[ドラスタバーコード] ");
            sql.Append("([OP],[日時],[受注日],[連番],[JAN],[MC],[出荷数],[更新フラグ]) ");
            sql.Append("VALUES('" + GlobalSettings.Instance.Operator.Code + "',GETDATE(),GETDATE(),'999999','" + model.JAN + "','" + model.MC + "','" + sheetno + "'," + 0 + ")");
            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
    }
}
