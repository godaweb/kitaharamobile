using GoDaMobile.ViewModel;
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
	public partial class InspectionGridItemView : ContentView
	{
		public InspectionGridItemView()
		{
			InitializeComponent();
        }


        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            var now = DateTime.Now;
            var lastDate = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);

            if (BindingContext is ReceivePageItemViewModel model)
            {
                if (model.GetOrderType() != OrderType.Purchase /* model.PurchaseTypeName != "M" */
                    && model.IsChecked
                    && (!model.NumberOfSales.HasValue || model.NumberOfSales == 0)
                    && (model.NumberOfInspection > 0 && model.MaxInspection != model.NumberOfInspection)
                    && DateTime.MinValue != model.FirstTimestamp && model.FirstTimestamp < lastDate)
                {
                    StartAlertAnimation();
                }
            }
        }

        public async void StartAlertAnimation()
        {
            var alertLabel = this.FindByName<Label>("AlertLabel");
            if ((Content as Layout<View>).Children[0] is Label label)
            {
                label.IsVisible = true;
                label.Opacity = 0d;
                while (true)
                {
                    await label.FadeTo(1d, 200);
                    await Task.Delay(200);
                    await label.FadeTo(0d, 200);
                    await Task.Delay(200);
                }
            }
        }
	}
}