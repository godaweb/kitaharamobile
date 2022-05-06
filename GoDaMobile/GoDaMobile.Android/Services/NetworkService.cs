using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

using Android.App;
using Android.Content;
using Android.Net;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

using GoDaMobile.Droid.Services;
using GoDaMobile.Services;
using Java.Net;
using Java.Util;
using Xamarin.Forms;

[assembly: Dependency(typeof(NetworkService))]

namespace GoDaMobile.Droid.Services
{
    public class NetworkService : INetworkService
    {
        public string GetIpAddress()
        {
            var interfaces = Collections.List(NetworkInterface.NetworkInterfaces);
            foreach (NetworkInterface @interface in interfaces)
            {
                foreach (NetworkInterface sub in Collections.List(@interface.SubInterfaces))
                {
                    foreach (var address in @interface.InterfaceAddresses)
                    {
                        if (address.Broadcast != null)
                        {
                            var ip = address.Address.HostAddress;
                            var mask = address.NetworkPrefixLength;
                            System.Diagnostics.Debug.WriteLine("{0}/{1}: {2}", ip, mask, @interface.DisplayName);
                        }
                    }
                }
                foreach (Java.Net.InetAddress address in Collections.List(@interface.InetAddresses))
                {
                    if (address.IsSiteLocalAddress)
                    {
                        var ip = address.HostAddress;
                        address.GetAddress();
                        System.Diagnostics.Debug.WriteLine("{0}: {2}", ip, @interface.DisplayName);
                    }
                }
            }

            return null;
        }
    }
}