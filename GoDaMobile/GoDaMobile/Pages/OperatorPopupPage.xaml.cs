using Rg.Plugins.Popup.Extensions;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Pages
{
    /// <summary>
    ///     オペレーター選択ポップアップページ
    /// </summary>
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class OperatorPopupPage : Rg.Plugins.Popup.Pages.PopupPage
	{
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
		private OperatorPopupPage()
		{
			InitializeComponent();
		}


        public static bool Opening
        {
            get;
            protected set;
        }


        public static async Task<OperatorPopupPage> PushPopupAsync(INavigation navigation)
        {
            if (!Opening)
            {
                Opening = true;
                var self = new OperatorPopupPage();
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