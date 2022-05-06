using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Pages
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class EditDriversStandPage : ContentPage
	{
        private int _backButtonPressCount = 0;

		public EditDriversStandPage()
		{
			InitializeComponent();
		}

        // バックボタンを3回押すと前の画面に戻る
        protected override bool OnBackButtonPressed()
        {
            //return base.OnBackButtonPressed();
            _backButtonPressCount++;

            return _backButtonPressCount < 3;
        }
    }
}
