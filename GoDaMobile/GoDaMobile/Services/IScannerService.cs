using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Services
{
    public interface IScannerService
    {
        event EventHandler<ScannerEventArgs> Scanned;

        void OnScanned(ScannerEventArgs e);
    }
}
