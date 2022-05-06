using GoDaMobile.Controls;
using Rg.Plugins.Popup.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
   
    public class DisplayAlertViewModelCD : PageViewModel<DisplayAlertMessageCD>
    {
        public ICommand OkButtonTapped
        {
            get
            {
                return new Command(async (obj) =>
                {
                    await Page.Navigation.PopPopupAsync();
                });
            }
        }

    }
}
