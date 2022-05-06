using GoDaMobile.Controls;
using GoDaMobile.Data.Sql.Server;
using Rg.Plugins.Popup.Extensions;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
  
    public class DisplayAlertViewModel: PageViewModel<DisplayAlertMessage>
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
