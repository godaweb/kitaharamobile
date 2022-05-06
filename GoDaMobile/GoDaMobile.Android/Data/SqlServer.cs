using System;
using System.Collections.Generic;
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
using GoDaMobile.Droid.Data;
using Xamarin.Forms;


[assembly: Dependency(typeof(GoDaMobile.Droid.Data.SqlServer))]

namespace GoDaMobile.Droid.Data
{
    public class SqlServer : ISqlServer
    {
        private ISqlServerConnection connection;


        public SqlServer()
        {
        }


        public string LastException
        {
            get;
            private set;
        }


        public bool TestConnect(SqlServerSetting setting)
        {
            using (var connection = new SqlConnection(setting?.ToConnectionString()))
            {
                try
                {
                    connection.Open();
                    return true;
                }
                catch(Exception ex)
                {
                    LastException = ex.Message;
                    return false;
                }
                finally
                {
                    connection?.Close();
                }
            }
        }


        public ISqlServerConnection Connect(SqlServerSetting setting)
        {
            var connection = new SqlServerConnection();
            try
            {
                var result = connection.Connect(setting);
                if (result)
                {
                    return this.connection = connection;
                }
            }
            catch (Exception ex)
            {
                LastException = ex.Message;
                throw ex;
            }
            return null;
        }

        [Obsolete]
        public void Disconnect()
        {
            if (connection is SqlServerConnection sqlconnection)
            {
                sqlconnection.Disconnect();
                connection = null;
            }
        }
    }
}