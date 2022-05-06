using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using GoDaMobile.Pages;

using Xamarin.Forms;

namespace GoDaMobile.Data
{
    class SqlServerConnection : ISqlServerConnection
    {
        private ISqlServerConnection connection;
        private readonly INavigation navigation;


        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="navigation"></param>
        public SqlServerConnection(ISqlServerConnection connection, INavigation navigation)
        {
            this.connection = connection;
            this.navigation = navigation;
        }


        protected virtual bool HandleException(Exception ex)
        {
            //ConnectingPopupPage.PushPopupAsync(navigation);

            if (ex is AggregateException ae)
            {
                ae.Handle(OnHandleException);
            }

            if (ex is IOException || ex.InnerException is IOException)
            {
                return OnHandleException(ex);
            }

            return true;
        }


        protected bool OnHandleException(Exception ex)
        {
            if (ex is IOException)
            {
                var task = SqlServer.Connect();

                return true;
            }

            return false;
        }


        public DataTable ExecuteQuery(string sql, params ISqlParameter[] parameters)
        {
            try
            {
                return connection.ExecuteQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                if (!HandleException(ex))
                {
                    ExecuteQuery(sql, parameters);
                }
            }

            return new DataTable();
        }

        public DataTable ExecuteQuery(StringBuilder sql, params ISqlParameter[] parameters)
        {
            try
            {
                return connection.ExecuteQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                if (!HandleException(ex))
                {
                    connection.ExecuteQuery(sql, parameters);
                }
            }

            return new DataTable();
        }

        public int ExecuteNonQuery(string sql, params ISqlParameter[] parameters)
        {
            try
            {
                return connection.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            return 0;
        }

        public int ExecuteNonQuery(StringBuilder sql, params ISqlParameter[] parameters)
        {
            try
            {
                return connection.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            return 0;
        }

        public void BeginTransaction()
        {
            try
            {
                connection.BeginTransaction();
            }
            catch (Exception ex)
            {
                if (!HandleException(ex))
                {
                    connection.BeginTransaction();
                }
            }
        }

        public void CommitTransaction()
        {
            try
            {
                connection.CommitTransaction();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                connection.RollbackTransaction();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        public void Disconnect()
        {
            try
            {
                connection.Disconnect();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        public void Dispose()
        {
            try
            {
                connection.Dispose();
            }
            catch
            {
            }
            finally
            {
                connection = null;
            }
        }
    }
}
