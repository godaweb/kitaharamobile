using GoDaMobile.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using Rg.Plugins.Popup.Services;
using System.Threading.Tasks;
using GoDaMobile.Data;
using Xamarin.Forms;
using System.Windows.Input;
using GoDaMobile.Controls;
using Rg.Plugins.Popup.Extensions;

namespace GoDaMobile.ViewModel
{
    public class MessageDisplayPageViewModel : PageViewModel<MessageDisplayPage>
    {
        

        public ICommand Closebtn
        {
            get
            {
                return new Command(async (obj) =>
                {
                    await Page.Navigation.PopPopupAsync();                    
                });
            }
        }

        private string msgLabel = GlobalSettings.Instance.Operator.Msg;
        public String MsgLabel
        {
            get { return msgLabel; }
            set
            {
                msgLabel = value;
                OnPropertyChanged();
            }
        }
    }
}
