using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Services
{
    public class ScannerEventArgs : EventArgs
    {
        public ScannerEventArgs(string code)
        {
            Code = code;
        }

        public string Code
        {
            get;
            protected set;
        }
    }
}
