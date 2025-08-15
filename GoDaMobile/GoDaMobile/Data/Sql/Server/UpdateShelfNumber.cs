using GoDaMobile.Pages;
using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Xamarin.Forms;


namespace GoDaMobile.Data.Sql.Server
{
    public static class UpdateShelfNumber
    {
        public static bool UpdateTempShelfNumberStaff(this ISqlServerConnection connection, EditShelfNumberPageViewModel model, DataRow row, int? shippingQty, bool? statChecked, bool? checkflag)
        {
            var sql = new SqlBuilder();
            var sql1 = new SqlBuilder();
            var sqltemp = new SqlBuilder();
            var sqltemp1 = new SqlBuilder();
            bool? checkdata = model.CheckedData;
            string OPcode = GlobalSettings.Instance.Operator.Code;

            sqltemp.Append("UPDATE temp受注ファイルB "); // is 総検品数 same with 検品数
            sqltemp.Append("SET 総検品数=" + shippingQty.ToString() + ", チェック=" + ((statChecked ?? false) ? "1" : "0") + ", 完了フラグ=" + ((checkflag ?? false) ? "1" : "0") + " ");     //20201104

            sqltemp.Append("WHERE 受注連番=" + row["受注連番"] + " ");

#if DEBUG
            System.Diagnostics.Debug.WriteLine(sqltemp.ToString());
#endif
            String strSQLtemp = sqltemp.ToString();
            connection.ExecuteNonQuery(strSQLtemp);

            if (checkdata != null) // added by TTW 20200219
            {
                sqltemp1.Append("UPDATE temp受注ファイルB ");
                sqltemp1.Append("SET エラーフラグ=" + ((checkdata ?? true) ? "1" : "0") + " ");
                sqltemp1.Append("WHERE 得意先コード='" + model.CustomerCode + "' and OP='" + OPcode + "' "); //and OP='" + OPcode + "'
                String strSQLtemp1 = sqltemp1.ToString();
                connection.ExecuteNonQuery(strSQLtemp1);
            }
            return true;
        }

        public static bool InsertShelfNumberStaff(this ISqlServerConnection connection, EditShelfNumberPageViewModel model, DataRow row, string operatorId, int? shippingQty)
        {
            var jancode = row["ＪＡＮコード"].ToString();
            if (String.IsNullOrEmpty(jancode))
                jancode = "";
            else
                jancode = row["ＪＡＮコード"].ToString().Split('.')[0];
            var CusCode = row["得意先コード"].ToString();
            if (CusCode.Length == 5)
                CusCode = "00" + CusCode;
            var sql = new SqlBuilder();
            sql.Append("INSERT INTO[dbo].[T売上検品データ] ");
            sql.Append("([オペレータコード],[受注番号],[受注行番号],[バーコード],[検品数],[処理時間],[得意先コード],[担当者コード],[更新区分]) ");
            sql.Append("VALUES('" + operatorId + "'," + row["受注番号"] + "," + row["受注行"] + ",'" + jancode + "'," + shippingQty + ",GETDATE(),'" + CusCode + "','" + row["担当者コード"] + "',NULL)");

            return connection.ExecuteNonQuery(
                sql.ToString()
            ) == 1;
        }

        public static bool UpdateShelfNumberStaff(this ISqlServerConnection connection, EditShelfNumberPageViewModel model, int? shippingQty)
        {
            string str = model.OrderedId.Split('-')[0];
            string str1 = model.OrderedId.Split('-')[1];
            string strSQL = @"
                        Update T売上検品データ set 検品数=" + shippingQty.ToString() + ", 処理時間=GETDATE(), 更新区分=null where 得意先コード='" + model.CustomerCode + "' and 受注番号='" + str + "' and 受注行番号='" + str1 + "'";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                return true;
            }
        }

        public static bool InsertTempShelfNumberStaffold(this ISqlServerConnection connection, WhereConditionsSN conditions, string OPcode, Color day2color) // 20201103 Added 完了フラグ 20201104_1
        {
            string cond = conditions.CustomerCode != "" && conditions.CustomerCode != null ? " T受注ファイル.得意先コード = '" + conditions.CustomerCode + "' and " : "";
            cond += conditions.StaffCode != "" && conditions.StaffCode != null ? " T受注ファイル.担当者コード='" + conditions.StaffCode + "' and " : "";
            string str = "";
            //delete from temp受注ファイルB where OP='" + OPcode + @"'
            str = @" 
 Insert  into temp受注ファイルB
 SELECT 
  ROW_NUMBER() OVER( Order by T受注ファイル.得意先コード,(case when isnumeric(left(C.棚番,1)) = 1 
  then left(C.棚番,1) when C.棚番 is null or  ltrim(rtrim(C.棚番)) = '' then -1 else 0 end ) desc,
  C.棚番,(case when C.バーコード is null then 1 else 0 end), T受注ファイル.メーカーコード ,T受注ファイル.商品コード   ) AS RowNo,
  --case when isnumeric(left(C.棚番,1)) = 1 then left(C.棚番,1) when C.棚番 is null or  ltrim(rtrim(C.棚番)) = '' then -1 else 0 end as SEQ,
 '" + OPcode + @"' as OP,
 T受注ファイル.回答名,T受注ファイル.受注連番,0 as 連番, T受注ファイル.受注番号, T受注ファイル.受注行, T受注ファイル.受注日, null as 売上日,
 T受注ファイル.得意先コード, C.棚番, CASE WHEN T受注ファイル.ＥＯＳ区分 IS NULL 
 THEN 'EOS外' ELSE 'EOS' END AS statEOS, C.バーコード, T受注ファイル.商品コード, T受注ファイル.メーカーコード, 
 T受注ファイル.メーカー品番, T受注ファイル.商名, T受注ファイル.在庫数, Isnull((T受注ファイル.受注数-T受注ファイル.売上累計数),0) as 受注数, 
 T受注ファイル.担当者コード, 0 as 総検品数,
 case when T受注ファイル.チェック=0 then 0 else 1 end, 
 C.発注残数  AS OrderedResting, 
 T受注ファイル.発注残数 as LatestOrderedQty, 
 C.現在在庫数 AS StoredQtyRightNow, 
 case when T受注ファイル.エラーフラグ = 0 then 0 else 1 end , T受注ファイル.完了フラグ,(isnull(C.現在在庫数,0)-isnull(T受注ファイル.受注残数,0)) as 可能数,
(isnull(T受注ファイル.在庫数,0)-isnull(T受注ファイル.受注残数,0)) as CalculatedQty,
isNull(T受注ファイル.処理番号,0) as 処理番号,
 T受注ファイル.在庫数 AS CurrentWareHouse
 FROM T受注ファイル
  LEFT JOIN T商品マスタ AS C ON  C.商品コード =T受注ファイル.商品コード
 where  " + cond + @"
T受注ファイル.完了フラグ != 1
   and (T受注ファイル.受注数 <> (select sum(検品数) as 売検品数合計 from T売上検品データ where 受注番号=T受注ファイル.受注番号 and 受注行番号=T受注ファイル.受注行番号) 
 or ((select Convert(Int,isnull(現在在庫数,0)) as 可能数 from T商品マスタ where 商品コード= T受注ファイル.商品コード ) > 0))
     Order by T受注ファイル.得意先コード,(case when isnumeric(left(C.棚番,1)) = 1 then left(C.棚番,1) when C.棚番 is null or  ltrim(rtrim(C.棚番)) = '' then -1 else 0 end) desc,C.棚番,(case when C.バーコード is null then 1 else 0 end), T受注ファイル.メーカーコード ,T受注ファイル.商品コード ";
            int res = connection.ExecuteNonQuery(str);
            bool bol = res > 0 ? true : false;
            return bol;
        }

        public static bool InsertTempShelfNumberStaff(this ISqlServerConnection connection, WhereConditionsSN conditions, string OPcode, Color day2color, string discode, string btn) // 20201103 Added 完了フラグ 20201104_1 20210406
        {
            string where = @" AND ((B.発注数 is Not NULL and (B.発注数 - B.仕入累計数) = 0 and (B.発注数 - B.仕入累計数) != (T受注ファイル.受注数 - T受注ファイル.売上累計数))
                                or (B.発注数 is NULL and (C.現在在庫数 - (T受注ファイル.受注数 - T受注ファイル.売上累計数)) >= 0)
                                or (B.発注数 is not NULL AND (B.発注数 - B.仕入累計数) < (T受注ファイル.受注数 - T受注ファイル.売上累計数) ) )";
            where = discode == "2" ? " and B.発注数 IS NULL AND C.現在在庫数 - (T受注ファイル.受注数 - T受注ファイル.売上累計数) >= 0 and Isnull((T受注ファイル.受注数-T受注ファイル.売上累計数),0) <> (select Convert(Int,Isnull(SUM(検品数),0)) as 総検品数 from T売上検品データ where 受注番号=T受注ファイル.受注番号 and 受注行番号=T受注ファイル.受注行) " : where;
            string cond = conditions.CustomerCode != "" && conditions.CustomerCode != null ? " T受注ファイル.得意先コード = '" + conditions.CustomerCode + "' and " : "";
            cond += conditions.StaffCode != "" && conditions.StaffCode != null ? " T受注ファイル.担当者コード='" + conditions.StaffCode + "' and " : "";
            cond += conditions.LocationNumber != "" && conditions.LocationNumber != null ? " T受注ファイル.棚番 ='" + conditions.LocationNumber + "'  and " : ""; //20211004
            //cond += btn == "$Dis" ? "  T受注ファイル.回答名 like '$%' and " 
            //    : btn == "Inspe" ? "  Isnull((T受注ファイル.受注数-T受注ファイル.売上累計数),0) = (select isnull(sum(D.検品数),0) from T売上検品データ as D where T受注ファイル.受注番号 = D.受注番号 and T受注ファイル.受注行番号 = D.受注行番号 and T受注ファイル.得意先コード= D.得意先コード and D.更新区分 is null ) and ( T受注ファイル.回答名 not like '$%' or T受注ファイル.回答名 is null ) and " 
            //    : "( T受注ファイル.回答名 not like '$%' or T受注ファイル.回答名 is null ) and "; // 20220406  20220419

            cond += btn != "" ? "  T受注ファイル.回答名 like '$%' and " : "( T受注ファイル.回答名 not like '$%' or T受注ファイル.回答名 is null ) and "; // 20220406 


            string str = "";
//            str = @" delete from temp受注ファイルB where OP='" + OPcode + @"'
str=@" 
 Insert  into temp受注ファイルB
 SELECT 
  ROW_NUMBER() OVER( Order by T受注ファイル.得意先コード,
   --(select isnull(sum(D.検品数),0) from T売上検品データ as D where T受注ファイル.受注番号 = D.受注番号 and T受注ファイル.受注行番号 = D.受注行番号 and T受注ファイル.得意先コード= D.得意先コード and D.更新区分 is null  ) asc ,
(case when isnumeric(left(C.棚番,1)) = 1 
  then left(C.棚番,1) when C.棚番 is null or  ltrim(rtrim(C.棚番)) = '' then -1 else 0 end ) desc,
  C.棚番,(case when C.バーコード is null then 1 else 0 end), T受注ファイル.メーカーコード ,T受注ファイル.商品コード   ) AS RowNo,
  --case when isnumeric(left(C.棚番,1)) = 1 then left(C.棚番,1) when C.棚番 is null or  ltrim(rtrim(C.棚番)) = '' then -1 else 0 end as SEQ,
 '" + OPcode + @"' as OP,
 T受注ファイル.回答名,T受注ファイル.受注連番,0 as 連番, T受注ファイル.受注番号, T受注ファイル.受注行, T受注ファイル.受注日, null as 売上日,
 T受注ファイル.得意先コード, C.棚番, CASE WHEN T受注ファイル.ＥＯＳ区分 IS NULL 
 THEN 'EOS外' ELSE 'EOS' END AS statEOS, C.バーコード, T受注ファイル.商品コード, T受注ファイル.メーカーコード, 
 C.メーカー品番, T受注ファイル.商名, T受注ファイル.在庫数, Isnull((T受注ファイル.受注数-T受注ファイル.売上累計数),0) as 受注数, 
 T受注ファイル.担当者コード,

 (select isnull(sum(D.検品数),0) from T売上検品データ as D where T受注ファイル.受注番号 = D.受注番号 and T受注ファイル.受注行番号 = D.受注行番号 and T受注ファイル.得意先コード= D.得意先コード and D.更新区分 is null  ) as 総検品数,

 case when T受注ファイル.チェック=0 then 0 else 1 end, 
 C.発注残数  AS OrderedResting, 
 T受注ファイル.発注残数 as LatestOrderedQty, 
 C.現在在庫数 AS StoredQtyRightNow, 
 case when T受注ファイル.エラーフラグ = 0 then 0 else 1 end , T受注ファイル.完了フラグ,(isnull(C.現在在庫数,0)-isnull(T受注ファイル.受注残数,0)) as 可能数,
(isnull(T受注ファイル.在庫数,0)-isnull(T受注ファイル.受注残数,0)) as CalculatedQty,
 isNull(T受注ファイル.処理番号,0) as 処理番号,
 T受注ファイル.在庫数 AS CurrentWareHouse,T受注ファイル.売上区分コード 
 FROM T受注ファイル
 LEFT JOIN T発注ファイル AS B ON (T受注ファイル.受注行番号 = B.発注行番号) AND (T受注ファイル.発注番号 = B.発注番号)  and T受注ファイル.商品コード=B.商品コード
 LEFT JOIN T商品マスタ AS C ON  C.商品コード =T受注ファイル.商品コード
 --LEFT JOIN T売上検品データ as D on D.受注行番号 = T受注ファイル.受注行番号 and D.受注番号 = T受注ファイル.受注番号 and D.得意先コード = T受注ファイル.得意先コード
 --and D.バーコード = T受注ファイル.ＪＡＮコード
 where  " + cond + @"
T受注ファイル.完了フラグ != 1
--and isnull(T受注ファイル.明細摘要, '') not like ('%!!%') -- 20211004  commanded 20220429
--and (isnull(T受注ファイル.回答名,'') not like ('！！%') or isnull(T受注ファイル.回答名,'') not like ('!!%') )
and isnull(ASCII(SUBSTRING(T受注ファイル.回答名, 1,2)),0)  != 33 
and isnull(T受注ファイル.受注数,0) > 0  -- 20220208

--and D.更新区分 is null
  -- and (T受注ファイル.受注数 <> (select sum(検品数) as 売検品数合計 from T売上検品データ where 受注番号=T受注ファイル.受注番号 and 受注行番号=T受注ファイル.受注行番号) 
 --or ((select Convert(Int,isnull(現在在庫数,0)) as 可能数 from T商品マスタ where 商品コード= T受注ファイル.商品コード ) > 0))

 " + where + @"
     Order by T受注ファイル.得意先コード,(case when isnumeric(left(C.棚番,1)) = 1 then left(C.棚番,1) when C.棚番 is null or  ltrim(rtrim(C.棚番)) = '' then -1 else 0 end) desc,C.棚番,(case when C.バーコード is null then 1 else 0 end),
T受注ファイル.メーカーコード ,T受注ファイル.商品コード,T受注ファイル.受注番号 "; //総検品数 asc,
            int res = connection.ExecuteNonQuery(str);
            bool bol = res > 0 ? true : false;
            return bol;
        }

        public static bool InsertShelfNumberBarcode(this ISqlServerConnection connection, EditShelfNumberPageViewModel model, int? shippingQty)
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

        public static bool UpdateShelfNumberCheckdata(this ISqlServerConnection connection, bool checkflag, string dcCode, string Code)
        {
            string flag = checkflag == true ? "1" : "0";
            string strSQL = @"Update T受注ファイル set 代名=" + flag + " where 受注番号='" + Code + "' and 商品コード='" + dcCode + "'";
            using (var dt = connection.ExecuteQuery(strSQL))
            {
                return true;
            }
        }
        public static string CheckDatainTemp( this ISqlServerConnection connection  ,string staffcode)
        {
            string res = "";
            string str = @" select  top 1 OP,Tオペレーターマスタ.オペレーター名  from temp受注ファイルB 
                                 left join Tオペレーターマスタ on temp受注ファイルB.OP = Tオペレーターマスタ.オペレーターコード   where temp受注ファイルB.OP='"+GlobalSettings.Instance.Operator.Code +"' and temp受注ファイルB.担当者コード='" + staffcode+"' "; 
            using (var tb = connection.ExecuteQuery(str))
                if (tb.Rows.Count != 0)
                {
                    res = tb.Rows[0]["オペレーター名"].ToString();
                }
            return res;
        }
    }
}
