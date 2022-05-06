using GoDaMobile.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    public class VersionPageViewModel : ViewModelBase
    {
        private string packageName;
        private string versionName;
        private int versionCode;
        private string assemblyVersion;
        private DateTime buildTime;


        public VersionPageViewModel()
        {
            var service = DependencyService.Get<IAssemblyService>();
            PackageName = service.GetPackageName();
            VersionName = service.GetVersionName();
            VersionCode = service.GetVersionCode();

            var location = Assembly.GetExecutingAssembly().Location;
            var version = Assembly.GetExecutingAssembly().GetName().Version;

            assemblyVersion = version.ToString();

            buildTime = File.GetCreationTime(location);
        }


        public string PackageName
        {
            get { return packageName; }
            set
            {
                packageName = value;
                OnPropertyChanged();
            }
        }

        public string VersionName
        {
            get { return versionName; }
            set
            {
                versionName = value;
                OnPropertyChanged();
            }
        }

        public int VersionCode
        {
            get { return versionCode; }
            set
            {
                versionCode = value;
                OnPropertyChanged();
            }
        }

        public string AssemblyVersion
        {
            get => assemblyVersion;
            set
            {
                assemblyVersion = value;
                OnPropertyChanged();
            }
        }

        public DateTime BuildTime
        {
            get { return buildTime; }
            set
            {
                buildTime = value;
                OnPropertyChanged();
            }
        }
    }
}
