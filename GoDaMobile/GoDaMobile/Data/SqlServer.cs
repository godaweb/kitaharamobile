using GoDaMobile.Pages;
using GoDaMobile.Settings;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace GoDaMobile.Data
{
    public class SqlServer
    {
        private static ISqlServer server;

        [Obsolete]
        private static ISqlServerConnection connection;

        public static event EventHandler<ConnectEventArgs> Connected;

        public static event EventHandler<ConnectEventArgs> Disconnected;


        private SqlServer()
        {
        }


        public static ISqlServer Instance
        {
            get
            {
                if (server == null)
                {
                    server = DependencyService.Get<ISqlServer>();
                }
                return server;
            }
        }

        [Obsolete]
        public static ISqlServerConnection Connection
        {
            get
            {
                if (connection == null)
                {
                    var setting = ApplicationSettings.Instance.GetValue<SqlServerSetting>();
                    connection = Instance.Connect(setting);
                }
                return connection;
            }
        }

        public static SqlServerSetting Setting
        {
            get;
            private set;
        }

        public static INavigation Navigation
        {
            get;
            private set;
        }

        [Obsolete]
        public static bool IsConnected
        {
            get;
            private set;
        }


        public static Exception LastException
        {
            get;
            private set;
        }

        /// <summary>
        ///     SQL Server に接続しインスタンスを返します。
        /// </summary>
        /// <param name="setting"></param>
        /// <param name="navigation"></param>
        /// <returns></returns>
        public static ISqlServerConnection Connect(SqlServerSetting setting, INavigation navigation)
        {
            try
            {
                var connection = Instance.Connect(setting);
                connection = new SqlServerConnection(connection, Navigation);

                Setting = setting;
                Navigation = navigation;

                Connected?.Invoke(connection, new ConnectEventArgs(connection));

                return connection;
            }
            catch (ArgumentNullException)
            {
                // 接続設定がない場合は本番環境設定を適用する
                if (SqlServerSetting.EmbeddedSettings.Length > 0)
                {
                    setting = SqlServerSetting.EmbeddedSettings[0];
                    setting.SelectedSetting = SqlServerSetting.EmbeddedSettings[0];

                    // 設定を保存
                    ApplicationSettings.Instance.SetValue(setting);
                    ApplicationSettings.Instance.Save();
                }
                return Connect(setting, navigation);
            }
            catch (Exception ex)
            {
                LastException = ex;
                Navigation = navigation;

                Disconnected?.Invoke(null, new ConnectEventArgs(null, false));               
                throw ex;
            }
        }

        /// <summary>
        ///     既存の接続情報を使用して SQL Server に接続しインスタンスを返します。
        /// </summary>
        /// <returns></returns>
        public static ISqlServerConnection Connect()
        {
            return Connect(Setting, Navigation);
        }
    }
}
