using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    public class ConnectEventArgs : EventArgs
    {
        public ConnectEventArgs(ISqlServerConnection connection, bool isConnected = true)
        {
            this.Connection = connection;
            this.IsConnected = isConnected;
        }


        public ISqlServerConnection Connection
        {
            get;
            private set;
        }

        public bool IsConnected
        {
            get;
            private set;
        }
    }
}
