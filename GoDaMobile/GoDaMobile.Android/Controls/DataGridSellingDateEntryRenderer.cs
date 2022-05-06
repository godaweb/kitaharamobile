using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Text;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using GoDaMobile.Droid.Controls;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(GoDaMobile.Controls.DataGridSellingDateEntry), typeof(DataGridSellingDateEntryRenderer))]

namespace GoDaMobile.Droid.Controls
{
    public class DataGridSellingDateEntryRenderer : DataGridEntryRenderer
    {
        private DateTime lastClick = DateTime.Now;


        public DataGridSellingDateEntryRenderer(Context context) : base(context)
        {
        }


        protected override void OnElementChanged(ElementChangedEventArgs<Entry> e)
        {
            base.OnElementChanged(e);

            if (Control != null)
            {
                Control.TextChanged += OnTextChanged;

                Control.Click += (s, arg) =>
                {
                    if ((DateTime.Now - lastClick) < new TimeSpan(0, 0, 5))
                    {
                        Control.Text = string.Empty;
                    }
                    lastClick = DateTime.Now;
                };
            }
        }

        private void OnTextChanged(object sender, Android.Text.TextChangedEventArgs e)
        {
            if (e.AfterCount >= 50)
            {
                var imm = (InputMethodManager)Context.GetSystemService(Context.InputMethodService);
                imm.HideSoftInputFromWindow(this.WindowToken, HideSoftInputFlags.None);
            }
        }
    }
}