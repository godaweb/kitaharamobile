using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class ReceivedOrder
    {
        public static DataRow[] SearchSendData(this ISqlServerConnection connection, string productCode, string customerCode, string staffCode)
        {
            //var sql = new SqlBuilder();

            //            sql.Append("SELECT");
            //#if DEBUG
            //            // sql.Append(" TOP (20)"); // command by TTW 20200227
            //#endif
            //            sql.Append("   ISNULL(B.数量,0) as 数量 ,R.受注数 as 発注数 ,A.仕入累計数, R.売上累計数,");
            //            sql.Append("   R.受注番号, R.受注行番号, R.発注番号, R.受注行番号 AS 発注行番号, R.発注連番, R.受注数, R.担当者コード, R.売上区分コード, R.得意先コード");
            //            sql.Append(" , ISNULL(R.発注有無区分, 0) AS 発注有無区分");
            //            sql.Append(" , P.バーコード, P.発注残数");
            //            sql.Append(" , C.略名 AS 得名");
            //            sql.Append(" , S.略名 AS 仕名");
            //            sql.Append(" , T.担当者名");
            //            sql.Append(" , ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE ISNULL(R.受注番号, 0) = I.受注番号 AND ISNULL(R.受注行番号, 0) = I.受発注行数), 0) AS 検数");
            //            sql.Append(" , ISNULL((SELECT SUM(在庫数) FROM T仕入明細ファイル D WHERE R.発注番号 = D.発注番号 AND R.受注行番号 = D.発注行番号), 0) AS 仕数");
            //            sql.Append(" , (R.受注数 - R.売上累計数) AS 受残");
            //            sql.Append(" , ISNULL((SELECT SUM(検品数) FROM T売上検品データ AS I WHERE I.受注番号 = R.受注番号 AND I.受注行番号 = R.受注行番号 AND I.更新区分 is null ), 0) AS 売数");
            //            sql.Append("  FROM T受注ファイル AS R");
            //            sql.Append("  LEFT JOIN T商品マスタ AS P ON R.商品コード = P.商品コード");
            //            sql.Append("  LEFT JOIN T担当者マスタ AS T ON R.担当者コード = T.担当者コード");
            //            sql.Append("  LEFT JOIN T得意先マスタ AS C ON R.得意先コード = C.得意先コード");
            //            sql.Append("  LEFT JOIN T仕入先マスタ AS S ON R.仕入先コード = S.仕入先コード");
            //            sql.Append("  left join T発注ファイル AS A ON R.受注番号=A.受注番号 and R.受注行番号=A.発注行番号");
            //            sql.Append("  LEFT JOIN T仕入明細ファイル AS B ON A.発注行番号 = B.発注行番号 AND R.受注番号 = B.発注番号");
            //            sql.Append(" WHERE R.商品コード = @PRODUCT_CODE");
            //            //sql.Append("  AND P.発注残数 > 0"); // added by TTW 20200526
            //            sql.Append("  AND (R.受注数 - R.売上累計数) > 0"); // command by TTW 20200526
            //            //sql.Append("  AND (SELECT COUNT(*) FROM T検品データ AS I WHERE R.受注番号 = I.受注番号 AND R.受注行番号 = I.受発注行数) > 0");
            //            sql.Append(" AND R.完了フラグ = 0");

            //            var list = new List<SqlParameter>
            //            {
            //                new SqlParameter("@PRODUCT_CODE", productCode),                
            //            };
            //            if (!string.IsNullOrWhiteSpace(customerCode))
            //            {
            //                sql.Append("  AND R.得意先コード = @CUSTOMER_CODE");
            //                list.Add(new SqlParameter("@CUSTOMER_CODE", customerCode));
            //            }
            //            if (!string.IsNullOrWhiteSpace(staffCode))
            //            {
            //                sql.Append("  AND R.担当者コード = @STAFF_CODE");
            //                list.Add(new SqlParameter("@STAFF_CODE", staffCode));
            //            }
            //            sql.Append(" order by 売数 asc, R.受注番号 asc");
#if DEBUG

            string sql = "";
            string wherecond = "", wherecond1 = "";
            if (!String.IsNullOrWhiteSpace(customerCode)) 
            {
                wherecond = " AND R.得意先コード = '" + customerCode + @"'  "; 
                wherecond1 = " AND A.得意先コード = '" + customerCode + @"'  ";
            }
            if (!String.IsNullOrWhiteSpace(staffCode))
            {
                wherecond += " AND R.担当者コード ='" + staffCode + @"'";
                wherecond1 += " AND A.担当者コード ='" + staffCode + @"'";
            }
               
            sql = @"select t.*, isnull(t2.仕入合計,0) as 仕入合計,Isnull(t2.発注数,0) as 発注数,isnull(t2.売上累計数,0) as 売上累計数,isnull(t2.仕入累計数,0) as 仕入累計数 from 
(SELECT  R.回答名,
 ISNULL(B.数量,0) as 数量,R.受注番号, R.受注行番号, R.発注番号, R.受注行番号 AS 発注行番号, R.発注連番, R.受注数, R.担当者コード, R.売上区分コード, R.得意先コード
 , ISNULL(R.発注有無区分, 0) AS 発注有無区分
 , P.バーコード, P.発注残数    
 , C.略名 AS 得名
 , S.略名 AS 仕名
 , T.担当者名
 , ISNULL((SELECT SUM(検品数) FROM T検品データ AS I WHERE ISNULL(R.受注番号, 0) = I.受注番号 AND ISNULL(R.受注行番号, 0) = I.受発注行数), 0) AS 検数
 , ISNULL((SELECT SUM(在庫数) FROM T仕入明細ファイル D WHERE R.発注番号 = D.発注番号 AND R.受注行番号 = D.発注行番号), 0) AS 仕数old
 ,ISNULL((SELECT SUM(仕入累計数) FROM T発注ファイル D WHERE R.発注番号 = D.発注番号 AND R.受注行番号 = D.発注行番号), 0) AS 仕数
 , (R.受注数 - R.売上累計数) AS 受残
 , ISNULL((SELECT SUM(検品数) FROM T売上検品データ AS I WHERE I.受注番号 = R.受注番号 AND I.受注行番号 = R.受注行番号 AND I.更新区分 is null ), 0) AS 売数

 FROM T受注ファイル AS R
  LEFT JOIN T商品マスタ AS P ON R.商品コード = P.商品コード
  LEFT JOIN T担当者マスタ AS T ON R.担当者コード = T.担当者コード
  LEFT JOIN T得意先マスタ AS C ON R.得意先コード = C.得意先コード
  LEFT JOIN T仕入先マスタ AS S ON R.仕入先コード = S.仕入先コード
  LEFT join T発注ファイル AS A ON R.受注番号=A.受注番号 and R.受注行番号=A.発注行番号
  LEFT JOIN T仕入明細ファイル AS B ON A.発注行番号 = B.発注行番号 AND R.受注番号 = B.発注番号
  WHERE R.商品コード = '" + productCode + @"' 
  "+ wherecond + @"
  AND (R.受注数 - R.売上累計数) > 0
  AND R.完了フラグ = 0 and LEN(R.得意先コード)<7
  And (R.回答名  not like '!!%' or R.回答名 is null)
 ) as t

 left join 
 (select  A.受注行番号,A.受注番号,
  MAX(A.受注数)-MAX(A.売上累計数) AS 受注残,
  MAX(A.受注数) AS 受注数,
  MAX(A.売上累計数) AS 売上累計数,
  MAX(B.発注数) AS 発注数,
  MAX(B.仕入累計数) AS 仕入累計数,
  SUM(D.数量) AS 仕入合計 from T受注ファイル as A 
 left join T発注ファイル as B ON A.受注行番号 = B.発注行番号 
 AND A.受注番号 = B.受注番号 
 left join  T仕入明細ファイル AS D 
 ON B.発注行番号 = D.発注行番号 
 AND B.発注番号 = D.発注番号 
 LEFT JOIN T得意先マスタ AS C 
 ON A.得意先コード = C.得意先コード 
 where A.商品コード= '" + productCode + @"'
" + wherecond1 + @"
  AND (A.受注数 - A.売上累計数) > 0
  AND A.完了フラグ = 0 and LEN(A.得意先コード)<7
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
  A.回答納期,
  A.発注番号,
  A.担当者コード
  ) as t2
   on t.受注番号=t2.受注番号 and t.受注行番号=t2.受注行番号
   order by t.売数 asc, t.受注番号 asc";
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif

          //  using (var dt = connection.ExecuteQuery(sql.ToString(), list.ToArray()))
            using (var dt = connection.ExecuteQuery(sql.ToString()))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                return rows;
            }
        }
    }
}
