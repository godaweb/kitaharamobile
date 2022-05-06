using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

using GoDaMobile.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(GoDaMobile.Droid.Services.Downloader))]

namespace GoDaMobile.Droid.Services
{
    public class Downloader : IDownloader
    {
        private string filePath;

        public event EventHandler<DownloadEventArgs> OnFileDownloaded;


        public void DownloadFile(string url, string folder)
        {
            var pathToNewFolder = Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads).AbsolutePath, folder);
            Directory.CreateDirectory(pathToNewFolder);

            try
            {
                var client = new WebClient();
                client.DownloadFileCompleted += new AsyncCompletedEventHandler(Completed);
                var pathToNewFile = Path.Combine(pathToNewFolder, Path.GetFileName(url));
                filePath = pathToNewFile;

                client.DownloadFileAsync(new Uri(url), pathToNewFile);
            }
            catch (Exception)
            {
                OnFileDownloaded?.Invoke(this, new DownloadEventArgs(false, null));
            }
        }


        private void Completed(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                OnFileDownloaded?.Invoke(this, new DownloadEventArgs(false, null));
            }
            else
            {
                OnFileDownloaded?.Invoke(this, new DownloadEventArgs(true, filePath));
            }
        }
    }
}