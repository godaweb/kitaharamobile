using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Services
{
    public class DownloadEventArgs : EventArgs
    {
        public DownloadEventArgs(bool fileSaved, string filePath)
        {
            FileSaved = fileSaved;
            FilePath = filePath;
        }

        public string FilePath
        {
            get;
            private set;
        }

        public bool FileSaved
        {
            get;
            private set;
        }
    }
}
