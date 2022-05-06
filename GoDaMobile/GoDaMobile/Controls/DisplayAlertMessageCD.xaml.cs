using GoDaMobile.ViewModel;
using Rg.Plugins.Popup.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Controls
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DisplayAlertMessageCD : Rg.Plugins.Popup.Pages.PopupPage
    {
        public DisplayAlertMessageCD()
        {           
            InitializeComponent();
        }
        public static bool Opening
        {
            get;
            protected set;
        }
        public static DisplayAlertMessageCD PushPopupAsync(INavigation navigation)
        {
            if (!Opening)
            {
                Opening = true;
                var self = new DisplayAlertMessageCD();
                navigation.PushPopupAsync(self);
                return self;
            }
            return null;
        }
       

        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            Opening = false;
        }

    }
}