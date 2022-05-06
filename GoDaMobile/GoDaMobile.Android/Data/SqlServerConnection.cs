using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

using GoDaMobile.Data;
using GoDaMobile.Settings;

namespace GoDaMobile.Droid.Data
{
    public class SqlServerConnection : ISqlServerConnection
    {
        /// <summary>
        ///     コネクションオブジェクト
        /// </summary>
        private SqlConnection connection = null;

        /// <summary>
        ///     トランザクションオブジェクト
        /// </summary>
        private SqlTransaction transaction = null;



        /// <summary>
        ///     コンストラクタ
        /// </summary>
        internal SqlServerConnection()
        {
        }


        public bool Connect(SqlServerSetting setting)
        {
            try
            {
                if (setting == null)
                {
                    setting = ApplicationSettings.Instance.GetValue(new SqlServerSetting());
                }
                connection = new SqlConnection(setting.ToConnectionString());
                connection.Open();

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        ///     SQLを実行しDataTableオブジェクトのインスタンスを返します。
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public DataTable ExecuteQuery(string sql, params ISqlParameter[] parameters)
        {
            try
            {
                using (var command = connection.CreateCommand())
                {
                    if (transaction != null)
                    {
                        command.Transaction = transaction;
                    }

                    command.CommandText = sql;

                    foreach (var parameter in parameters)
                    {
                        var param = command.CreateParameter();

                        param.ParameterName = parameter.Name;
                        param.Value = parameter.Value;

                        command.Parameters.Add(param);
                    }

                    var data = new DataTable();
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }

                    return data;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ExecuteQuery(StringBuilder sql, params ISqlParameter[] parameters)
        {
            return ExecuteQuery(sql.ToString(), parameters);
        }

        /// <summary>
        ///     SQLを実行し影響を受けた行数を返します。
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public int ExecuteNonQuery(string sql, params ISqlParameter[] parameters)
        {
            try
            {
                using (var command = connection.CreateCommand())
                {
                    if (transaction != null)
                    {
                        command.Transaction = transaction;
                    }

                    command.CommandText = sql;

                    foreach (var parameter in parameters)
                    {
                        var param = command.CreateParameter();

                        param.ParameterName = parameter.Name;
                        param.Value = parameter.Value;

                        command.Parameters.Add(param);
                    }

                    return command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ExecuteNonQuery(StringBuilder sql, params ISqlParameter[] parameters)
        {
            return ExecuteNonQuery(sql.ToString(), parameters);
        }

        /// <summary>
        ///     コネクションを閉じます。
        /// </summary>
        public void Disconnect()
        {
            try
            {
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                    connection = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        ///     トランザクションを開始します。
        /// </summary>
        public void BeginTransaction()
        {
            try
            {
                transaction = connection.BeginTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        ///     トランザクションをコミットします。
        /// </summary>
        public void CommitTransaction()
        {
            try
            {
                if (transaction != null)
                {
                    transaction.Commit();
                    transaction.Dispose();
                }
            }
            catch (NullReferenceException)
            {
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                transaction = null;
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                    transaction.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                transaction = null;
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