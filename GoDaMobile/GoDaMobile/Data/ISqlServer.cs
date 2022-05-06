using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data
{
    public interface ISqlServer
    {
        string LastException
        {
            get;
        }

        bool TestConnect(SqlServerSetting setting);

        ISqlServerConnection Connect(SqlServerSetting setting);
        void Disconnect();
    }
}
