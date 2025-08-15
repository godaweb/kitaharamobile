using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Rg.Plugins.Popup.Extensions;
using GoDaMobile.ViewModel;

namespace GoDaMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MessageDisplayPage : Rg.Plugins.Popup.Pages.PopupPage
    {
        public MessageDisplayPage()
        {
            InitializeComponent();
        }
        public static bool Opening
        {
            get;
            protected set;
        }
        

        public static async Task<MessageDisplayPage> PushPopupAsync(INavigation navigation, string msg)
        {
            if (!Opening)
            {
                Opening = true;
                GlobalSettings.Instance.Operator = new OperatorViewModel()
                {
                    Msg = msg
                };
                           
                var self = new MessageDisplayPage();
                await navigation.PushPopupAsync(self);
                
                return self;
            }
            return null;
        }

        public static void  PopPopupAsync(INavigation navigation)
        {
            if (Opening)
            {
                Opening = false;               
                navigation.PopPopupAsync();
            }           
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


        /// <summary>
        ///     背景がタップされたとき。
        /// </summary>
        /// <returns></returns>
        protected override bool OnBackgroundClicked()
        {
            return false;
        }

        /// <summary>
        ///     AndroidのBackキーがタップされたとき。
        /// </summary>
        /// <returns></returns>
        protected override bool OnBackButtonPressed()
        {
            return true;
        }

       
    }
}