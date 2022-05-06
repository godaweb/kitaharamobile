using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class Product
    {
        /// <summary>
        ///     JANコードまたは商品コードから商品マスタを検索します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="janOrCode"></param>
        /// <returns></returns>
        public static DataRow SearchProduct(this ISqlServerConnection connection, string janOrCode)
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
            return null;
        }

        public static DataRow SearchJAN(this ISqlServerConnection connection, string dcCode)
        {
            using (var tb = connection.ExecuteQuery(
                "SELECT * FROM T商品マスタ WHERE 商品コード=@DC",
                new[] { new SqlParameter("@DC", dcCode) }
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
                    throw new NotSupportedException("Duplicated DC code.");
                }
            }
            return null;
        }

        public static string GetJANCode(this ISqlServerConnection connection, string DcCode) // 20210521
        {
            using (var tb = connection.ExecuteQuery(
                "select ＪＡＮコード from Tドラスタ指示書データ where 商品コード=@DC",
                new[] { new SqlParameter("@DC", DcCode) }
            ))
            {
                // 1件のみ該当
                if (tb.Rows.Count == 1)
                {
                    string j = tb.Rows[0]["ＪＡＮコード"].ToString().Split('.')[0].Trim();
                    j = j.Length == 12 ? "0" + j : j;
                    return j;
                }

                // 重複登録の検出
                if (tb.Rows.Count > 1)
                {
                    throw new NotSupportedException("Duplicated DC code.");
                }
            }
            return null;
        }
        public static bool CheckPN(this ISqlServerConnection connection, string dc, string cd) // 20210405
        {
            //DC = DC.Substring(0, 4);
            //using (var tb = connection.ExecuteQuery(
            //   "select 配送コード from T配送マスタ where 配送コード='" + DC + "'"
            //        ))
            //    if (tb.Rows.Count == 1)
            //    {
            //        return true;
            //    }
            //return false;


            using (var tb = connection.ExecuteQuery(
               "select replace(ＪＡＮコード,',','') as JAN from Tドラスタ指示書データ  where 得意先コード='" + cd + "' and 商品コード='" + dc + "'" //and Replace(ＪＡＮコード,',','')='632181493168'"
                    ))
                if (tb.Rows.Count == 1)
                {
                    string j = tb.Rows[0]["JAN"].ToString();
                    j = j.Length == 13 ? j.Substring(0, 4) : j.Substring(0, 3);
                    if (j == "2309" || j == "405" || j == "406")
                        return false;
                    else
                        return true;
                }
            return true;
        }


    }
}
