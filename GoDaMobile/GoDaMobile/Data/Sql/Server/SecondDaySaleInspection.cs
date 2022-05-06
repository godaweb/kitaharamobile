using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
namespace GoDaMobile.Data.Sql.Server
{
    public static class SecondDaySaleInspection
    {
        public static DataRow[] SearchSaleInspectionData(this ISqlServerConnection connection, string productCode, string customerCode, string staffCode, string orderdate)
        {
#if DEBUG
            string sql = "";
            string wherecond = "", wherecond1 = "";
            if (!String.IsNullOrWhiteSpace(customerCode))
            {
                wherecond = " AND R.得意先コード = '" + customerCode + @"' "; 
                wherecond1 = " AND A.得意先コード = '" + customerCode + @"' ";
            }
            else
            {
                wherecond = " AND R.得意先コード between '0010001' and '0019999' ";
                wherecond1 = " AND A.得意先コード between '0010001' and '0019999' ";
            }
            if (!String.IsNullOrWhiteSpace(staffCode))
            {
                wherecond += " AND R.担当者コード ='" + staffCode + @"'";
                wherecond1 += " AND A.担当者コード ='" + staffCode + @"'";
            }

            sql = @"select t.*, isnull(t2.仕入合計,0) as 仕入合計,Isnull(t2.発注数,0) as 発注数,isnull(t2.売上累計数,0) as 売上累計数,isnull(t2.仕入累計数,0) as 仕入累計数 from 
(SELECT E.ＪＡＮコード as CheckJAN, P.規格, R.回答名,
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
 , ISNULL((SELECT SUM(総検品数) FROM Tドラスタ指示書データ AS I WHERE I.受注番号 = R.受注番号 AND I.受注行番号 = R.受注行番号 ), 0) AS 売数
 FROM T受注ファイル AS R
  LEFT JOIN T商品マスタ AS P ON R.商品コード = P.商品コード
  LEFT JOIN T担当者マスタ AS T ON R.担当者コード = T.担当者コード
  LEFT JOIN T得意先マスタ AS C ON R.得意先コード = C.得意先コード
  LEFT JOIN T仕入先マスタ AS S ON R.仕入先コード = S.仕入先コード
  LEFT join T発注ファイル AS A ON R.受注番号=A.受注番号 and R.受注行番号=A.発注行番号
  LEFT JOIN T仕入明細ファイル AS B ON A.発注行番号 = B.発注行番号 AND R.受注番号 = B.発注番号
  Left join Tドラスタ指示書データ as E on E.受注番号 = R.受注番号 AND E.受注行番号 = R.受注行番号
  WHERE R.商品コード = '" + productCode + @"'
 and R.受注日='" + orderdate + @"' 
  " + wherecond + @"
  AND (R.受注数 - R.売上累計数) > 0
  AND R.完了フラグ = 0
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
and A.受注日='" + orderdate + @"' 
" + wherecond1 + @"
  AND (A.受注数 - A.売上累計数) > 0
  AND A.完了フラグ = 0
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
  where
  t.受注番号 not in (select 受注番号 from T売上明細ファイル where T売上明細ファイル.受注番号=t.受注番号 and T売上明細ファイル.受注行番号=t.受注行番号) 
  and t.受注行番号 not in (select 受注行番号 from T売上明細ファイル where T売上明細ファイル.受注番号=t.受注番号 and T売上明細ファイル.受注行番号=t.受注行番号) 
  and t.受注番号 in (select 受注番号 from Tドラスタ指示書データ where Tドラスタ指示書データ.受注番号=t.受注番号 and Tドラスタ指示書データ.受注行番号=t.受注行番号) 
  and t.受注行番号 in (select 受注行番号 from Tドラスタ指示書データ where Tドラスタ指示書データ.受注番号=t.受注番号 and Tドラスタ指示書データ.受注行番号=t.受注行番号) 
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
        public static bool SDSalesInspectionSave(this ISqlServerConnection connection, SaleInspectionPageViewModel model, SaleInspectionPageItemViewModel item)
        {
            var sql = new SqlBuilder();
            var upsql = new SqlBuilder();
            var updatesql = new SqlBuilder();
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

            //
            updatesql.Append("update Tドラスタ指示書データ set 総検品数=" + item.NumberOfSold + " where 受注番号 ='" + item.ReceiveOrderNo + "' and 受注行番号='" + item.ReceiveOrderLineNo + "'");

            try
            {
                string chkjan = item.CheckJan.Length == 13 ? item.CheckJan.Substring(0, 4) : item.CheckJan.Substring(0, 3);
                if (chkjan == "406" || chkjan == "405" || chkjan == "2309")
                {
                    var sql1 = new SqlBuilder();
                    sql1.Append("INSERT INTO[dbo].[ドラスタバーコード] ");
                    sql1.Append("([OP],[日時],[受注日],[連番],[JAN],[MC],[出荷数],[更新フラグ],[得意先コード]) ");
                    sql1.Append("VALUES('" + GlobalSettings.Instance.Operator.Code + "',GETDATE(),'" + model.OrderedDate + "','999999','" + item.CheckJan + "','" + item.Standard + "','" + item.NumberOfSold + "'," + 0 + ",'" + model.CustomerCode + "')");
                    connection.ExecuteNonQuery(sql1.ToString());
                }

                connection.ExecuteNonQuery(upsql.ToString());
                connection.ExecuteNonQuery(updatesql.ToString());
                return connection.ExecuteNonQuery(
                    sql.ToString(),
                    new SqlParameter("@OPERATOR_CODE", GlobalSettings.Instance.Operator.Code),
                    new SqlParameter("@RECEIVE_NO", item.ReceiveOrderNo),
                    new SqlParameter("@RECEIVE_LINE_NO", item.ReceiveOrderLineNo),
                    new SqlParameter("@BARCODE", model.JAN), //20220121
                    new SqlParameter("@INSPECTION_NUMBER", item.NumberOfSold),
                    new SqlParameter("@TIMESTAMP", DateTime.Now),
                    new SqlParameter("@CUSTOMER_CODE", item.CustomerCode),
                    new SqlParameter("@STAFF_CODE", item.OperatorCode)
                ) == 1;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public static bool SaleCheckCondition(this ISqlServerConnection connection, SaleInspectionPageViewModel model, SaleInspectionPageItemViewModel item)
        {
            bool res = false;
            var sql = new SqlBuilder();
            sql.Append("select * from T売上検品データ as A where A.受注番号='" + item.ReceiveOrderNo + "' and 受注行番号='" + item.ReceiveOrderLineNo + "' and 更新区分 is null");
            DataTable dt = connection.ExecuteQuery(sql.ToString());
            res = dt.Rows.Count > 0 ? true : false;
            return res;
        }
    }
}
