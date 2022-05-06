using GoDaMobile.Pages;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
 
    public static class InventoryCheck
    {
        public static string OPcode = GlobalSettings.Instance.Operator.Code;
        public static DataRow InventoryCheckGetRowold(this ISqlServerConnection connection, string orderedDate, int index, string stffcode)
        {
            string str = " ";
            if (stffcode != "")
                str = " where W.担当者コード = '" + stffcode + "' and W.得意先コード between '0010001' and  '0019999' and Y.受注日='"+orderedDate+ @"' and Isnull(P.在庫数,0)<>0 and isnull(Y.受注数,0) <> isnull(Y.総検品数,0) ";
            else
                str = " where  W.得意先コード  between '0010001' and  '0019999' and isnull(Y.受注数,0) <> isnull(Y.総検品数,0) ";
            string strSQL = @"select top 1 * from (select top " + index + @" * from (SELECT  top " + index + @"  ROW_NUMBER() OVER(ORDER BY W.商品コード,T.与信限度 ) AS RowNo,
 W.メーカー名 AS メーカー名, 
 W.メーカーコード as メーカーコード,
 W.商名 AS 商名,
 W.メーカー品番 AS メーカー品番,
 W.棚番 AS 棚番,
 W.発注番号 AS 発注番号,
 W.発注行番号 AS 発注行番号,
 W.受注番号 AS 受注番号,
 W.受注行 AS 受注行,
 CONVERT(int,W.受注残数) AS 受注残数,
 W.得意先コード AS 得意先コード,
 W.得名 AS 得名,
 CONVERT(NVARCHAR, W.受注日, 11) AS 受注日,
 W.商品コード AS 商品コード,
 W.担当者コード AS 担当者コード,
 W.担当者名 AS 担当者名,
 W.売上区分コード AS 売上区分コード,
 W.受注番号行 AS 受注番号行,
 W.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, W.入荷日, 11) AS 入荷日
 ,W.可能数,P.バーコード,P.発注残数 as 発残 ,(isnull(Y.受注数,0) - isnull(Y.総検品数,0)) as 受注数,isnull(Y.受注数,0) as numorder,R.数量 ,R.数量 as 仕入数
FROM (
 SELECT E.メーカー名,E.メーカーコード,A.商名,D.メーカー品番,D.棚番,A.発注番号,A.発注行番号,C.受注番号,C.受注行,
 A.数量 AS Ｅ入荷,0 AS Ｍ入荷,
 ( C.受注数 - C.売上累計数) AS 受注残数,C.得意先コード,C.得名,C.受注日,A.商品コード,C.担当者コード,F.担当者名,C.売上区分コード
 ,(RTRIM(C.受注番号) + '-' +RTRIM(C.受注行)) AS 受注番号行
 ,CASE WHEN C.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名
 ,A.入荷日
 ,0 AS 可能数
  FROM (
  SELECT 発注番号, 発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日
  FROM T仕入明細ファイル
	WHERE 入荷日 ='" + orderedDate + @"'

AND オーダー区分 = 'E'
AND isnull(発注番号,0) <> 0
GROUP BY 発注番号, 発注行番号, 商名, 商品コード,メーカーコード,入荷日 ) AS A
INNER JOIN T受注ファイル AS C ON A.発注番号 = C.発注番号 AND A.発注行番号 = C.受注行番号 and C.受注日='" + orderedDate + @"' and C.完了INDEX<>1
AND ( C.受注数 - C.売上累計数) <>0
INNER JOIN T商品マスタ AS D ON A.商品コード = D.商品コード
LEFT JOIN Tメーカーマスタ AS E ON A.メーカーコード = E.メーカーコード
INNER JOIN T担当者マスタ AS F ON C.担当者コード = F.担当者コード

  UNION ALL 
 SELECT 
 L.メーカー名 AS メーカー名,
 L.メーカーコード as メーカーコード,
 L.商名 AS 商名,
 L.メーカー品番 AS メーカー品番,
 L.棚番 AS 棚番,
 L.発注番号 AS 発注番号,
 L.発注行番号 AS 発注行番号,
 L.受注番号 AS 受注番号,
 L.受注行 AS 受注行,
 CONVERT(int,L.Ｅ入荷) AS E入荷,
 CONVERT(int,L.Ｍ入荷) AS M入荷,
 CONVERT(int,L.受注残数) AS 受注残数,
 L.得意先コード AS 得意先コード,
 L.得名 AS 得名,
 CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
 L.商品コード AS 商品コード,
 L.担当者コード AS 担当者コード,
 L.担当者名 AS 担当者名,
 L.売上区分コード AS 売上区分コード,
 L.受注番号行 AS 受注番号行,
 L.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
 ,L.可能数
  FROM (
  SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号, 
 B.受注番号,B.受注行, 0 AS Ｅ入荷,A.数量 AS Ｍ入荷,
 ( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
  C.諸口区分,B.売上区分コード
 ,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
 ,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名
 ,A.入荷日
 ,0 AS 可能数
  FROM (
  SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日 
  FROM T仕入明細ファイル  
WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'M'
  AND isnull(発注番号,0) <> 0
  AND 数量 >= 0
  GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A 
  INNER JOIN T受注ファイル AS B ON A.発注番号 = B.発注番号  and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
  AND A.商品コード = B.商品コード 
  AND ( B.受注数 - B.売上累計数) <>0 
  LEFT JOIN ( 
  SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号 
  FROM T仕入明細ファイル  
WHERE 入荷日 ='" + orderedDate + @"'
 AND オーダー区分 = 'E' 
 AND isnull(発注番号,0) <> 0 
 GROUP BY 発注番号,発注行番号) AS A1 
 INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
 AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番 
 INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード 
 LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード
 INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード
 WHERE C.諸口区分 = 1 

 ) AS L GROUP BY  
 L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行, 
 L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード 
,L.受注番号行,L.売上区分名,L.入荷日 
,L.可能数 ,L.メーカーコード

 UNION ALL  
SELECT 
L.メーカー名 AS メーカー名,
L.メーカーコード as メーカーコード,
L.商名 AS 商名,
L.メーカー品番 AS メーカー品番,
L.棚番 AS 棚番,
L.発注番号 AS 発注番号,
L.発注行番号 AS 発注行番号, 
L.受注番号 AS 受注番号,
L.受注行 AS 受注行,
CONVERT(int,L.Ｅ入荷) AS E入荷,
CONVERT(int,L.Ｍ入荷) AS M入荷, 
CONVERT(int,L.受注残数) AS 受注残数,
L.得意先コード AS 得意先コード,
L.得名 AS 得名,
CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
L.商品コード AS 商品コード,
L.担当者コード AS 担当者コード,
L.担当者名 AS 担当者名,
L.売上区分コード AS 売上区分コード,
L.受注番号行 AS 受注番号行,
L.売上区分名 AS 売上区分名,
CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
,L.可能数
 FROM (
 SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号,
B.受注番号,B.受注行,0 AS Ｅ入荷,A.数量 AS Ｍ入荷, 
( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
 C.諸口区分,B.売上区分コード
,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名 
,A.入荷日
,0 as 可能数
 FROM (
 SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日
 FROM T仕入明細ファイル 
WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'M'
  AND isnull(発注番号,0) <> 0
  AND 数量 >= 0 
  GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A
  INNER JOIN T受注ファイル AS B ON A.商品コード = B.商品コード  and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
  AND ( B.受注数 - B.売上累計数)<>0 
  LEFT JOIN (
  SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号
  FROM T仕入明細ファイル 
 WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'E'
  AND isnull(発注番号,0) <> 0 
  GROUP BY 発注番号,発注行番号) AS A1 
  INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
  AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番 
  INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード
  LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード
  INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード
  WHERE C.諸口区分 <> 1

  ) AS L GROUP BY  
  L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行, 
  L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード 
 ,L.受注番号行, L.売上区分名,L.入荷日 
 ,L.可能数 ,L.メーカーコード

  UNION ALL  
 SELECT 
 L.メーカー名 AS メーカー名,
 L.メーカーコード as メーカーコード,
 L.商名 AS 商名,
 L.メーカー品番 AS メーカー品番,
 L.棚番 AS 棚番,
 L.発注番号 AS 発注番号,
 L.発注行番号 AS 発注行番号, 
 L.受注番号 AS 受注番号,
 L.受注行 AS 受注行,
 CONVERT(int,L.Ｅ入荷) AS E入荷,
 CONVERT(int,L.Ｍ入荷) AS M入荷,
 CONVERT(int,L.受注残数) AS 受注残数,
 L.得意先コード AS 得意先コード,
 L.得名 AS 得名,
 CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
 L.商品コード AS 商品コード,
 L.担当者コード AS 担当者コード,
 L.担当者名 AS 担当者名,
 L.売上区分コード AS 売上区分コード,
 L.受注番号行 AS 受注番号行,
 L.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
 ,L.可能数

 FROM (
 SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号,
B.受注番号,B.受注行, 0 AS Ｅ入荷,A.数量 AS Ｍ入荷,
( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
 C.諸口区分,B.売上区分コード
,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名
,A.入荷日
,0 as 可能数

 FROM (
 SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日
 FROM T仕入明細ファイル 
 WHERE 入荷日 = '" + orderedDate + @"'
  AND ISNULL(オーダー区分,0) = '0'
  AND isnull(発注番号,0) = 0
  GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A 
  INNER JOIN T受注ファイル AS B ON A.発注番号 = B.発注番号  and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
  AND A.商品コード = B.商品コード
  AND ( B.受注数 - B.売上累計数) <>0
  LEFT JOIN (
  SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号
  FROM T仕入明細ファイル 
 WHERE 入荷日 ='" + orderedDate + @"'
 AND オーダー区分 = 'E'
 AND isnull(発注番号,0) <> 0 
 GROUP BY 発注番号,発注行番号) AS A1 
 INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
 AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番
 INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード
 LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード
 INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード
 WHERE C.諸口区分 = 1

  ) AS L GROUP BY  
  L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行, 
  L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード 
 ,L.受注番号行,L.売上区分名,L.入荷日 
 ,L.可能数,L.メーカーコード

  UNION ALL 
 SELECT 
 L.メーカー名 AS メーカー名,
 L.メーカーコード as メーカーコード,
 L.商名 AS 商名,
 L.メーカー品番 AS メーカー品番,
 L.棚番 AS 棚番,
 L.発注番号 AS 発注番号,
 L.発注行番号 AS 発注行番号,
 L.受注番号 AS 受注番号,
 L.受注行 AS 受注行,
 CONVERT(int,L.Ｅ入荷) AS E入荷,
 CONVERT(int,L.Ｍ入荷) AS M入荷,
 CONVERT(int,L.受注残数) AS 受注残数,
 L.得意先コード AS 得意先コード,
 L.得名 AS 得名,
 CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
 L.商品コード AS 商品コード,
 L.担当者コード AS 担当者コード,
 L.担当者名 AS 担当者名,
 L.売上区分コード AS 売上区分コード,
 L.受注番号行 AS 受注番号行,
 L.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
 ,L.可能数
  FROM (
  SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号,
 B.受注番号,B.受注行,0 AS Ｅ入荷,A.数量 AS Ｍ入荷,
 ( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
  C.諸口区分,B.売上区分コード
 ,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
 ,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名 
 ,A.入荷日
 ,0 as 可能数
  FROM (
  SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日 
  FROM T仕入明細ファイル 
 WHERE 入荷日 = '" + orderedDate + @"'
 AND ISNULL(オーダー区分,0) = '0' 
 AND isnull(発注番号,0) = 0
 GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A 
 INNER JOIN T受注ファイル AS B ON A.商品コード = B.商品コード and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
 AND ( B.受注数 - B.売上累計数)<>0 
 LEFT JOIN (
 SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号
 FROM T仕入明細ファイル 
 WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'E'
  AND isnull(発注番号,0) <> 0 
  GROUP BY 発注番号,発注行番号) AS A1 
  INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
  AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番 
  INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード 
  LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード 
  INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード 
  WHERE C.諸口区分 <> 1
  ) AS L GROUP BY 
  L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行,
  L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード
 ,L.受注番号行,L.売上区分名,L.入荷日 
 ,L.可能数,L.メーカーコード
 ) W 
 inner join T商品マスタ as P on W.商品コード= P.商品コード 
 inner join Tドラスタ指示書データ as Y on W.受注番号=Y.受注番号 and W.受注行=Y.受注行
 inner join (SELECT SUM(数量) AS 数量, 商品コード,得意先コード  FROM T仕入明細ファイル	WHERE 入荷日 >='" + orderedDate + @"'
 GROUP BY  商品コード,得意先コード) as R on R.商品コード = W.商品コード
left join T得意先マスタ as T on T.得意先コード=W.得意先コード
" + str + @"  order by W.商品コード,T.与信限度 ) t 
 order by t.商品コード desc ) i  ";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }

        public static int InventoryCheckRowCountold(this ISqlServerConnection connection, string orderedDate, string stffcode)
        {
            string str = " ";
            if (stffcode != "")
                str = " where W.担当者コード = '" + stffcode + "' and W.得意先コード between '0010001' and  '0019999' and Y.受注日='" + orderedDate + @"' and Isnull(P.在庫数,0)<>0 and isnull(Y.受注数,0) <> isnull(Y.総検品数,0) ";
            else
                str = " where  W.得意先コード  between '0010001' and  '0019999' and isnull(Y.受注数,0) <> isnull(Y.総検品数,0) ";
            string strSQL = @"select count(*) as RowQty from (select top 1000 * from 
(SELECT  top 1000 
 W.商品コード AS 商品コード
FROM (
 SELECT E.メーカー名,E.メーカーコード,A.商名,D.メーカー品番,D.棚番,A.発注番号,A.発注行番号,C.受注番号,C.受注行,
 A.数量 AS Ｅ入荷,0 AS Ｍ入荷,
 ( C.受注数 - C.売上累計数) AS 受注残数,C.得意先コード,C.得名,C.受注日,A.商品コード,C.担当者コード,F.担当者名,C.売上区分コード
 ,(RTRIM(C.受注番号) + '-' +RTRIM(C.受注行)) AS 受注番号行
 ,CASE WHEN C.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名
 ,A.入荷日
 ,0 AS 可能数
  FROM (
  SELECT 発注番号, 発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日
  FROM T仕入明細ファイル
	WHERE 入荷日 ='" + orderedDate + @"'

AND オーダー区分 = 'E'
AND isnull(発注番号,0) <> 0
GROUP BY 発注番号, 発注行番号, 商名, 商品コード,メーカーコード,入荷日 ) AS A
INNER JOIN T受注ファイル AS C ON A.発注番号 = C.発注番号 AND A.発注行番号 = C.受注行番号 and C.受注日='" + orderedDate + @"' and C.完了INDEX<>1
AND ( C.受注数 - C.売上累計数) <>0
INNER JOIN T商品マスタ AS D ON A.商品コード = D.商品コード
LEFT JOIN Tメーカーマスタ AS E ON A.メーカーコード = E.メーカーコード
INNER JOIN T担当者マスタ AS F ON C.担当者コード = F.担当者コード

  UNION ALL 
 SELECT 
 L.メーカー名 AS メーカー名,
 L.メーカーコード as メーカーコード,
 L.商名 AS 商名,
 L.メーカー品番 AS メーカー品番,
 L.棚番 AS 棚番,
 L.発注番号 AS 発注番号,
 L.発注行番号 AS 発注行番号,
 L.受注番号 AS 受注番号,
 L.受注行 AS 受注行,
 CONVERT(int,L.Ｅ入荷) AS E入荷,
 CONVERT(int,L.Ｍ入荷) AS M入荷,
 CONVERT(int,L.受注残数) AS 受注残数,
 L.得意先コード AS 得意先コード,
 L.得名 AS 得名,
 CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
 L.商品コード AS 商品コード,
 L.担当者コード AS 担当者コード,
 L.担当者名 AS 担当者名,
 L.売上区分コード AS 売上区分コード,
 L.受注番号行 AS 受注番号行,
 L.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
 ,L.可能数
  FROM (
  SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号, 
 B.受注番号,B.受注行, 0 AS Ｅ入荷,A.数量 AS Ｍ入荷,
 ( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
  C.諸口区分,B.売上区分コード
 ,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
 ,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名
 ,A.入荷日
 ,0 AS 可能数
  FROM (
  SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日 
  FROM T仕入明細ファイル  
WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'M'
  AND isnull(発注番号,0) <> 0
  AND 数量 >= 0
  GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A 
  INNER JOIN T受注ファイル AS B ON A.発注番号 = B.発注番号  and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
  AND A.商品コード = B.商品コード 
  AND ( B.受注数 - B.売上累計数) <>0 
  LEFT JOIN ( 
  SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号 
  FROM T仕入明細ファイル  
WHERE 入荷日 ='" + orderedDate + @"'
 AND オーダー区分 = 'E' 
 AND isnull(発注番号,0) <> 0 
 GROUP BY 発注番号,発注行番号) AS A1 
 INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
 AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番 
 INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード 
 LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード
 INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード
 WHERE C.諸口区分 = 1 

 ) AS L GROUP BY  
 L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行, 
 L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード 
,L.受注番号行,L.売上区分名,L.入荷日 
,L.可能数 ,L.メーカーコード

 UNION ALL  
SELECT 
L.メーカー名 AS メーカー名,
L.メーカーコード as メーカーコード,
L.商名 AS 商名,
L.メーカー品番 AS メーカー品番,
L.棚番 AS 棚番,
L.発注番号 AS 発注番号,
L.発注行番号 AS 発注行番号, 
L.受注番号 AS 受注番号,
L.受注行 AS 受注行,
CONVERT(int,L.Ｅ入荷) AS E入荷,
CONVERT(int,L.Ｍ入荷) AS M入荷, 
CONVERT(int,L.受注残数) AS 受注残数,
L.得意先コード AS 得意先コード,
L.得名 AS 得名,
CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
L.商品コード AS 商品コード,
L.担当者コード AS 担当者コード,
L.担当者名 AS 担当者名,
L.売上区分コード AS 売上区分コード,
L.受注番号行 AS 受注番号行,
L.売上区分名 AS 売上区分名,
CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
,L.可能数
 FROM (
 SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号,
B.受注番号,B.受注行,0 AS Ｅ入荷,A.数量 AS Ｍ入荷, 
( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
 C.諸口区分,B.売上区分コード
,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名 
,A.入荷日
,0 as 可能数
 FROM (
 SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日
 FROM T仕入明細ファイル 
WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'M'
  AND isnull(発注番号,0) <> 0
  AND 数量 >= 0 
  GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A
  INNER JOIN T受注ファイル AS B ON A.商品コード = B.商品コード  and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
  AND ( B.受注数 - B.売上累計数)<>0 
  LEFT JOIN (
  SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号
  FROM T仕入明細ファイル 
 WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'E'
  AND isnull(発注番号,0) <> 0 
  GROUP BY 発注番号,発注行番号) AS A1 
  INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
  AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番 
  INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード
  LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード
  INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード
  WHERE C.諸口区分 <> 1

  ) AS L GROUP BY  
  L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行, 
  L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード 
 ,L.受注番号行, L.売上区分名,L.入荷日 
 ,L.可能数 ,L.メーカーコード

  UNION ALL  
 SELECT 
 L.メーカー名 AS メーカー名,
 L.メーカーコード as メーカーコード,
 L.商名 AS 商名,
 L.メーカー品番 AS メーカー品番,
 L.棚番 AS 棚番,
 L.発注番号 AS 発注番号,
 L.発注行番号 AS 発注行番号, 
 L.受注番号 AS 受注番号,
 L.受注行 AS 受注行,
 CONVERT(int,L.Ｅ入荷) AS E入荷,
 CONVERT(int,L.Ｍ入荷) AS M入荷,
 CONVERT(int,L.受注残数) AS 受注残数,
 L.得意先コード AS 得意先コード,
 L.得名 AS 得名,
 CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
 L.商品コード AS 商品コード,
 L.担当者コード AS 担当者コード,
 L.担当者名 AS 担当者名,
 L.売上区分コード AS 売上区分コード,
 L.受注番号行 AS 受注番号行,
 L.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
 ,L.可能数

 FROM (
 SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号,
B.受注番号,B.受注行, 0 AS Ｅ入荷,A.数量 AS Ｍ入荷,
( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
 C.諸口区分,B.売上区分コード
,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名
,A.入荷日
,0 as 可能数

 FROM (
 SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日
 FROM T仕入明細ファイル 
 WHERE 入荷日 = '" + orderedDate + @"'
  AND ISNULL(オーダー区分,0) = '0'
  AND isnull(発注番号,0) = 0
  GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A 
  INNER JOIN T受注ファイル AS B ON A.発注番号 = B.発注番号  and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
  AND A.商品コード = B.商品コード
  AND ( B.受注数 - B.売上累計数) <>0
  LEFT JOIN (
  SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号
  FROM T仕入明細ファイル 
 WHERE 入荷日 ='" + orderedDate + @"'
 AND オーダー区分 = 'E'
 AND isnull(発注番号,0) <> 0 
 GROUP BY 発注番号,発注行番号) AS A1 
 INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
 AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番
 INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード
 LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード
 INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード
 WHERE C.諸口区分 = 1

  ) AS L GROUP BY  
  L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行, 
  L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード 
 ,L.受注番号行,L.売上区分名,L.入荷日 
 ,L.可能数,L.メーカーコード

  UNION ALL 
 SELECT 
 L.メーカー名 AS メーカー名,
 L.メーカーコード as メーカーコード,
 L.商名 AS 商名,
 L.メーカー品番 AS メーカー品番,
 L.棚番 AS 棚番,
 L.発注番号 AS 発注番号,
 L.発注行番号 AS 発注行番号,
 L.受注番号 AS 受注番号,
 L.受注行 AS 受注行,
 CONVERT(int,L.Ｅ入荷) AS E入荷,
 CONVERT(int,L.Ｍ入荷) AS M入荷,
 CONVERT(int,L.受注残数) AS 受注残数,
 L.得意先コード AS 得意先コード,
 L.得名 AS 得名,
 CONVERT(NVARCHAR, L.受注日, 11) AS 受注日,
 L.商品コード AS 商品コード,
 L.担当者コード AS 担当者コード,
 L.担当者名 AS 担当者名,
 L.売上区分コード AS 売上区分コード,
 L.受注番号行 AS 受注番号行,
 L.売上区分名 AS 売上区分名,
 CONVERT(NVARCHAR, L.入荷日, 11) AS 入荷日
 ,L.可能数
  FROM (
  SELECT D.メーカー名,D.メーカーコード,A.商名,C.メーカー品番,C.棚番,A.発注番号,B.受注行 AS 発注行番号,
 B.受注番号,B.受注行,0 AS Ｅ入荷,A.数量 AS Ｍ入荷,
 ( B.受注数 - B.売上累計数) AS 受注残数,B.得意先コード,B.得名,B.受注日,A.商品コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN B.担当者コード ELSE '999' END AS 担当者コード,
 CASE WHEN (A.数量 - (B.受注数 - B.売上累計数))>=0 THEN E.担当者名 ELSE ' ' END AS 担当者名,
  C.諸口区分,B.売上区分コード
 ,(RTRIM(B.受注番号) + '-' +RTRIM(B.受注行)) AS 受注番号行
 ,CASE WHEN B.売上区分コード = 4 THEN '直' ELSE '' END AS 売上区分名 
 ,A.入荷日
 ,0 as 可能数
  FROM (
  SELECT 発注番号,発注行番号,SUM(数量) AS 数量, 商名, 商品コード,メーカーコード,入荷日 
  FROM T仕入明細ファイル 
 WHERE 入荷日 = '" + orderedDate + @"'
 AND ISNULL(オーダー区分,0) = '0' 
 AND isnull(発注番号,0) = 0
 GROUP BY 発注番号,発注行番号,商名,商品コード,メーカーコード,入荷日) AS A 
 INNER JOIN T受注ファイル AS B ON A.商品コード = B.商品コード and B.受注日='" + orderedDate + @"' and B.完了INDEX<>1
 AND ( B.受注数 - B.売上累計数)<>0 
 LEFT JOIN (
 SELECT 受注連番 FROM ( SELECT 発注番号,発注行番号
 FROM T仕入明細ファイル 
 WHERE 入荷日 ='" + orderedDate + @"'
  AND オーダー区分 = 'E'
  AND isnull(発注番号,0) <> 0 
  GROUP BY 発注番号,発注行番号) AS A1 
  INNER JOIN T受注ファイル AS A2 ON A1.発注番号 = A2.発注番号  and A2.受注日='" + orderedDate + @"' and A2.完了INDEX<>1
  AND A1.発注行番号 = A2.受注行番号  ) AS K ON B.受注連番  <> K.受注連番 
  INNER JOIN T商品マスタ AS C ON A.商品コード = C.商品コード 
  LEFT JOIN Tメーカーマスタ AS D ON A.メーカーコード = D.メーカーコード 
  INNER JOIN T担当者マスタ AS E ON B.担当者コード = E.担当者コード 
  WHERE C.諸口区分 <> 1
  ) AS L GROUP BY 
  L.メーカー名,L.商名,L.メーカー品番,L.棚番,L.発注番号,L.発注行番号,L.受注番号,L.受注行,
  L.E入荷, L.M入荷,L.受注残数,L.得意先コード,L.得名,L.受注日,L.商品コード,L.担当者コード,L.担当者名,L.売上区分コード
 ,L.受注番号行,L.売上区分名,L.入荷日 
 ,L.可能数,L.メーカーコード
 ) W 
 inner join T商品マスタ as P on W.商品コード= P.商品コード 
 inner join Tドラスタ指示書データ as Y on W.受注番号=Y.受注番号 and W.受注行=Y.受注行
 inner join (SELECT SUM(数量) AS 数量, 商品コード,得意先コード  FROM T仕入明細ファイル	WHERE 入荷日 >='" + orderedDate + @"'
 GROUP BY  商品コード,得意先コード) as R on R.商品コード = W.商品コード
left join T得意先マスタ as T on T.得意先コード=W.得意先コード
" + str + @"  order by W.商品コード,T.与信限度 ) t 
 order by t.商品コード desc ) i  ";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return (int)rows[0]["RowQty"];
                else
                    return 0;
            }
        }

        public static DataRow InventoryCheckGetRow(this ISqlServerConnection connection, string orderedDate, int index, string stffcode)
        {
            string str = " ";
            if (stffcode != "")
                str = " where T.担当者コード = '" + stffcode + "' and T.得意先コード between '0010001' and  '0019999' and T.受注日='" + orderedDate + @"' and Isnull(A.在庫数,0)<>0 and isnull(T.受注数,0) <> isnull(T.総検品数,0) ";
            else
                str = " where T.得意先コード  between '0010001' and  '0019999' and isnull(T.受注数,0) <> isnull(T.総検品数,0) and T.受注日='" + orderedDate + @"' ";
            string strSQL = @"select top 1 * from ( select top " + index + @"
                            ROW_NUMBER() OVER(ORDER BY T.商品コード) AS RowNo, T.メーカー名,T.メーカーコード,T.商名,T.メーカー品番,T.棚番,T.発注番号,--T.発注行番号,
						T.受注番号,T.受注行,T.受注残数,T.得意先コード,T.得名,CONVERT(NVARCHAR, T.受注日, 11) AS 受注日,T.商品コード,T.担当者コード,'' as 担当者名,T.売上区分コード,
						T.受注行 as 受注番号行,'' as 売上区分名,'' AS 入荷日,
						B.略名,A.バーコード,T.連番,
						(isnull(T.受注数,0) - isnull(T.総検品数,0)) as 受注数,0 as 数量,
                            A.現在在庫数,(A.在庫数-T.受注数) as 可能数,A.発注残数 as 発残 
                            ,isnull(T.受注数,0) as numorder, 0 as 仕入数 from Tドラスタ指示書データ as T
                            inner join T商品マスタ as A on T.商品コード = A.商品コード 
                            left join T得意先マスタ as B on T.得意先コード=B.得意先コード " + str + @"
                            order by T.連番 ) t
                            order by T.連番 desc ";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }

        public static int InventoryCheckRowCount(this ISqlServerConnection connection, string orderedDate, string stffcode)
        {
            string str = " ";
            if (stffcode != "")
                str = " where T.担当者コード = '" + stffcode + "' and T.得意先コード between '0010001' and  '0019999' and T.受注日='" + orderedDate + @"' and Isnull(A.在庫数,0)<>0 and isnull(T.受注数,0) <> isnull(T.総検品数,0) ";
            else
                str = " where T.得意先コード  between '0010001' and  '0019999' and isnull(T.受注数,0) <> isnull(T.総検品数,0) ";
            string strSQL = @"select count(*) as RowQty from Tドラスタ指示書データ as T
                            inner join T商品マスタ as A on T.商品コード = A.商品コード 
                            left join T得意先マスタ as B on T.得意先コード=B.得意先コード " + str;
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return (int)rows[0]["RowQty"];
                else
                    return 0;
            }
        }
        public static DataRow InventoryCheckGetData(this ISqlServerConnection connection, string orderDate, string dcCode)
        {
            string strSQL = @"select sum(受注数-売上累計数) as Val from T受注ファイル  where 商品コード='" + dcCode + @"' and 受注日 < '" + orderDate + @"' and 完了INDEX<>1 and 発注番号 is not null
                                group by 商品コード";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }

        public static DataRow InventoryCheckGetInvRow(this ISqlServerConnection connection, string orderDate, int index)
        {
            string strSQL = @"select top 1 * from ( select top " + index + @" T.受注日,B.略名,A.バーコード,T.得意先コード,T.商品コード,T.連番,T.棚番,T.メーカーコード,T.メーカー品番,T.商名,T.受注番号,T.受注行,T.担当者コード,
                            isnull(T.受注数,0) as 受注数,A.現在在庫数,(A.在庫数-T.受注数) as 可能数,A.発注残数 as 発残 from Tドラスタ指示書データ as T
                            inner join T商品マスタ as A on T.商品コード = A.商品コード 
                            left join T得意先マスタ as B on T.得意先コード=B.得意先コード
                            where T.受注数 <> T.総検品数 and T.担当者コード='055' and  T.受注日 = '" + orderDate + @"'  and A.在庫数 >0 --and A.現在在庫数 > 0  
                            order by T.連番 ) t
                            order by T.連番 desc";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }
        public static bool InventoryCheckInsert(this ISqlServerConnection connection, InventoryCheckSaveItem model)
        {
            var sql = new SqlBuilder();
            sql.Append("INSERT INTO[dbo].[T売上検品データ] ");
            sql.Append("([オペレータコード],[受注番号],[受注行番号],[バーコード],[検品数],[処理時間],[得意先コード],[担当者コード],[更新区分]) ");
            sql.Append("VALUES('" + OPcode + "'," + model.OrderNum + "," + model.OrderLine + ",'" + model.JANCode + "'," + model.NumberOfShipment + ",GETDATE(),'" + model.CustomerCode + "','" + model.StaffCode + "'," + 1 + ")");
            try
            {
                connection.ExecuteNonQuery(sql.ToString());
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public static bool InventoryCheckUpdate(this ISqlServerConnection connection, InventoryCheckSaveItem model, string dcCode)
        {
            var sql = new SqlBuilder();
            sql.Append("UPDATE Tドラスタ指示書データ ");
            sql.Append("SET 総検品数=" + model.NumberOfShipment + " ");
            sql.Append("WHERE 受注番号=" + model.OrderNum + " and 受注行=" + model.OrderLine + " and 商品コード=" + dcCode + " and 得意先コード=" + model.CustomerCode + " ");
            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
    }
}
