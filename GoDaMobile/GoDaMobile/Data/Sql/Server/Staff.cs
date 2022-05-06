using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GoDaMobile.Data.Sql.Server
{
    public static class Staff
    {
        /// <summary>
        ///     担当者コードで担当者を検索します。
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static DataRow SearchStaff(this ISqlServerConnection connection, string code)
        {
            using (var dt = connection.ExecuteQuery(
                "SELECT * FROM T担当者マスタ WHERE 担当者コード=@CODE",
                new SqlParameter("@CODE", code)
            ))
            {
                if (dt.Rows.Count == 1)
                {
                    return dt.Rows[0];
                }

                return null;
            }
        }
    }
}
