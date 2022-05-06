using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Controls
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class SendProductDetailView : ContentView
	{
        private int press = 0;
        public SendProductDetailView ()
		{
			InitializeComponent ();
           
		}

        private void CustomerCodeEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            var item = (Entry)sender;
            if (!string.IsNullOrEmpty(CustomerCodeEntry.Text))
            {
                btnConfirm.BackgroundColor = Color.FromHex("FFC000");
                btnConfirm.IsEnabled = true;
            }
            else
            {
                btnConfirm.BackgroundColor = Color.FromHex("3399cc");
                btnConfirm.IsEnabled = false;
            }
           
        }
        
    }
}