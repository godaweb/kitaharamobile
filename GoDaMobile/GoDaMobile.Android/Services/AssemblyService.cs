using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using GoDaMobile.Droid.Services;
using GoDaMobile.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(AssemblyService))]

namespace GoDaMobile.Droid.Services
{
    public class AssemblyService : IAssemblyService
    {
        public string GetPackageName()
        {
            var context = Android.App.Application.Context;
            return context.PackageManager.GetPackageInfo(context.PackageName, 0).PackageName;
        }

        public string GetVersionName()
        {
            var context = Android.App.Application.Context;
            return context.PackageManager.GetPackageInfo(context.PackageName, 0).VersionName;
        }

        public int GetVersionCode()
        {
            var context = Android.App.Application.Context;
            return context.PackageManager.GetPackageInfo(context.PackageName, 0).VersionCode;
        }
    }
}