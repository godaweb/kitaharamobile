using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data.Sql.Server
{
    public static class ScanData
    {
        public static DataRow SearchProductCode(this ISqlServerConnection connection, string janOrCode)
        {
            if (janOrCode.Length < 13)
            {
                var code = "";
                if (janOrCode.Contains("A"))
                { code = janOrCode.Trim('A', 'a'); }
                code = janOrCode;
                using (var tb = connection.ExecuteQuery(
                        "SELECT * FROM T商品マスタ WHERE 商品コード=@CODE",
                        new[] { new SqlParameter("@CODE", code) }
                    ))
                    {
                        // 1件のみ該当
                        if (tb.Rows.Count == 1)
                        {
                            return tb.Rows[0];
                        }
                    }                
            }
            else
            {
                // JANコードによる検索
                using (var tb = connection.ExecuteQuery(
                    "SELECT * FROM T商品マスタ WHERE バーコード=@JAN",
                    new[] { new SqlParameter("@JAN", janOrCode) }
                ))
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
            }
            // パディングを削除
            
            return null;
        }
        // (cast(A.受注番号 as varchar) +'-'+cast(A.受注行 as varchar)) as 受注番号 ,
        public static DataRow[] SearchScanDataItem(this ISqlServerConnection connection, string productcode)
        {
            string sql = @"select top 30 A.完了フラグ as Flg1,B.完了フラグ as Flg2,A.受注番号,A.受注行,A.得意先コード,A.担当者コード,F.メーカー名,E.メーカー品番,A.商名,A.担当者コード,A.得名,           
            isnull(B.仕入累計数,0) as 仕入累計数 ,Isnull(C.検品数,0) as 入検,isnull(D.検品数,0) as 売検,D.オペレータコード
            ,A.発注番号,A.受注行,A.受注数,D.連番 -- 20200804
            from T受注ファイル as A
            left join T発注ファイル as B on A.商品コード = B.商品コード and A.受注番号=B.受注番号 and A.受注行=B.発注行番号
            left join T検品データ as C on A.受注番号 = C.受注番号 and A.受注行 = C.受発注行数
            left join T売上検品データ as D on A.受注番号 = D.受注番号 and A.受注行 = D.受注行番号
            left join T商品マスタ as E on A.商品コード= E.商品コード
			left join Tメーカーマスタ as F on E.メーカーコード=F.メーカーコード
            where A.商品コード='" + productcode+ @"' --and A.完了フラグ != 1 and B.完了フラグ!=1
            order by A.受注日 desc, A.受注番号 desc "; // 20200723
            System.Diagnostics.Debug.WriteLine(sql.ToString());
            
            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];
                dt.Rows.CopyTo(rows, 0);
                return rows;
            }
        }

        public static async Task<bool> ScanInspectionUpdate(this ISqlServerConnection connection, ScanPageViewModel model, ScanPageItemViewModel item)
        {
            var sqlen = new SqlBuilder();
            var sqlinsU = new SqlBuilder();
            var sqlinsI = new SqlBuilder();
            var sqlinsE = new SqlBuilder();
            var upsql = new SqlBuilder(); // 20200804
            DateTime date = DateTime.Now;
            bool res = false;
            try
            {
                if (item.EntranceExamOld != item.EntranceExam)
                {
                    sqlen.Append("update T検品データ set 検品数=" + item.EntranceExam + ", 処理日='"+ date +"' where 受注番号='" + item.OrderNum + "' and 受発注行数='" + item.OrderLineNumber + "' and 検品数="+item.EntranceExamOld+"");
                    int str = connection.ExecuteNonQuery(sqlen.ToString());
                    if (str == 0) // 20200729
                    {
                        sqlinsE.Append("insert into T検品データ values('" + item.OperatorCode + "','" + item.OrderNum1 + "','" + item.OrderLineNumber + "'," + item.OrderNum + "," + item.OrderLineNumber + ",GETDATE(),'" + item.EntranceExam + "')");
                        connection.ExecuteNonQuery(sqlinsE.ToString());
                    }
                }
                if (item.SaleInspectionOld != item.SaleInspection)
                {
                    sqlinsU.Append("update T売上検品データ set 検品数=" + item.SaleInspection + ", 処理時間='" + date + "'  where 受注番号='" + item.OrderNum + "' and 受注行番号='" + item.OrderLineNumber + "' and 連番=" + item.SerialNo+"");
                    int str = connection.ExecuteNonQuery(sqlinsU.ToString());
                    if (str == 0)
                    {
                        sqlinsI.Append("insert into T売上検品データ values('" + item.OperatorCode + "','" + item.OrderNum + "','" + item.OrderLineNumber + "'," + model.JAN + "," + item.SaleInspection + ",GETDATE(),'" + item.CustomerCode + "','" + item.StaffCode + "',null)");
                        connection.ExecuteNonQuery(sqlinsI.ToString());
                    }
                    //20200804
                    if (item.SaleInspection > 0)
                        upsql.Append("update T受注ファイル set 出荷指示発行フラグ=1 where 受注番号='" + item.OrderNum + "' and 受注行番号='" + item.OrderLineNumber + "'");
                    else
                        upsql.Append("update T受注ファイル set 出荷指示発行フラグ=0 where 受注番号='" + item.OrderNum + "' and 受注行番号='" + item.OrderLineNumber + "'");
                    connection.ExecuteNonQuery(upsql.ToString());
                    //
                }
                res = true;
            }
            catch (Exception ex)
            {
                res = false;
            }
            await Task.Delay(300);
            return res;
        }

    }
}
