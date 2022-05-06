using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

using GoDaMobile.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(GoDaMobile.Droid.Services.UpdateDownload))]

namespace GoDaMobile.Droid.Services
{
    [BroadcastReceiver(Enabled = true)]
    [IntentFilter(new[] { DownloadManager.ActionDownloadComplete })]
    public class UpdateDownload : IUpdateDownload
    {
        //private long downloadId;

        private IDownloader downloader;


        public void Start()
        {
            //var source = Android.Net.Uri.Parse("https://e-labo.works/GoDa/GoDaMobile-20190522-01.apk");

            //var request = new DownloadManager.Request(source);

            //// ダウンロードフォルダ
            //var dir = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads);

            //request.SetDestinationUri(Android.Net.Uri.FromFile(new Java.IO.File(dir, "GoDaMobile.apk")));

            //request.SetTitle("アップデータ");
            //request.SetDescription("アップデート");
            //request.SetVisibleInDownloadsUi(false);
            //request.SetNotificationVisibility(DownloadVisibility.VisibleNotifyCompleted);

            //request.SetAllowedNetworkTypes(DownloadNetwork.Wifi);
            //request.SetMimeType("application/vnd.android.package-archive");

            //var manager = Android.App.Application.Context.GetSystemService(Context.DownloadService) as DownloadManager;
            //downloadId = manager.Enqueue(request);

            downloader = DependencyService.Get<IDownloader>();
            downloader.OnFileDownloaded += OnFileDownloaded;
            downloader.DownloadFile("https://e-labo.works/GoDa/GoDaMobile-20190523-03.apk", "updater");
        }

        private void OnFileDownloaded(object sender, DownloadEventArgs e)
        {
            if (e.FileSaved)
            {
                var intent = new Intent(Intent.ActionView);
                intent.SetDataAndType(Android.Net.Uri.Parse("file://" + e.FilePath), "application/vnd.android.package-archive");
                intent.SetFlags(ActivityFlags.NewTask);
                Plugin.CurrentActivity.CrossCurrentActivity.Current.Activity.StartActivity(intent);
            }
        }


        //public override void OnReceive(Context context, Intent intent)
        //{
        //    var manager = Android.App.Application.Context.GetSystemService(Context.DownloadService) as DownloadManager;
        //    var query = new DownloadManager.Query();
        //    query.SetFilterById(downloadId);
        //    query.SetFilterByStatus(DownloadStatus.Successful);

        //    using (var cursor = manager.InvokeQuery(query))
        //    {
        //        if (cursor.MoveToFirst())
        //        {
        //            var status = cursor.GetInt(cursor.GetColumnIndex(DownloadManager.ColumnStatus));
        //            var url = cursor.GetString(cursor.GetColumnIndex(DownloadManager.ColumnLocalUri));

        //            System.Diagnostics.Debug.WriteLine(url);
        //        }
        //    }
        //}
    }
}