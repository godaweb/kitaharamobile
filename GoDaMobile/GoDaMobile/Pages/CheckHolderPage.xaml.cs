using GoDaMobile.ViewModel;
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
	public partial class CheckHolderPage : ContentPage
	{
		public CheckHolderPage()
		{
			InitializeComponent();
		}

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is CheckHolderPageViewModel model)
            {
                await model.LoadHolderItemsAsync();
            }
        }
    }
}