using GoDaMobile.Pages;
using GoDaMobile.ViewModel;
using System;
using System.Data;
using Xamarin.Forms;

namespace GoDaMobile.Data.Sql.Server
{
    public static class DriversStandTransact
    {
        public static bool UpdateDriversStaff(this ISqlServerConnection connection, EditDriversStandPageViewModel model, DataRow row, int? shippingQty, bool? statChecked, bool? checkflag)
        {
            var sql = new SqlBuilder();
            var sql1 = new SqlBuilder();
            var sqltemp = new SqlBuilder();
            var sqltemp1 = new SqlBuilder();
            bool? checkdata = model.CheckedData;
            string OPcode = GlobalSettings.Instance.Operator.Code;
            sql.Append("UPDATE Tドラスタ指示書データ ");
            sql.Append("SET 総検品数=" + shippingQty.ToString() + ", チェック=" + ((statChecked ?? false) ? "1" : "0") + ", 完了フラグ=" + ((checkflag ?? false) ? "1" : "0") + " ");     //20201104
            sql.Append("WHERE 受注連番=" + row["受注連番"] + " ");
#if DEBUG
            //  System.Diagnostics.Debug.WriteLine(sql.ToString()) ;
#endif
            String strSQL = sql.ToString();

            sqltemp.Append("UPDATE TempTドラスタ指示書データ ");
            sqltemp.Append("SET 総検品数=" + shippingQty.ToString() + ", チェック=" + ((statChecked ?? false) ? "1" : "0") + ", 完了フラグ=" + ((checkflag ?? false) ? "1" : "0") + " ");     //20201104

            sqltemp.Append("WHERE 受注連番=" + row["受注連番"] + " "); //and OP='" + OPcode + "'

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sqltemp.ToString());
#endif
            String strSQLtemp = sqltemp.ToString();
            connection.ExecuteNonQuery(strSQLtemp);

            if (checkdata != null) // added by TTW 20200219
            {
                sql1.Append("UPDATE Tドラスタ指示書データ ");
                sql1.Append("SET エラーフラグ=" + ((checkdata ?? true) ? "1" : "0") + " ");
                sql1.Append("WHERE 受注日 = CONVERT(DATETIME, '" + model.OrderedDate + "', 102) and 得意先コード='" + model.CustomerCode + "' ");
#if DEBUG
                System.Diagnostics.Debug.WriteLine(sql1.ToString());
#endif
                String strSQL1 = sql1.ToString();
                connection.ExecuteNonQuery(strSQL1);

                sqltemp1.Append("UPDATE TempTドラスタ指示書データ ");
                sqltemp1.Append("SET エラーフラグ=" + ((checkdata ?? true) ? "1" : "0") + " ");
                sqltemp1.Append("WHERE 受注日 = CONVERT(DATETIME, '" + model.OrderedDate + "', 102) and 得意先コード='" + model.CustomerCode + "' "); //and OP='" + OPcode + "'
                String strSQLtemp1 = sqltemp1.ToString();
                connection.ExecuteNonQuery(strSQLtemp1);
            }

            if (MainPage.DataInspection)
            {
                strSQL = strSQL.Replace("Tドラスタ指示書データ", "Tドラスタ出荷可能データ");
            }
            int result = connection.ExecuteNonQuery(strSQL);
            return result != 0;
        }

        public static bool InsertDriversStaff(this ISqlServerConnection connection, EditDriversStandPageViewModel model, DataRow row, string operatorId, int? shippingQty)
        {
            //if ((row["ＪＡＮコード"] == null) || (row["ＪＡＮコード"] is DBNull) || (row["ＪＡＮコード"] as string == ""))
            //    throw new Exception("ＪＡＮコードが必要です。");
            var jancode = row["ＪＡＮコード"].ToString();
            if (String.IsNullOrEmpty(jancode))
                jancode = "";
            else
                jancode = row["ＪＡＮコード"].ToString().Split('.')[0];
            var CusCode = row["得意先コード"].ToString(); // 20200616
            if (CusCode.Length == 5)
                CusCode = "00" + CusCode;
            var sql = new SqlBuilder();
            sql.Append("INSERT INTO[dbo].[T売上検品データ] ");
            sql.Append("([オペレータコード],[受注番号],[受注行番号],[バーコード],[検品数],[処理時間],[得意先コード],[担当者コード],[更新区分]) ");
            sql.Append("VALUES('" + operatorId + "'," + row["受注番号"] + "," + row["受注行"] + ",'" + jancode + "'," + shippingQty + ",GETDATE(),'" + CusCode + "','" + row["担当者コード"] + "'," + 1 + ")");
#if DEBUG

#endif
            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
        public static int DeleteTempDriverstaff(this ISqlServerConnection connection, EditDriversStandPageViewModel model, string OPcode)
        {
            string destr = "delete from TempTドラスタ指示書データ where OP='" + OPcode + "'";
            int res = connection.ExecuteNonQuery(destr.ToString());
            return res;
        }

        public static bool InsertTempDriversStaffold(this ISqlServerConnection connection, WhereConditions conditions, string OPcode, Color day2color) // 20201103 Added 完了フラグ 20201104_1
        {
            string day2str = "  ROW_NUMBER() OVER(ORDER BY Tドラスタ指示書データ.連番 ASC) AS RowNo, ";
            if (day2color == Color.Red)
                day2str = " ROW_NUMBER() OVER(ORDER BY (isnull(T商品マスタ.現在在庫数,0)-isnull(T商品マスタ.受注残数,0)) desc) AS RowNo, ";

            string str = "";
            str = @" delete from TempTドラスタ指示書データ where OP='" + OPcode + @"'
 Insert  into TempTドラスタ指示書データ 
 SELECT 
 " + day2str + @"
'" + OPcode + @"',
 T受注ファイル.回答名,Tドラスタ指示書データ.受注連番, Tドラスタ指示書データ.連番, Tドラスタ指示書データ.受注番号, Tドラスタ指示書データ.受注行, Tドラスタ指示書データ.受注日, 
 Tドラスタ指示書データ.売上日, Tドラスタ指示書データ.得意先コード, Tドラスタ指示書データ.棚番, CASE WHEN Tドラスタ指示書データ.ＥＯＳ区分 IS NULL 
 THEN 'EOS外' ELSE 'EOS' END AS statEOS, Tドラスタ指示書データ.JANコード, Tドラスタ指示書データ.商品コード, Tドラスタ指示書データ.メーカーコード, 
 Tドラスタ指示書データ.メーカー品番, Tドラスタ指示書データ.商名, Tドラスタ指示書データ.在庫数, Tドラスタ指示書データ.受注数, 
 Tドラスタ指示書データ.担当者コード, Tドラスタ指示書データ.総検品数,
 case when Tドラスタ指示書データ.チェック=0 then 0 else 1 end, 
 T商品マスタ.発注残数  AS OrderedResting, 
 T商品マスタ.発注残数 AS LatestOrderedQty,
 T商品マスタ.現在在庫数 AS StoredQtyRightNow,
 case when Tドラスタ指示書データ.エラーフラグ = 0 then 0 else 1 end , Tドラスタ指示書データ.完了フラグ,(isnull(T商品マスタ.現在在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as 可能数
 FROM T商品マスタ
 RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード 
 left outer join Tドラスタ受注ファイル on Tドラスタ受注ファイル.受注行番号=Tドラスタ指示書データ.受注行番号 and Tドラスタ受注ファイル.受注番号=Tドラスタ指示書データ.受注番号
 left outer join  T受注ファイル on Tドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and Tドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号 
            WHERE (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102)) ";
            if (conditions.CustomerCode != null && conditions.CustomerCode != "")
                str += "  AND (Tドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + " )";
            str += " and T受注ファイル.完了フラグ != 1 and Tドラスタ指示書データ.連番>= (select min(cast(連番 as Int)) as 連番  from Tドラスタ指示書データ WHERE (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102)) ) ";
            if (day2color == Color.Red)
                str += " ORDER BY 可能数 desc";
            else
                str += " ORDER BY Tドラスタ指示書データ.連番 DESC";
            int res = connection.ExecuteNonQuery(str);
            bool bol = res > 0 ? true : false;
            return bol;
        }

        public static bool InsertTempDriversStaff(this ISqlServerConnection connection, WhereConditions conditions, string OPcode, Color day2color) // 20201103 Added 完了フラグ 20201104_1
        {
            string day2str = "  ROW_NUMBER() OVER(ORDER BY Tドラスタ指示書データ.連番 ASC) AS RowNo, ";
            if (day2color == Color.Red)
                day2str = " ROW_NUMBER() OVER(ORDER BY (isnull(T商品マスタ.現在在庫数,0)-isnull(T商品マスタ.受注残数,0)) desc) AS RowNo, ";
            //delete from TempTドラスタ指示書データ where OP='" + OPcode + @"'
            string str = "";
            str = @" 
 Insert  into TempTドラスタ指示書データ 
 SELECT 
 " + day2str + @"
'" + OPcode + @"',
 T受注ファイル.回答名,Tドラスタ指示書データ.受注連番, Tドラスタ指示書データ.連番, Tドラスタ指示書データ.受注番号, Tドラスタ指示書データ.受注行, Tドラスタ指示書データ.受注日, 
 Tドラスタ指示書データ.売上日, Tドラスタ指示書データ.得意先コード, Tドラスタ指示書データ.棚番, CASE WHEN Tドラスタ指示書データ.ＥＯＳ区分 IS NULL 
 THEN 'EOS外' ELSE 'EOS' END AS statEOS, T商品マスタ.バーコード, Tドラスタ指示書データ.商品コード, Tドラスタ指示書データ.メーカーコード, 
 Tドラスタ指示書データ.メーカー品番, Tドラスタ指示書データ.商名, Tドラスタ指示書データ.在庫数, Tドラスタ指示書データ.受注数, 
 Tドラスタ指示書データ.担当者コード, Tドラスタ指示書データ.総検品数,
 case when Tドラスタ指示書データ.チェック=0 then 0 else 1 end, 
 T商品マスタ.発注残数  AS OrderedResting, 
 --T商品マスタ.発注残数 AS LatestOrderedQty, T商品マスタ.発注残数 AS StoredQtyRightNow,
 T受注ファイル.発注残数 as LatestOrderedQty, 
 T商品マスタ.現在在庫数 AS StoredQtyRightNow, 
 case when Tドラスタ指示書データ.エラーフラグ = 0 then 0 else 1 end , Tドラスタ指示書データ.完了フラグ,(isnull(T商品マスタ.現在在庫数,0)-isnull(Tドラスタ指示書データ.受注残数,0)) as 可能数,
(isnull(T受注ファイル.在庫数,0)-isnull(T受注ファイル.受注残数,0)) as CalculatedQty,
isNull(Tドラスタ指示書データ.処理番号,0) as 処理番号,
 T受注ファイル.在庫数 AS CurrentWareHouse,convert(varchar,Tドラスタ指示書データ.ＪＡＮコード) as JAN
 FROM T商品マスタ
 RIGHT OUTER JOIN Tドラスタ指示書データ ON T商品マスタ.商品コード = Tドラスタ指示書データ.商品コード 
 left outer join Tドラスタ受注ファイル on Tドラスタ受注ファイル.受注行番号=Tドラスタ指示書データ.受注行番号 and Tドラスタ受注ファイル.受注番号=Tドラスタ指示書データ.受注番号
 left outer join  T受注ファイル on Tドラスタ指示書データ.受注番号=T受注ファイル.受注番号 and Tドラスタ指示書データ.受注行番号= T受注ファイル.受注行番号 
            WHERE (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102)) ";
            if (conditions.CustomerCode != null && conditions.CustomerCode != "")
                str += "  AND (Tドラスタ指示書データ.得意先コード = " + conditions.CustomerCode + " )";
            str += " and T受注ファイル.完了フラグ != 1 and Tドラスタ指示書データ.連番>= (select min(cast(連番 as Int)) as 連番  from Tドラスタ指示書データ WHERE (Tドラスタ指示書データ.受注日 >= CONVERT(DATETIME, '" + conditions.OrderedDate + " 00:00:00', 102)) AND(Tドラスタ指示書データ.受注日 <= CONVERT(DATETIME, '" + conditions.OrderedDate + " 23:59:59.999', 102)) ) ";
            if (day2color == Color.Red)
                str += " ORDER BY 可能数 desc";
            else
                str += " ORDER BY Tドラスタ指示書データ.連番 DESC";
            int res = connection.ExecuteNonQuery(str);
            bool bol = res > 0 ? true : false;
            return bol;
        }

        public static bool InsertDrasterBarcode(this ISqlServerConnection connection, EditDriversStandPageViewModel model, int? shippingQty)
        {
            var sql = new SqlBuilder();
            sql.Append("INSERT INTO[dbo].[ドラスタバーコード] ");
            sql.Append("([OP],[日時],[受注日],[連番],[JAN],[MC],[出荷数],[更新フラグ]) ");
            sql.Append("VALUES('" + GlobalSettings.Instance.Operator.Name + "',GETDATE(),'" + model.OrderedDate + "','" + model.RowId + "','" + model.JAN + "','" + model.GenuineCode + "','" + shippingQty + "'," + 0 + ")");
#if DEBUG

#endif
            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }
    }
}
