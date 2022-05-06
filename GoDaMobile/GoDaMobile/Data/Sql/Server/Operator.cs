using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class Operator
    {
        /// <summary>
        ///     得意先コードで得意先マスタを検索します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static DataRow SearchOperator(this ISqlServerConnection connection, string OperatorCode)
        {
            using (var dt = connection.ExecuteQuery(
                "SELECT * FROM Tオペレーターマスタ WHERE オペレーターコード = @CODE",
                new SqlParameter("@CODE", OperatorCode)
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
