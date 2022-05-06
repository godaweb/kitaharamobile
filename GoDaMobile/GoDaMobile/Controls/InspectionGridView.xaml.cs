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
	public partial class InspectionGridView : ContentView
	{
		public InspectionGridView()
		{
			InitializeComponent();
		}


        public ScrollView ScrollView
        {
            get => FindByName("scrollview") as ScrollView;
        }
	}
}