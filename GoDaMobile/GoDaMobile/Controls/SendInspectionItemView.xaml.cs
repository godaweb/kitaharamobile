using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GoDaMobile.Controls
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class SendInspectionItemView : ContentView
	{
        int sec = 0;
        public SendInspectionItemView()
		{
			InitializeComponent();            
		}


        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
        }

        //private void Button_Pressed(object sender, EventArgs e)
        //{
        //    sec = 0;
        //    Button btnup = (Button)sender;
        //    Timer timer = new Timer();
          
        //    btnup.Pressed += delegate {
        //        timer.Interval = 1000; // 1 second                 
        //        timer.Elapsed += Timer_Elapsed;
        //        timer.Start();
        //        if (sec >= 3)
        //        {
        //            NumofSold.Text = NumofRemain.Text;
        //        }
        //    };
        //}
        //private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        //{
        //    sec++;
        //    Task.Delay(200);
        //}
      

        
    }

}