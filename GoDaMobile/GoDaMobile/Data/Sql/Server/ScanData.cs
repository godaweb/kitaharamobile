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

        public static DataRow[] SearchProductInquiryDataold(this ISqlServerConnection connection, string productcode, string customercode, string staffcode)
        {            
            string today = DateTime.Parse(DateTime.Now.ToString()).ToString("yyyy/MM/dd");
            string lastdate = DateTime.Parse(today).AddYears(-1).ToString("yyyy/MM/dd");
            customercode = String.IsNullOrEmpty(customercode) ? "" : "0010" + customercode;//20220728
            string wh = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh += String.IsNullOrEmpty(staffcode) ? "" : " and A.担当者コード='" + staffcode + "' ";
            string wh1 = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh1 += String.IsNullOrEmpty(staffcode) ? "" : " and A.仕入担当者コード='" + staffcode + "' ";
            string sql = @"SELECT
  cast(W_商品別受注出荷照会.受注日 as date) as 受注日,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.略名,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号,
 -- CASE WHEN W_商品別受注出荷照会＿出荷.売上伝票番号 IS NULL THEN W_商品別受注出荷照会.明細摘要 ELSE W_商品別受注出荷照会＿出荷.明細摘要 END AS 摘要,
  W_商品別受注出荷照会.受注数,
  W_商品別受注出荷照会.受注残,
  W_商品別受注出荷照会.発注数,
  W_商品別受注出荷照会.売上累計数,
  W_商品別受注出荷照会.仕入累計数,
  W_商品別受注出荷照会.回答納期,
  W_商品別受注出荷照会.回答名,
 -- W_商品別受注出荷照会＿出荷.売上日,
  W_商品別受注出荷照会＿出荷.売上伝票番号,
  W_商品別受注出荷照会＿出荷.数量,
  W_商品別受注出荷照会.発注番号,
  W_商品別受注出荷照会.売上区分コード,
  W_商品別受注出荷照会.仕入合計,
  W_商品別受注出荷照会.担当者コード,
  W_商品別受注出荷照会.発注区分  
 
FROM
(
(
SELECT  TOP 200
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  RTRIM(LTRIM(STR(A.受注番号)))+'-'+RTRIM(LTRIM(STR(A.受注行番号))) AS 受注番号,
 -- A.受注番号 as Test,--ttw
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数)-MAX(A.売上累計数) AS 受注残,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  SUM(D.数量) AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T仕入明細ファイル AS D 
ON B.発注行番号 = D.発注行番号 
AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + @"' " + wh + "  and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"' 
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)
UNION
(
SELECT  TOP 200 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  null AS 受注番号,
 -- null AS Test,--ttw
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数)-MAX(A.仕入累計数) AS 受注残,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  SUM(B.数量) AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T仕入明細ファイル AS B 
ON A.発注行番号 = B.発注行番号
AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + @"' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"'
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
)
) AS W_商品別受注出荷照会
LEFT JOIN 
(
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  T売上明細ファイル.売上日,
  T売上明細ファイル.数量,
  T売上明細ファイル.明細摘要, 
  T売上明細ファイル.売上伝票番号,
  W_商品別受注出荷照会.売上区分コード
FROM --W_商品別受注出荷照会 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 40
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  SUM(D.数量) AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T仕入明細ファイル AS D 
ON B.発注行番号 = D.発注行番号 
AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + @"' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"'
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)AS Q_商品別受注出荷履歴照会
)AS W_商品別受注出荷照会 
INNER JOIN T売上明細ファイル ON W_商品別受注出荷照会.受注連番 = T売上明細ファイル.受注連番
WHERE W_商品別受注出荷照会.売上区分コード<>0
) 
UNION
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  T仕入明細ファイル.仕入日,
  T仕入明細ファイル.数量,
  T仕入明細ファイル.明細摘要,
  T仕入明細ファイル.仕入伝票番号,
  W_商品別受注出荷照会.売上区分コード
FROM --W_商品別受注出荷照会 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 400 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  NULL AS 受注番号,
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  SUM(B.数量) AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T仕入明細ファイル AS B 
ON A.発注行番号 = B.発注行番号
AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + @"' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"'
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
ORDER BY 
  A.発注日 DESC,
  A.発注番号 DESC
)AS Q_商品別受注出荷履歴照会＿発注
)AS W_商品別受注出荷照会 
INNER JOIN T仕入明細ファイル ON W_商品別受注出荷照会.受注連番 = T仕入明細ファイル.発注連番
WHERE W_商品別受注出荷照会.売上区分コード=0
)
) AS W_商品別受注出荷照会＿出荷
ON W_商品別受注出荷照会.受注連番 = W_商品別受注出荷照会＿出荷.受注連番
ORDER BY
 W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC,
 W_商品別受注出荷照会＿出荷.売上日,
 W_商品別受注出荷照会＿出荷.売上伝票番号  "; // 20200723
            System.Diagnostics.Debug.WriteLine(sql.ToString());

            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];
                dt.Rows.CopyTo(rows, 0);
                return rows;
            }
        }

        public static DataRow[] SearchProductInquiryDataold1(this ISqlServerConnection connection, string productcode, string customercode, string staffcode)
        {
            string today = DateTime.Parse(DateTime.Now.ToString()).ToString("yyyy/MM/dd");
            string lastdate = DateTime.Parse(today).AddMonths(-6).ToString("yyyy/MM/dd");
            customercode = String.IsNullOrEmpty(customercode) ? "" : !String.IsNullOrEmpty(customercode) && customercode.Length <= 3 ? "0010" + customercode : customercode;//20220728
            string wh = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh += String.IsNullOrEmpty(staffcode) ? "" : " and A.担当者コード='" + staffcode + "' ";
            string wh1 = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh1 += String.IsNullOrEmpty(staffcode) ? "" : " and A.仕入担当者コード='" + staffcode + "' ";
            string sql = @"SELECT top 20
  cast(W_商品別受注出荷照会.受注日 as date) as 受注日,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.略名,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号,
 -- CASE WHEN W_商品別受注出荷照会＿出荷.売上伝票番号 IS NULL THEN W_商品別受注出荷照会.明細摘要 ELSE W_商品別受注出荷照会＿出荷.明細摘要 END AS 摘要,
  W_商品別受注出荷照会.受注数,
  W_商品別受注出荷照会.受注残,
  W_商品別受注出荷照会.発注数,
  W_商品別受注出荷照会.売上累計数,
  W_商品別受注出荷照会.仕入累計数,
  W_商品別受注出荷照会.回答納期,
  W_商品別受注出荷照会.回答名,
 -- W_商品別受注出荷照会＿出荷.売上日,
 -- W_商品別受注出荷照会＿出荷.売上伝票番号,
 -- W_商品別受注出荷照会＿出荷.数量,
  W_商品別受注出荷照会.発注番号,
  W_商品別受注出荷照会.売上区分コード,
  W_商品別受注出荷照会.仕入合計,
  W_商品別受注出荷照会.担当者コード,
  W_商品別受注出荷照会.発注区分  
 
FROM
(
(
SELECT  TOP 200
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  RTRIM(LTRIM(STR(A.受注番号)))+'-'+RTRIM(LTRIM(STR(A.受注行番号))) AS 受注番号,
 -- A.受注番号 as Test,--ttw
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数)-MAX(A.売上累計数) AS 受注残,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  0 AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
--LEFT JOIN T仕入明細ファイル AS D 
--ON B.発注行番号 = D.発注行番号 
--AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + "  and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"' 
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)
UNION
(
SELECT  TOP 200 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  null AS 受注番号,
 -- null AS Test,--ttw
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数)-MAX(A.仕入累計数) AS 受注残,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  0 AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
--LEFT JOIN T仕入明細ファイル AS B 
--ON A.発注行番号 = B.発注行番号
--AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"' 
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
)
) AS W_商品別受注出荷照会
LEFT JOIN 
(
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  W_商品別受注出荷照会.売上区分コード
FROM  
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 40
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  0 AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"' 
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)AS Q_商品別受注出荷履歴照会
)AS W_商品別受注出荷照会 

) 
UNION
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  W_商品別受注出荷照会.売上区分コード
FROM 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 400 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  NULL AS 受注番号,
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  0 AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"' 
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
ORDER BY 
  A.発注日 DESC,
  A.発注番号 DESC
)AS Q_商品別受注出荷履歴照会＿発注
)AS W_商品別受注出荷照会 
WHERE W_商品別受注出荷照会.売上区分コード=0
)
) AS W_商品別受注出荷照会＿出荷
ON W_商品別受注出荷照会.受注連番 = W_商品別受注出荷照会＿出荷.受注連番
ORDER BY
 W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC  "; // 20200723
            System.Diagnostics.Debug.WriteLine(sql.ToString());

            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];
                dt.Rows.CopyTo(rows, 0);
                return rows;
            }
        }

        public static DataRow[] InsertTempProductold(this ISqlServerConnection connection, string productcode, string customercode, string staffcode, string opcode)
        {
            string today = DateTime.Parse(DateTime.Now.ToString()).ToString("yyyy/MM/dd");
            string lastdate = DateTime.Parse(today).AddMonths(-6).ToString("yyyy/MM/dd");
            customercode = String.IsNullOrEmpty(customercode) ? "" : !String.IsNullOrEmpty(customercode) && customercode.Length <= 3 ? "0010" + customercode : customercode;//20220728
            string wh = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh += String.IsNullOrEmpty(staffcode) ? "" : " and A.担当者コード='" + staffcode + "' ";
            string wh1 = "";// String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh1 += String.IsNullOrEmpty(staffcode) ? "" : " and A.仕入担当者コード='" + staffcode + "' ";
            string sql = @" delete from Temp商品問合せ where OP='" + opcode + @"'
insert into Temp商品問合せ 
SELECT  ROW_NUMBER() OVER(ORDER BY W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC) AS Row#,
  cast(W_商品別受注出荷照会.受注日 as date) as 受注日,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.略名,
  W_商品別受注出荷照会.受注数,
  W_商品別受注出荷照会.受注残,
  W_商品別受注出荷照会.発注数,
  W_商品別受注出荷照会.売上累計数,
  W_商品別受注出荷照会.仕入累計数,
  W_商品別受注出荷照会.回答納期,
  W_商品別受注出荷照会.回答名,
  W_商品別受注出荷照会.売上区分コード,
  W_商品別受注出荷照会.仕入合計,
  W_商品別受注出荷照会.担当者コード,
  W_商品別受注出荷照会.発注区分  ,
  '" + opcode + @"' as OP
FROM
(
(
SELECT  TOP 200
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  RTRIM(LTRIM(STR(A.受注番号)))+'-'+RTRIM(LTRIM(STR(A.受注行番号))) AS 受注番号,
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数)-MAX(A.売上累計数) AS 受注残,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  0 AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
--LEFT JOIN T仕入明細ファイル AS D 
--ON B.発注行番号 = D.発注行番号 
--AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"' 
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)
UNION
(
SELECT  TOP 200 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  null AS 受注番号,
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数)-MAX(A.仕入累計数) AS 受注残,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  0 AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"' 
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
)
) AS W_商品別受注出荷照会
ORDER BY
 W _商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC 

select * from Temp商品問合せ  where OP='" + opcode + @"'  order by RowNo

"; // 20200723
            System.Diagnostics.Debug.WriteLine(sql.ToString());
            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];
                dt.Rows.CopyTo(rows, 0);
                return rows;
            }
        }

        public static DataRow[] InsertTempProductold1(this ISqlServerConnection connection, string productcode, string customercode, string staffcode, string opcode)
        {
            string today = DateTime.Parse(DateTime.Now.ToString()).ToString("yyyy/MM/dd");
            string lastdate = DateTime.Parse(today).AddMonths(-6).ToString("yyyy/MM/dd");
            customercode = String.IsNullOrEmpty(customercode) ? "" : !String.IsNullOrEmpty(customercode) && customercode.Length <= 3 ? "0010" + customercode : customercode;//20220728
            string wh = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh += String.IsNullOrEmpty(staffcode) ? "" : " and A.担当者コード='" + staffcode + "' ";
            string wh1 = "";// String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh1 += String.IsNullOrEmpty(staffcode) ? "" : " and A.仕入担当者コード='" + staffcode + "' ";
            string sql = @" delete from Temp商品問合せ where OP='" + opcode + @"'
insert into Temp商品問合せ 
SELECT  ROW_NUMBER() OVER(ORDER BY W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC) AS Row#,
  cast(W_商品別受注出荷照会.受注日 as date) as 受注日,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.略名,
  W_商品別受注出荷照会.受注数,
  W_商品別受注出荷照会.受注残,
  W_商品別受注出荷照会.発注数,
  W_商品別受注出荷照会.売上累計数,
  W_商品別受注出荷照会.仕入累計数,
  W_商品別受注出荷照会.回答納期,
  W_商品別受注出荷照会.回答名,
  W_商品別受注出荷照会.売上区分コード,
  W_商品別受注出荷照会.仕入合計,
  W_商品別受注出荷照会.担当者コード,
  W_商品別受注出荷照会.発注区分  ,
  W_商品別受注出荷照会＿出荷.数量,
'" + opcode + @"' as OP
FROM
(
(
SELECT  TOP 200
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  RTRIM(LTRIM(STR(A.受注番号)))+'-'+RTRIM(LTRIM(STR(A.受注行番号))) AS 受注番号,
  A.受注番号 as Test,--ttw
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数)-MAX(A.売上累計数) AS 受注残,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  SUM(D.数量) AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T仕入明細ファイル AS D 
ON B.発注行番号 = D.発注行番号 
AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"'
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)
UNION
(
SELECT  TOP 200 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  null AS 受注番号,
  null AS Test,--ttw
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数)-MAX(A.仕入累計数) AS 受注残,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  SUM(B.数量) AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T仕入明細ファイル AS B 
ON A.発注行番号 = B.発注行番号
AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"'
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
)
) AS W_商品別受注出荷照会
LEFT JOIN 
(
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  T売上明細ファイル.売上日,
  T売上明細ファイル.数量,
  T売上明細ファイル.明細摘要, 
  T売上明細ファイル.売上伝票番号,
  W_商品別受注出荷照会.売上区分コード
FROM --W_商品別受注出荷照会 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 40
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  SUM(D.数量) AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T仕入明細ファイル AS D 
ON B.発注行番号 = D.発注行番号 
AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"'
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)AS Q_商品別受注出荷履歴照会
)AS W_商品別受注出荷照会 
INNER JOIN T売上明細ファイル ON W_商品別受注出荷照会.受注連番 = T売上明細ファイル.受注連番
WHERE W_商品別受注出荷照会.売上区分コード<>0
) 
UNION
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  T仕入明細ファイル.仕入日,
  T仕入明細ファイル.数量,
  T仕入明細ファイル.明細摘要,
  T仕入明細ファイル.仕入伝票番号,
  W_商品別受注出荷照会.売上区分コード
FROM --W_商品別受注出荷照会 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 400 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  NULL AS 受注番号,
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  SUM(B.数量) AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T仕入明細ファイル AS B 
ON A.発注行番号 = B.発注行番号
AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"'
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
ORDER BY 
  A.発注日 DESC,
  A.発注番号 DESC
)AS Q_商品別受注出荷履歴照会＿発注
)AS W_商品別受注出荷照会 
INNER JOIN T仕入明細ファイル ON W_商品別受注出荷照会.受注連番 = T仕入明細ファイル.発注連番
WHERE W_商品別受注出荷照会.売上区分コード=0
)
) AS W_商品別受注出荷照会＿出荷
ON W_商品別受注出荷照会.受注連番 = W_商品別受注出荷照会＿出荷.受注連番
ORDER BY
 W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC,
 W_商品別受注出荷照会＿出荷.売上日,
 W_商品別受注出荷照会＿出荷.売上伝票番号;

select * from Temp商品問合せ  where OP='" + opcode + @"'  order by RowNo

"; // 20200723
            System.Diagnostics.Debug.WriteLine(sql.ToString());
            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];
                dt.Rows.CopyTo(rows, 0);
                return rows;
            }
        }

        public static DataRow[] InsertTempProduct(this ISqlServerConnection connection, string productcode, string customercode, string businesscd, string staffcode, string opcode, string page)
        {
            string today = DateTime.Parse(DateTime.Now.ToString()).ToString("yyyy/MM/dd");
            string lastdate = DateTime.Parse(today).AddMonths(-6).ToString("yyyy/MM/dd");
            customercode = String.IsNullOrEmpty(customercode) ? "" : !String.IsNullOrEmpty(customercode) && customercode.Length <= 3 ? "0010" + customercode : customercode;//20220728
            string wh = String.IsNullOrEmpty(customercode) ? "" : " and A.得意先コード = '" + customercode + "' ";
            wh += wh != "" && customercode.Length == 7 ? " or A.得意先コード = '" + businesscd + "'" : "";
            wh += String.IsNullOrEmpty(staffcode) ? "" : " and A.担当者コード='" + staffcode + "' ";
            string wh1 = "";
            wh1 += String.IsNullOrEmpty(staffcode) ? "" : " and A.仕入担当者コード='" + staffcode + "' ";
            string sql = @" delete from Temp商品問合せ where OP='" + opcode + @"' and Form='" + page + @"'
insert into Temp商品問合せ 
SELECT  ROW_NUMBER() OVER(ORDER BY W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC) AS Row#,
  cast(W_商品別受注出荷照会.受注日 as date) as 受注日,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.商品コード,
 W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.略名,
  W_商品別受注出荷照会.受注数,
  W_商品別受注出荷照会.受注残,
  W_商品別受注出荷照会.発注数,
  W_商品別受注出荷照会.売上累計数,
  W_商品別受注出荷照会.仕入累計数,
  W_商品別受注出荷照会.回答納期,
  W_商品別受注出荷照会.回答名,
  W_商品別受注出荷照会.売上区分コード,
  W_商品別受注出荷照会.仕入合計,
  W_商品別受注出荷照会.担当者コード,
  W_商品別受注出荷照会.発注区分  ,
  W_商品別受注出荷照会＿出荷.数量,
'" + opcode + @"' as OP,
'" + page + @"' as Form
FROM
(
(
SELECT  TOP 200
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  RTRIM(LTRIM(STR(A.受注番号)))+'-'+RTRIM(LTRIM(STR(A.受注行番号))) AS 受注番号,
  A.受注番号 as Test,--ttw
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数)-MAX(A.売上累計数) AS 受注残,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  SUM(D.数量) AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T仕入明細ファイル AS D 
ON B.発注行番号 = D.発注行番号 
AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"'
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)
UNION
(
SELECT  TOP 200 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  null AS 受注番号,
  null AS Test,--ttw
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数)-MAX(A.仕入累計数) AS 受注残,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  SUM(B.数量) AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T仕入明細ファイル AS B 
ON A.発注行番号 = B.発注行番号
AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"'
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
)
) AS W_商品別受注出荷照会
LEFT JOIN 
(
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,--  case when len (W_商品別受注出荷照会.得意先コード) = 7 then W_商品別受注出荷照会.業態コード else W_商品別受注出荷照会.得意先コード end as 得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  T売上明細ファイル.売上日,
  T売上明細ファイル.数量,
  T売上明細ファイル.明細摘要, 
  T売上明細ファイル.売上伝票番号,
  W_商品別受注出荷照会.売上区分コード
FROM --W_商品別受注出荷照会 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 40
  A.受注連番, 
  A.商品コード,
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.受注行番号,
  A.明細摘要,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  A.売上区分コード,
  SUM(D.数量) AS 仕入合計,
  A.担当者コード AS 担当者コード,
  CASE WHEN A.発注番号 = 0 THEN '' ELSE 'E' END AS 発注区分
FROM T受注ファイル AS A 
LEFT JOIN T発注ファイル AS B 
ON A.受注行番号 = B.発注行番号 
AND A.受注番号 = B.受注番号 
LEFT JOIN T仕入明細ファイル AS D 
ON B.発注行番号 = D.発注行番号 
AND B.発注番号 = D.発注番号 
LEFT JOIN T得意先マスタ AS C 
ON A.得意先コード = C.得意先コード 
WHERE A.商品コード='" + productcode + "' " + wh + " and A.受注日>='" + lastdate + "' and A.受注日<='" + today + @"'
GROUP BY
  A.受注日,
  A.得意先コード,
  C.略名,
  A.受注番号,
  A.商品コード,
  A.受注行番号,
  A.受注連番,
  A.明細摘要,
  A.売上区分コード,
  A.回答納期,A.回答名,
  A.発注番号,
  A.担当者コード
ORDER BY 
  A.受注日 DESC , 
  A.受注番号 DESC
)AS Q_商品別受注出荷履歴照会
)AS W_商品別受注出荷照会 
INNER JOIN T売上明細ファイル ON W_商品別受注出荷照会.受注連番 = T売上明細ファイル.受注連番
WHERE W_商品別受注出荷照会.売上区分コード<>0
) 
UNION
(
SELECT
  W_商品別受注出荷照会.商品コード,
  W_商品別受注出荷照会.受注連番,
  W_商品別受注出荷照会.得意先コード,
  W_商品別受注出荷照会.受注番号,
  W_商品別受注出荷照会.受注行番号, 
  T仕入明細ファイル.仕入日,
  T仕入明細ファイル.数量,
  T仕入明細ファイル.明細摘要,
  T仕入明細ファイル.仕入伝票番号,
  W_商品別受注出荷照会.売上区分コード
FROM --W_商品別受注出荷照会 
(
SELECT
  受注連番,
  商品コード, 
  受注日,
  得意先コード,
  略名, 
  受注番号,
  受注行番号,
  明細摘要,
  受注数-売上累計数 AS 受注残,
  受注数,
  売上累計数, 
  発注数,
  仕入累計数,
  回答納期,回答名,
  発注番号,
  売上区分コード,
  仕入合計,
  担当者コード,
  発注区分
FROM
(
SELECT  TOP 400 
  A.発注連番 AS 受注連番,
  A.商品コード,
  A.発注日 AS 受注日,
  '999999' AS 得意先コード,
  MAX(C.事業所名) AS 略名,
  NULL AS 受注番号,
  A.発注行番号 AS 受注行番号,
  A.明細摘要 AS 明細摘要,
  MAX(A.発注数) AS 受注数,
  MAX(A.仕入累計数) AS 売上累計数,
  MAX(A.発注数) AS 発注数,
  MAX(A.仕入累計数) AS 仕入累計数,
  A.回答納期,A.回答名,
  A.発注番号,
  0 AS 売上区分コード,
  SUM(B.数量) AS 仕入合計,
  A.仕入担当者コード AS 担当者コード,
  'M' AS 発注区分 
FROM T発注ファイル AS A 
LEFT JOIN T仕入明細ファイル AS B 
ON A.発注行番号 = B.発注行番号
AND A.発注番号 = B.発注番号
LEFT JOIN T事業所マスタ AS C
ON A.事業所コード = C.事業所コード 
WHERE A.商品コード='" + productcode + "' " + wh1 + " and A.発注日>='" + lastdate + "' and A.発注日<='" + today + @"'
AND A.受注番号 = 0 
GROUP BY 
  A.発注日,
  A.発注番号,
  A.商品コード,
  A.発注行番号,
  A.発注連番,
  A.明細摘要,
  A.回答納期,A.回答名,
  A.仕入担当者コード 
ORDER BY 
  A.発注日 DESC,
  A.発注番号 DESC
)AS Q_商品別受注出荷履歴照会＿発注
)AS W_商品別受注出荷照会 
INNER JOIN T仕入明細ファイル ON W_商品別受注出荷照会.受注連番 = T仕入明細ファイル.発注連番
WHERE W_商品別受注出荷照会.売上区分コード=0
)
) AS W_商品別受注出荷照会＿出荷
ON W_商品別受注出荷照会.受注連番 = W_商品別受注出荷照会＿出荷.受注連番
ORDER BY
 W_商品別受注出荷照会.受注日 DESC,
 W_商品別受注出荷照会.受注番号 DESC,
 W_商品別受注出荷照会＿出荷.売上日,
 W_商品別受注出荷照会＿出荷.売上伝票番号;

";
            string str = "select * from Temp商品問合せ  where OP='" + opcode + @"' and Form='" + page + @"'  order by RowNo";
            System.Diagnostics.Debug.WriteLine(sql.ToString());
            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var datatable = connection.ExecuteQuery(str.ToString());
                var rows = new DataRow[datatable.Rows.Count];
                datatable.Rows.CopyTo(rows, 0);
                return rows;
            }
        }


        public static DataRow[] SearchProductInquiryData(this ISqlServerConnection connection, string opcode, int strpoint, int endpoint, string page)
        {
            string sql = "select * from Temp商品問合せ  where OP='" + opcode + "' and Form='"+page+"' and  RowNo>=" + strpoint + " and RowNo<=" + endpoint + "  order by RowNo";

            System.Diagnostics.Debug.WriteLine(sql.ToString());

            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];
                dt.Rows.CopyTo(rows, 0);
                return rows;
            }
        }

    }
}
