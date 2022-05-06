using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data
{
    public interface ISqlServerConnection : IDisposable
    {
        DataTable ExecuteQuery(string sql, params ISqlParameter[] parameters);

        DataTable ExecuteQuery(StringBuilder sql, params ISqlParameter[] parameters);

        int ExecuteNonQuery(string sql, params ISqlParameter[] parameters);

        int ExecuteNonQuery(StringBuilder sql, params ISqlParameter[] parameters);

        void Disconnect();

        void BeginTransaction();

        void CommitTransaction();

        void RollbackTransaction();
    }
}
