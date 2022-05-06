using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Controls
{
    public class NavigatableEventArgs
    {
        internal NavigatableEventArgs(Page page, NavigationMode mode)
        {
            Page = page;
            NavigationMode = mode;
        }


        public Page Page
        {
            get;
            private set;
        }

        public NavigationMode NavigationMode
        {
            get;
            private set;
        }
    }
}
