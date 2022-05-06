using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class Customer
    {
        /// <summary>
        ///     得意先コードで得意先マスタを検索します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static DataRow SearchCustomer(this ISqlServerConnection connection, string code)
        {
            using (var dt = connection.ExecuteQuery(
                "SELECT * FROM T得意先マスタ WHERE 得意先コード=@CODE",
                new SqlParameter("@CODE", code)
            ))
            {
                // 1件該当
                if (dt.Rows.Count == 1)
                {
                    return dt.Rows[0];
                }

                return null;
            }
        }
    }
}
