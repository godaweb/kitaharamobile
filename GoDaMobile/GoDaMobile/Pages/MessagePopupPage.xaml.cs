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
    public partial class MessagePopupPage : Rg.Plugins.Popup.Pages.PopupPage
    {
        public MessagePopupPage()
        {
            InitializeComponent();
        }
        public static bool Opening
        {
            get;
            protected set;
        }

        public static async Task<MessagePopupPage> PushPopupAsync(INavigation navigation, string msg)
        {
            if (!Opening)
            {
                Opening = true;
                GlobalSettings.Instance.Operator = new OperatorViewModel()
                {
                    Msg = msg
                };
                // MessagePopupPageViewModel model = new MessagePopupPageViewModel();
                // model.MsgLabel = msg;                
                var self = new MessagePopupPage();
                await navigation.PushPopupAsync(self);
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