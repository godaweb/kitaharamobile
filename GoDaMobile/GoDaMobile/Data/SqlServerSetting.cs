using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using GoDaMobile.Settings;
using System.Runtime.Serialization;
using System.Data.SqlClient;
using Xamarin.Forms;
using GoDaMobile.Services;

namespace GoDaMobile.Data
{
    [DataContract]
    public class SqlServerSetting : ViewModelBase
    {
        private bool offline;
        private string source;
        private string catalog;
        private string user;
        private string password;
        private bool encrypt = false;
        private bool trustServer = true;

        private SqlServerSetting selected;


        [IgnoreDataMember]
        public string Name
        {
            get;
            set;
        }

        public bool Offline
        {
            get { return offline; }
            set
            {
                offline = value;
                OnPropertyChanged();
            }
        }

        public string Source
        {
            get { return source; }
            set
            {
                source = value;
                OnPropertyChanged();
            }
        }

        public string Catalog
        {
            get { return catalog; }
            set
            {
                catalog = value;
                OnPropertyChanged();
            }
        }

        public string User
        {
            get { return user; }
            set
            {
                user = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                password = value;
                OnPropertyChanged();
            }
        }

        public bool Encrypt
        {
            get { return encrypt; }
            set
            {
                encrypt = value;
                OnPropertyChanged();
            }
        }

        public bool TrustServer
        {
            get { return trustServer; }
            set
            {
                trustServer = value;
                OnPropertyChanged();
            }
        }

        [IgnoreDataMember]
        public static SqlServerSetting[] EmbeddedSettings
        {
            get
            {
                var settings = new[]
                {
                    new SqlServerSetting()
                    {
                        Name = "本番環境用",
                        Source = @"192.168.1.12",
                        Catalog = "SPEEDDB",
                        User = "goda",
                        Password = "goda",
                    },
#if DEBUG
                    new SqlServerSetting()
                    {
                        Name = "テスト用",
                        Source = @"192.168.2.3",
                        Catalog = "SPEEDDB",
                        User = "user",
                        Password = "3edc4rfV",
                    },
#endif
                    new SqlServerSetting()
                    {
                        Name = "セントラルシステム確認用",
                        Source = @"192.168.10.106",
                        Catalog = "SPEEDDB",
                        User = "goda",
                        Password = "goda",
                    },
                    new SqlServerSetting()
                    {
                        Name = "開発用",
                        //Source = @"192.168.131.120",
                        Source = @"192.168.131.120,1433\MSSQLSERVER",
                        Catalog = "SPEEDDB",
                        User = "goda",
                        Password = "goda",
                        Encrypt = true,
                        TrustServer = true,
                    },
                };
                return settings;
            }
        }

        [IgnoreDataMember]
        public SqlServerSetting SelectedSetting
        {
            get { return selected; }
            set
            {
                selected = value;

                if(value != null)
                {
                    Source = value.Source;
                    Catalog = value.Catalog;
                    User = value.User;
                    Password = value.Password;
                    Encrypt = value.Encrypt;
                    TrustServer = value.TrustServer;

                    OnPropertyChanged();
                }
            }
        }


        public string ToConnectionString()
        {
            var connectionString = new SqlConnectionStringBuilder
            {
                DataSource = Source,
                InitialCatalog = Catalog,
                UserID = User,
                Password = Password,
                Encrypt = Encrypt,
                TrustServerCertificate = TrustServer,
                ConnectTimeout = 7,
            };

            return connectionString.ToString();
        }


        public override string ToString()
        {
            return Name;
        }
    }
}
