using GoDaMobile.Pages;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Data.Sql.Server
{
    public static class DriversStand
    {
        public static string wherecondi = "";
        public static string opcode = GlobalSettings.Instance.Operator.Code;
        public static string alertmsg = "";
        public static DataRow QueryDriversStandTopRow(this ISqlServerConnection connection, string orderedDate)
        {
            var sql = new SqlBuilder();

            sql.Append("SELECT TOP 1 ");
            sql.Append(" Tドラスタ指示書データ.受注連番, Tドラスタ指示書データ.連番, Tドラスタ指示書データ.受注番号, Tドラスタ指示書データ.受注行, Tドラスタ指示書データ.受注日, ");
            sql.Append(" Tドラスタ指示書データ.売上日, Tドラスタ指示書データ.得意先コード, Tドラスタ指示書データ.棚番, CASE WHEN Tドラスタ指示書データ.ＥＯＳ区分 IS NULL ");
            sql.Append(" THEN 'EOS外' ELSE 'EOS' END AS statEOS, Tドラスタ指示書データ.ＪＡＮコード, Tドラスタ指示書データ.商品コード, Tドラスタ指示書データ.メーカーコード, ");
            sql.Append(" Tドラスタ指示書データ.メーカー品番, Tドラスタ指示書データ.商名, Tドラスタ指示書データ.在庫数, Tドラスタ指示書データ.受注数, ");
            sql.Append(" Tドラスタ指示書データ.担当者コード, Tドラスタ指示書データ.総検品数, Tドラスタ指示書データ.チェック, T商品マスタ.発注残数  AS OrderedResting, ");
            sql.Append(" T商品マスタ.発注残数 AS LatestOrderedQty, T商品マスタ.現在在庫数 AS StoredQtyRightNow, Tドラスタ指示書データ.エラーフラグ ,T受注ファイル.回答名");
            sql.Append(" FROM T商品マスタ RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード LEFT OUTER JOIN ");
            sql.Append(" Tドラスタ受注ファイル ON Tドラスタ指示書データ.受注連番 = Tドラスタ受注ファイル.受注連番 ");
            sql.Append(" left outer join  T受注ファイル on Tドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and Tドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号");
            sql.Append(" WHERE isnull(Tドラスタ指示書データ.総検品数,0) != isnull(Tドラスタ指示書データ.受注数,0) and (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + orderedDate + " 00:00:00', 102)) AND (Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + orderedDate + " 23:59:59.999', 102)) ");
            // sql.Append(" and Tドラスタ指示書データ.チェック<>1");
            sql.Append(" ORDER BY Tドラスタ指示書データ.総検品数, Tドラスタ指示書データ.連番 ");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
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

        public static int QueryDriversStandRowQty(this ISqlServerConnection connection, string orderedDate)
        {
            var sql = new SqlBuilder();

            sql.Append("SELECT ");
            sql.Append(" COUNT(*) as count");
            sql.Append(" FROM Tドラスタ指示書データ ");
            sql.Append(" WHERE(受注日 >= CONVERT(DATETIME, '" + orderedDate + " 00:00:00', 102)) AND (受注日 <= CONVERT(DATETIME, '" + orderedDate + " 23:59:59.999', 102)) ");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return (int)rows[0]["count"];
                else
                    return 0;
            }
        }

        public static string QueryDriversStandSecondLocationNumber(this ISqlServerConnection connection, string orderedDate)
        {
            var sql = new SqlBuilder();

            sql.Append("SELECT TOP 1 *");
            sql.Append(" FROM (SELECT TOP 2 受注連番, 棚番, 総検品数, 連番");
            sql.Append(" FROM Tドラスタ指示書データ ");
            sql.Append(" WHERE(受注日 >= CONVERT(DATETIME, '" + orderedDate + " 00:00:00', 102)) AND (受注日 <= CONVERT(DATETIME, '" + orderedDate + " 23:59:59.999', 102)) ");
            sql.Append(" ORDER BY 総検品数, 連番) t ");
            sql.Append(" ORDER BY t.総検品数 DESC, t.連番 DESC ");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return (string)rows[0]["棚番"];
                else
                    return null;
            }
        }

        public static DataRow QueryDriversStand(this ISqlServerConnection connection, WhereConditions conditions, int index, string condi)
        {
            index = index == 0 ? index + 1 : index;
            string str = "";
            var sql = new SqlBuilder();
            var conditionWhere = "";
            conditions.AnswerName = index.ToString(); // For first index 
            sql.Append(@" select top 1 * from 
                        (select top " + index.ToString() + @" TempTドラスタ指示書データ.ＥＯＳ区分 AS statEOS, * from TempTドラスタ指示書データ ");
            conditionWhere = BuildConditionWhere1(conditions, condi);
            sql.Append(conditionWhere);
            if (condi == "Day2Red") // 20201111
            {
                sql.Append("   ORDER BY 可能数 desc  ) t");
                sql.Append("   ORDER BY t.可能数 ");
            }
            else
            {
                sql.Append("  ORDER BY Convert(Int,TempTドラスタ指示書データ.連番)) t"); // 20200612  convert 20210118 
                sql.Append("  ORDER BY t.連番 Desc"); //updated by TTW 20200505
            }

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("TempTドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            if (condi == "Day2Red")
            {
                str = " and Tドラスタ指示書データ.完了フラグ != 1";
            }
            conditions.JAN = (conditions.JAN == null || conditions.JAN == "") ? null : conditions.JAN;
            if (conditions.JAN != null && conditions.CustomerCode != null && conditions.OrderedDate != null) // 2020113 TTW
            {
                strSQL = @"SELECT 
            Tドラスタ指示書データ.受注連番, Tドラスタ指示書データ.連番, Tドラスタ指示書データ.受注番号, Tドラスタ指示書データ.受注行, Tドラスタ指示書データ.受注日, 
            Tドラスタ指示書データ.売上日, Tドラスタ指示書データ.得意先コード, Tドラスタ指示書データ.棚番, CASE WHEN Tドラスタ指示書データ.ＥＯＳ区分 IS NULL 
            THEN 'EOS外' ELSE 'EOS' END AS statEOS, T商品マスタ.バーコード as ＪＡＮコード, Tドラスタ指示書データ.商品コード, Tドラスタ指示書データ.メーカーコード, 
            Tドラスタ指示書データ.メーカー品番, Tドラスタ指示書データ.商名, Tドラスタ指示書データ.在庫数, Tドラスタ指示書データ.受注数, 
            Tドラスタ指示書データ.担当者コード, Tドラスタ指示書データ.総検品数, Tドラスタ指示書データ.チェック, T商品マスタ.発注残数  AS OrderedResting, 
            Tドラスタ指示書データ.発注残数 as LatestOrderedQty,
            Tドラスタ指示書データ.在庫数 AS CurrentWareHouse,
            T商品マスタ.現在在庫数 AS StoredQtyRightNow, 
            (isnull(Tドラスタ指示書データ.在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as CalculatedQty,
            Tドラスタ指示書データ.エラーフラグ ,T受注ファイル.回答名,1 as RowNo,Tドラスタ指示書データ.完了フラグ,
            (isnull(T商品マスタ.現在在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as 可能数,
            isNull(Tドラスタ指示書データ.処理番号,0) as 処理番号, convert(varchar,Tドラスタ指示書データ.ＪＡＮコード) as JAN
            FROM T商品マスタ 
			RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード 
			LEFT OUTER JOIN Tドラスタ受注ファイル ON Tドラスタ指示書データ.受注連番 = Tドラスタ受注ファイル.受注連番 
            LEFT OUTER JOIN  T受注ファイル on Tドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and Tドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号
                where Tドラスタ指示書データ.得意先コード = '" + conditions.CustomerCode + @"' and
                        ((Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + @"', 102))
                         AND(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + @"', 102)))
                         and T商品マスタ.バーコード like '" + conditions.JAN + "%' " + str;
            }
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

        public static DataRow QueryDriversStand1(this ISqlServerConnection connection, WhereConditions conditions, int index, string condi)
        {
            index = index == 0 ? index + 1 : index;
            string str = "";
            var sql = new SqlBuilder();
            conditions.AnswerName = index.ToString(); // For first index //if (index == 1)
            wherecondi = BuildConditionWhere1(conditions, condi);
            sql.Append(@" select top 1 * from 
                        (select top " + index.ToString() + @"  CASE WHEN TempTドラスタ指示書データ.ＥＯＳ区分 IS NULL 
                        THEN 'EOS外' ELSE 'EOS' END AS statEOS,(isnull(TempTドラスタ指示書データ.在庫数,0) - isnull(TempTドラスタ指示書データ.受注数,0)) as Ant, * from TempTドラスタ指示書データ ");
            sql.Append(wherecondi);
            sql.Append(@"ORDER BY Convert(Int,TempTドラスタ指示書データ.連番)) t1
                        order by t1.連番 Desc");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();

            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("TempTドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            if (condi == "Day2Red")
            {
                str = " and Tドラスタ指示書データ.完了フラグ != 1";
            }
            conditions.JAN = (conditions.JAN == null || conditions.JAN == "") ? null : conditions.JAN;
            if (conditions.JAN != null && conditions.CustomerCode != null && conditions.OrderedDate != null) // 2020113 TTW
            {
                strSQL = @"SELECT 
            Tドラスタ指示書データ.受注連番, Tドラスタ指示書データ.連番, Tドラスタ指示書データ.受注番号, Tドラスタ指示書データ.受注行, Tドラスタ指示書データ.受注日, 
            Tドラスタ指示書データ.売上日, Tドラスタ指示書データ.得意先コード, Tドラスタ指示書データ.棚番, CASE WHEN Tドラスタ指示書データ.ＥＯＳ区分 IS NULL 
            THEN 'EOS外' ELSE 'EOS' END AS statEOS, T商品マスタ.バーコード as ＪＡＮコード, Tドラスタ指示書データ.商品コード, Tドラスタ指示書データ.メーカーコード, 
            Tドラスタ指示書データ.メーカー品番, Tドラスタ指示書データ.商名, Tドラスタ指示書データ.在庫数, Tドラスタ指示書データ.受注数, 
            Tドラスタ指示書データ.担当者コード, Tドラスタ指示書データ.総検品数, Tドラスタ指示書データ.チェック, T商品マスタ.発注残数  AS OrderedResting, 
            Tドラスタ指示書データ.発注残数 as LatestOrderedQty, 
            Tドラスタ指示書データ.在庫数 AS CurrentWareHouse,
            T商品マスタ.現在在庫数 AS StoredQtyRightNow, 
            (isnull(Tドラスタ指示書データ.在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as CalculatedQty,
            Tドラスタ指示書データ.エラーフラグ ,T受注ファイル.回答名,1 as RowNo,Tドラスタ指示書データ.完了フラグ,
           (isnull(T商品マスタ.現在在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as 可能数,
           isNull(Tドラスタ指示書データ.処理番号,0) as 処理番号
            FROM T商品マスタ 
			RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード 
			LEFT OUTER JOIN Tドラスタ受注ファイル ON Tドラスタ指示書データ.受注連番 = Tドラスタ受注ファイル.受注連番 
            LEFT OUTER JOIN  T受注ファイル on Tドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and Tドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号
                where Tドラスタ指示書データ.得意先コード = '" + conditions.CustomerCode + @"' and
                        ((Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + @"', 102))
                         AND(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + @"', 102)))
                         and T商品マスタ.バーコード like '" + conditions.JAN + "%' " + str;
            }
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

        public static DataRow GetNextQuery(this ISqlServerConnection connection, WhereConditions conditions, int index, string condi)
        {
            index = index == 0 ? index + 1 : index;
            var sql = new SqlBuilder();
            conditions.AnswerName = index.ToString(); // For first index //if (index == 1)
            wherecondi = BuildConditionWhere1(conditions, condi);
            sql.Append(@" select top 1 * from 
                        (select top " + index.ToString() + @"  CASE WHEN TempTドラスタ指示書データ.ＥＯＳ区分 IS NULL 
                        THEN 'EOS外' ELSE 'EOS' END AS statEOS, * from TempTドラスタ指示書データ ");
            sql.Append(wherecondi);
            if (condi == "Day2Next")
            {
                sql.Append("  ORDER BY 可能数 desc)t1");
                sql.Append(" order by t1.可能数 ");
            }
            else
            {
                sql.Append(@" ORDER BY Convert(Int,TempTドラスタ指示書データ.連番)) t1");
                sql.Append("  order by t1.連番 Desc");
            }
            //sql.Append(@" ORDER BY TempTドラスタ指示書データ.連番) t1
            //            order by t1.連番 Desc");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();

            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("TempTドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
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

        public static DataTable GetAllDriversStand(this ISqlServerConnection connection, WhereConditions conditions, int index, string condi)
        {
            var sql = new SqlBuilder();
            var conditionWhere = "";
            sql.Append("SELECT ");
            sql.Append(" ROW_NUMBER() OVER(ORDER BY Tドラスタ指示書データ.連番 ASC) AS RowNo,");
            sql.Append(" T受注ファイル.回答名,Tドラスタ指示書データ.受注連番, Tドラスタ指示書データ.連番, Tドラスタ指示書データ.受注番号, Tドラスタ指示書データ.受注行, Tドラスタ指示書データ.受注日, ");
            sql.Append(" Tドラスタ指示書データ.売上日, Tドラスタ指示書データ.得意先コード, Tドラスタ指示書データ.棚番, CASE WHEN Tドラスタ指示書データ.ＥＯＳ区分 IS NULL ");
            sql.Append(" THEN 'EOS外' ELSE 'EOS' END AS statEOS, T商品マスタ.バーコード, Tドラスタ指示書データ.商品コード, Tドラスタ指示書データ.メーカーコード, ");
            sql.Append(" Tドラスタ指示書データ.メーカー品番, Tドラスタ指示書データ.商名, Tドラスタ指示書データ.在庫数, Tドラスタ指示書データ.受注数, ");
            sql.Append(" Tドラスタ指示書データ.担当者コード, Tドラスタ指示書データ.総検品数, Tドラスタ指示書データ.チェック, T商品マスタ.発注残数  AS OrderedResting, ");
            sql.Append(" Tドラスタ指示書データ.発注残数 as LatestOrderedQty, Tドラスタ指示書データ.在庫数 AS StoredQtyRightNow,Tドラスタ指示書データ.エラーフラグ");
            sql.Append(" ,(isnull(Tドラスタ指示書データ.在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as CalculatedQty");
            sql.Append(" FROM T商品マスタ RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード LEFT OUTER JOIN ");
            sql.Append(" Tドラスタ受注ファイル ON Tドラスタ指示書データ.受注連番 = Tドラスタ受注ファイル.受注連番 ");
            sql.Append(" left outer join  T受注ファイル on Tドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and Tドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号");
            conditions.AnswerName = index.ToString(); // For first index 
            conditionWhere = BuildConditionWhere(conditions, condi);
            // 条件文字列の追加
            if (conditionWhere != "")
                sql.Append(conditionWhere);
            sql.Append("  ORDER BY Tドラスタ指示書データ.連番 DESC"); // 20200612            
#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();

            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                if (dt.Rows.Count > 0)
                {
                    return dt;
                }
                else
                    return null;
            }
        }

        public static int QueryDriversStandRowQty(this ISqlServerConnection connection, WhereConditions conditions)
        {
            var sql = new SqlBuilder();
            sql.Append(" select COUNT(*) as count from TempTドラスタ指示書データ where OP='" + opcode + "'"); // 20200821

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                int row = dt.Rows.Count != 0 ? (int)dt.Rows[0]["count"] : 0;
                return row;
            }
        }

        public static int TotalRow(this ISqlServerConnection connection, string orderdate, string CDcode, Color day2color) // 20201104_2 20201109
        {
            var sql = new SqlBuilder();
            string str = " and TempTドラスタ指示書データ.チェック<> 1 ";
            if (day2color == Color.Red)
                str = " and TempTドラスタ指示書データ.完了フラグ<> 1 ";
            sql.Append(" select COUNT(*) as count from TempTドラスタ指示書データ where OP='" + opcode + "' and 受注日='" + orderdate + "' and 得意先コード='" + CDcode + "' and isnull(受注数,0)<>isnull(総検品数,0) " + str);

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                int row = dt.Rows.Count != 0 ? (int)dt.Rows[0]["count"] : 0;
                return row;
            }
        }

        public static DataRow QueryDriversStandNextLocationNumber(this ISqlServerConnection connection, WhereConditions conditions, int nextIndex, Color day2color)// 20201103 added 商名 and changed DataRow  20201104
        {
            var sql = new SqlBuilder();
            sql.Append("SELECT TOP 1 * ");
            sql.Append("FROM (SELECT TOP " + nextIndex.ToString() + " TempTドラスタ指示書データ.受注連番, TempTドラスタ指示書データ.棚番,TempTドラスタ指示書データ.商名 ,連番,TempTドラスタ指示書データ.チェック,TempTドラスタ指示書データ.完了フラグ,TempTドラスタ指示書データ.受注数,isnull(総検品数,0) as 総検品数,TempTドラスタ指示書データ.可能数 ");
            sql.Append("FROM TempTドラスタ指示書データ left join T受注ファイル on TempTドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and TempTドラスタ指示書データ.受注行 = T受注ファイル.受注行番号");

            var conditionWhere = BuildConditionWhere1(conditions, "");

            // 条件文字列の追加
            if (conditionWhere != "")
                sql.Append(conditionWhere);
            if (day2color == Color.Red) // 20201112
            {
                sql.Append("  ORDER BY 可能数 desc) t  ");
                sql.Append("  ORDER BY t.可能数 ");
            }
            else
            {
                sql.Append(" ORDER BY Convert(Int,連番)) t ");
                sql.Append(" ORDER BY t.連番 DESC ");
            }

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }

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

        private static string BuildConditionWhere(WhereConditions conditions, string condi)
        {
            string conditionWhere = "";
            string getcondition = "";
            if (conditions.OrderedDate != null && conditions.OrderedDate != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                    getcondition = " WHERE (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                }
                else
                {
                    conditionWhere += " AND (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                }
            }
            if (conditions.CustomerCode != null && conditions.CustomerCode != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                }
                else
                {
                    conditionWhere += " AND (Tドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                    getcondition += " AND (Tドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                }
            }
            /// (棚番 LIKE 'N3ｷ') AND
            if (conditions.LocationNumber != null && conditions.LocationNumber != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.棚番 LIKE '" + conditions.LocationNumber + "%')";
                }
                else
                {
                    getcondition += " AND (Tドラスタ指示書データ.棚番 LIKE '" + conditions.LocationNumber + "%')";
                }
            }
            /// (ＪＡＮコード = 2309547213750) AND
            if (conditions.JAN != null && conditions.JAN != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.ＪＡＮコード LIKE '" + conditions.JAN + "%')"; // upeaded by nyisoe 3/3/2020
                }
                else
                {
                    getcondition += " AND (Tドラスタ指示書データ.ＪＡＮコード LIKE'" + conditions.JAN + "%')";
                }
            }

            //Updated by nyisoe 3/3/2020
            if (conditions.MakerCode != null && conditions.MakerCode != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.メーカーコード LIKE'" + conditions.MakerCode + "%')";
                }
                else
                {
                    getcondition += " AND (Tドラスタ指示書データ.メーカーコード LIKE '" + conditions.MakerCode + "%')";
                }
            }
            //End
            /// (商品コード = '6364900') AND
            if (conditions.ProductCode != null && conditions.ProductCode != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.商品コード LIKE '" + conditions.ProductCode + "%')"; // updated by TTW 20200224
                }
                else
                {
                    getcondition += " AND (Tドラスタ指示書データ.商品コード LIKE '" + conditions.ProductCode + "%') ";
                }
            }
            /// (メーカー品番 LIKE cast(906 as varchar(20)) + '%') AND
            if (conditions.GenuineCode != null && conditions.GenuineCode != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.メーカー品番 LIKE '" + conditions.GenuineCode + "%')";
                }
                else
                {
                    getcondition += " AND (Tドラスタ指示書データ.メーカー品番 LIKE '" + conditions.GenuineCode + "%') ";
                }
            }
            /// (商名 LIKE 'FX ｽﾃｯｶｰｷｯﾄ 4D Monster Energy')
            if (conditions.ProductName != null && conditions.ProductName != "")
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.商名 LIKE '" + conditions.ProductName + "%')";
                }
                else
                {
                    conditionWhere += " AND (Tドラスタ指示書データ.商名 LIKE '" + conditions.ProductName + "%')";
                }
            }
            if (conditions.DisplayNoCode != null && conditions.DisplayNoCode != "" && conditions.AnswerName == "1") // 20200428 TTW
            {
                if (conditionWhere == "")
                {
                    conditionWhere = " WHERE (Tドラスタ指示書データ.連番 = '" + conditions.DisplayNoCode + "')";
                }
                else
                {
                    conditionWhere += " AND (Tドラスタ指示書データ.連番 = '" + conditions.DisplayNoCode + "')";
                }
            }
            if (condi == "") // 20200616 TTW
            {
                conditionWhere += " and isnull(Tドラスタ指示書データ.受注数,0)  != isnull(Tドラスタ指示書データ.総検品数,0)  "; // 20200729
            }
            if (getcondition != "")
            {
                conditionWhere += @" and T受注ファイル.完了フラグ != 1 and Tドラスタ指示書データ.連番>= (select min(cast(連番 as Int)) as 連番  from Tドラスタ指示書データ " + getcondition.ToString() + ")"; // 20200615  
            }
            return conditionWhere;
        }

        private static string BuildConditionWhere1(WhereConditions conditions, string condi)
        {
            string conditionWhere = "";
            string getcondition = "";
            var opcode = GlobalSettings.Instance.Operator.Code;
            if (condi == "Next" || condi == "Do") // 20201028_1
            {
                if (conditions.OrderedDate != null && conditions.OrderedDate != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE TempTドラスタ指示書データ.OP='" + opcode + "' and (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                        getcondition = " WHERE TempTドラスタ指示書データ.OP='" + opcode + "' and (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                    }
                    else
                    {
                        conditionWhere += " AND TempTドラスタ指示書データ.OP='" + opcode + "' and (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                    }
                }

                if (conditions.CustomerCode != null && conditions.CustomerCode != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                    }
                    else
                    {
                        conditionWhere += " AND (TempTドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                        getcondition += " AND (TempTドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                    }
                }
                //if (condi == "Next")//チェック 20201026  20201103
                //{
                //    conditionWhere += " and isnull(TempTドラスタ指示書データ.チェック,0) <> 1 ";
                //    getcondition += " and isnull(TempTドラスタ指示書データ.チェック,0) <> 1 ";
                // }
            }

            else
            {
                if (conditions.OrderedDate != null && conditions.OrderedDate != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE TempTドラスタ指示書データ.OP='" + opcode + "' and (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                        getcondition = " WHERE TempTドラスタ指示書データ.OP='" + opcode + "' and (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                    }
                    else
                    {
                        conditionWhere += " AND TempTドラスタ指示書データ.OP='" + opcode + "' and (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))";
                    }
                }
                if (condi == "1") // 20201007 
                {
                    conditionWhere += " and isnull(TempTドラスタ指示書データ.総検品数,0) != isnull(TempTドラスタ指示書データ.受注数,0) ";
                    conditionWhere += " and isnull(TempTドラスタ指示書データ.チェック,0) <> 1 "; // 20201026 
                }
                if (condi == "Day2Red")//20201106
                {
                    conditionWhere += " and isnull(TempTドラスタ指示書データ.総検品数,0) != isnull(TempTドラスタ指示書データ.受注数,0) ";
                    conditionWhere += " and isnull(TempTドラスタ指示書データ.完了フラグ,0) <> 1 ";
                }

                if (conditions.CustomerCode != null && conditions.CustomerCode != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                    }
                    else
                    {
                        conditionWhere += " AND (TempTドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                        getcondition += " AND (TempTドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + ")";
                    }
                }
                /// (棚番 LIKE 'N3ｷ') AND
                if (conditions.LocationNumber != null && conditions.LocationNumber != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.棚番 LIKE '" + conditions.LocationNumber + "%')";
                    }
                    else
                    {
                        getcondition += " AND (TempTドラスタ指示書データ.棚番 LIKE '" + conditions.LocationNumber + "%')";
                    }
                }
                /// (ＪＡＮコード = 2309547213750) AND
                if (conditions.JAN != null && conditions.JAN != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.ＪＡＮコード LIKE '" + conditions.JAN + "%')"; // upeaded by nyisoe 3/3/2020
                    }
                    else
                    {
                        getcondition += " AND (TempTドラスタ指示書データ.ＪＡＮコード LIKE'" + conditions.JAN + "%')";
                    }
                }

                //Updated by nyisoe 3/3/2020
                if (conditions.MakerCode != null && conditions.MakerCode != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.メーカーコード LIKE'" + conditions.MakerCode + "%')";
                    }
                    else
                    {
                        getcondition += " AND (TempTドラスタ指示書データ.メーカーコード LIKE '" + conditions.MakerCode + "%')";
                    }
                }
                //End
                /// (商品コード = '6364900') AND
                if (conditions.ProductCode != null && conditions.ProductCode != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.商品コード LIKE '" + conditions.ProductCode + "%')"; // updated by TTW 20200224
                    }
                    else
                    {
                        getcondition += " AND (TempTドラスタ指示書データ.商品コード LIKE '" + conditions.ProductCode + "%') ";
                    }
                }
                /// (メーカー品番 LIKE cast(906 as varchar(20)) + '%') AND
                if (conditions.GenuineCode != null && conditions.GenuineCode != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.メーカー品番 LIKE '" + conditions.GenuineCode + "%')";
                    }
                    else
                    {
                        getcondition += " AND (TempTドラスタ指示書データ.メーカー品番 LIKE '" + conditions.GenuineCode + "%') ";
                    }
                }
                /// (商名 LIKE 'FX ｽﾃｯｶｰｷｯﾄ 4D Monster Energy')
                if (conditions.ProductName != null && conditions.ProductName != "")
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.商名 LIKE '" + conditions.ProductName + "%')";
                    }
                    else
                    {
                        conditionWhere += " AND (TempTドラスタ指示書データ.商名 LIKE '" + conditions.ProductName + "%')";
                    }
                }
                if (conditions.DisplayNoCode != null && conditions.DisplayNoCode != "" && conditions.AnswerName == "1") // 20200428 TTW
                {
                    if (conditionWhere == "")
                    {
                        conditionWhere = " WHERE (TempTドラスタ指示書データ.連番 = '" + conditions.DisplayNoCode + "')";
                    }
                    else
                    {
                        conditionWhere += " AND (TempTドラスタ指示書データ.連番 = '" + conditions.DisplayNoCode + "')";
                    }
                }
            }
            if (getcondition != "")
            {
                conditionWhere += " and TempTドラスタ指示書データ.連番>= (select min(cast(連番 as Int)) as 連番  from TempTドラスタ指示書データ " + getcondition.ToString() + ")"; // 20200615 
            }

            return conditionWhere;
        }

        public static int? SumInspedted(this ISqlServerConnection connection, String dcCode, DateTime target, String customercode)
        {
            var sql = new SqlBuilder();
            // 20201230
            var targetString = target.Year.ToString() + '-' + target.Month.ToString() + '-' + target.Day.ToString();
            sql.Append(" SELECT isnull(SUM(総検品数),0) AS Inspected "); //検品数
            sql.Append(" FROM Tドラスタ指示書データ "); //T売上検品データ
            sql.Append(" left join T受注ファイル on Tドラスタ指示書データ.商品コード = T受注ファイル.商品コード and T受注ファイル.完了INDEX is null ");
            sql.Append(" WHERE(Tドラスタ指示書データ.商品コード = '" + dcCode + "') AND ");
            sql.Append(" Tドラスタ指示書データ.完了INDEX is null and "); // 20201218
            sql.Append(" ((Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + targetString + " 00:00:00', 102)) and");
            sql.Append(" (Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + targetString + " 23:59:59.999', 102))) ");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();
            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                int? row = dt.Rows.Count != 0 ? (int)dt.Rows[0]["Inspected"] : 0;
                return row;
            }
        }


        public static string GetJAN(this ISqlServerConnection connection, String productcode, DateTime target, String customercode)
        {
            try
            {
                var sql = new SqlBuilder();
                var targetString = target.Year.ToString() + '-' + target.Month.ToString() + '-' + target.Day.ToString();
                sql.Append("select ＪＡＮコード as JAN from Tドラスタ指示書データ");
                sql.Append("where 商品コード = '" + productcode + "' and");
                sql.Append("(Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + targetString + " 00:00:00', 102)) AND ");
                sql.Append("(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + targetString + " 23:59:59.999', 102))");

#if DEBUG
                System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
                String strSQL = sql.ToString();
                if (MainPage.DataInspection)
                {
                    strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
                }
                using (var dt = connection.ExecuteQuery(strSQL))
                {
                    if (dt.Rows.Count > 0)
                    {
                        var temp = dt.Rows[0]["JAN"].ToString();
                        var emp = temp.Split('.')[0];
                        return emp;
                    }
                    else
                        return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static DataRow CheckDisplayNo(this ISqlServerConnection connection, WhereConditions conditions, int index)
        {
            string str = @"SELECT TOP 1 * 
FROM (SELECT TOP 1
 Tドラスタ指示書データ.連番
 FROM T商品マスタ RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード LEFT OUTER JOIN 
 Tドラスタ受注ファイル ON Tドラスタ指示書データ.受注連番 = Tドラスタ受注ファイル.受注連番 
 WHERE (Tドラスタ指示書データ.得意先コード = '" + conditions.CustomerCode + "') AND (Tドラスタ指示書データ.連番 = '" + conditions.DisplayNoCode + @"')
 ORDER BY Tドラスタ指示書データ.総検品数, Tドラスタ指示書データ.連番) t ";
#if DEBUG

#endif
            using (var dt = connection.ExecuteQuery(str))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];

                else
                    return null;

            }
        }

        public static string GetDisplayNoWhere(this ISqlServerConnection connection, WhereConditions conditions, int index)
        {
            var sql = new SqlBuilder();
            sql.Append("SELECT * ");
            sql.Append("FROM (SELECT TOP " + index.ToString());
            sql.Append(" ROW_NUMBER() OVER(ORDER BY TempTドラスタ指示書データ.連番 ASC) AS RowNo,");
            sql.Append(" T受注ファイル.回答名,TempTドラスタ指示書データ.受注連番, TempTドラスタ指示書データ.連番, TempTドラスタ指示書データ.受注番号, TempTドラスタ指示書データ.受注行, TempTドラスタ指示書データ.受注日, ");
            sql.Append(" TempTドラスタ指示書データ.売上日, TempTドラスタ指示書データ.得意先コード, TempTドラスタ指示書データ.棚番, CASE WHEN TempTドラスタ指示書データ.ＥＯＳ区分 IS NULL ");
            sql.Append(" THEN 'EOS外' ELSE 'EOS' END AS statEOS, TempTドラスタ指示書データ.ＪＡＮコード, TempTドラスタ指示書データ.商品コード, TempTドラスタ指示書データ.メーカーコード, ");
            sql.Append(" TempTドラスタ指示書データ.メーカー品番, TempTドラスタ指示書データ.商名, TempTドラスタ指示書データ.在庫数, TempTドラスタ指示書データ.受注数, ");
            sql.Append(" TempTドラスタ指示書データ.担当者コード, TempTドラスタ指示書データ.総検品数, TempTドラスタ指示書データ.チェック, T商品マスタ.発注残数  AS OrderedResting, ");
            sql.Append(" T商品マスタ.発注残数 AS LatestOrderedQty, T商品マスタ.現在在庫数 AS StoredQtyRightNow,TempTドラスタ指示書データ.エラーフラグ");
            sql.Append(" FROM T商品マスタ RIGHT OUTER JOIN TempTドラスタ指示書データ ON T商品マスタ.商品コード = TempTドラスタ指示書データ.商品コード LEFT OUTER JOIN ");
            sql.Append(" Tドラスタ受注ファイル ON TempTドラスタ指示書データ.受注連番 = Tドラスタ受注ファイル.受注連番 ");
            sql.Append(" left outer join  T受注ファイル on TempTドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and TempTドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号");
            if (conditions.OrderedDate != null && conditions.OrderedDate != "")
            {
                sql.Append("WHERE (TempTドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND (TempTドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102))");
            }
            if (conditions.CustomerCode != null && conditions.CustomerCode != "")
            {
                sql.Append("AND (TempTドラスタ指示書データ.得意先コード = '" + conditions.CustomerCode + "')");
            }
            sql.Append(" ORDER BY TempTドラスタ指示書データ.総検品数, Convert(Int,TempTドラスタ指示書データ.連番)) t ");
            sql.Append("  ORDER BY t.連番 DESC "); // updated by TTW 20200505
#if DEBUG
            System.Diagnostics.Debug.WriteLine(sql.ToString());
#endif
            String strSQL = sql.ToString();

            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("TempTドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                string rowno = "0";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (conditions.DisplayNoCode == dt.Rows[i]["連番"].ToString())
                    {
                        rowno = dt.Rows[i]["RowNo"].ToString();
                    }
                }
                return rowno;
            }
        }

        public static DataRow GetDataSkiped(this ISqlServerConnection connection, int index) // 20201103
        {
            //2020-10-16 (NMW)
            string str = @"select top 1 CASE WHEN TempTドラスタ指示書データ.ＥＯＳ区分 IS NULL 
                         THEN 'EOS外' ELSE 'EOS' END AS statEOS, * from TempTドラスタ指示書データ where isnull(受注数,0) != Isnull(総検品数,0) and isnull(チェック,0) <> 1 and OP='" + opcode + "' and RowNo > " + index + " order by RowNo asc";

            using (var dt = connection.ExecuteQuery(str))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }

        public static DataRow GetDataSkiped2Day(this ISqlServerConnection connection, int index) // 20201105
        {
            string str = @"select top 1 CASE WHEN TempTドラスタ指示書データ.ＥＯＳ区分 IS NULL 
                         THEN 'EOS外' ELSE 'EOS' END AS statEOS, * from TempTドラスタ指示書データ where isnull(受注数,0) != Isnull(総検品数,0)  and OP='" + opcode + "' and RowNo > " + index + " and 完了フラグ != 1 order by RowNo asc";

            using (var dt = connection.ExecuteQuery(str))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }
        public static DataRow GetNextSkipData(this ISqlServerConnection connection, int index) // 20201104 20201112
        {
            string str = @"select top 1 TempTドラスタ指示書データ.棚番,TempTドラスタ指示書データ.商名 from TempTドラスタ指示書データ where isnull(受注数,0) != Isnull(総検品数,0) and isnull(チェック,0) <> 1 and OP='" + opcode + "' and RowNo > " + index + " order by RowNo asc";

            using (var dt = connection.ExecuteQuery(str))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }
        public static DataRow GetNextSkip2Day(this ISqlServerConnection connection, int index) // 20201106
        {
            string str = @"select top 1 TempTドラスタ指示書データ.棚番,TempTドラスタ指示書データ.商名 from TempTドラスタ指示書データ where isnull(受注数,0) != Isnull(総検品数,0) and isnull(完了フラグ,0) <> 1 and OP='" + opcode + "' and RowNo > " + index + " order by RowNo asc";

            using (var dt = connection.ExecuteQuery(str))
            {
                var rows = new DataRow[dt.Rows.Count];

                dt.Rows.CopyTo(rows, 0);

                if (rows.Length != 0)
                    return rows[0];
                else
                    return null;
            }
        }

        public static DataRow BackOrderData(this ISqlServerConnection connection, string dcCode) // 20201218
        {
            string strSQL = @"select 受注残数 from T商品マスタ where  商品コード = '" + dcCode + "'";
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

        public static DataRow GetDataFromMaster(this ISqlServerConnection connection, string date, string cusCode, string dcCode) // 20201224
        {
            string strSQL = @"select isnull(現在在庫数,0) as 現在在庫数 ,isnull(受注残数,0) as 受注残数 from T商品マスタ where 商品コード = '" + dcCode + "'";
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

        public static DataRow InventoryGetData(this ISqlServerConnection connection, string orderDate, string dcCode) // 20201224
        {
            string strSQL = @"select sum(受注数-売上累計数) as Val from T受注ファイル  where 商品コード='" + dcCode + @"' and 受注日 = '" + orderDate + @"' and 完了INDEX<>1 and 発注番号 is not null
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
    }
}
