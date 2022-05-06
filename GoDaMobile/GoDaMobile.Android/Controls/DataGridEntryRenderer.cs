using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Content.Res;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using GoDaMobile.Controls;
using GoDaMobile.Droid.Controls;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;


[assembly: ExportRenderer(typeof(GoDaMobile.Controls.DataGridEntry), typeof(DataGridEntryRenderer))]

namespace GoDaMobile.Droid.Controls
{
    public class DataGridEntryRenderer : EntryRenderer
    {
        public DataGridEntryRenderer(Context context)
            : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<Entry> e)
        {
            base.OnElementChanged(e);

            if(Control != null && e.NewElement != null)
            {
                var gd = new GradientDrawable();
                gd.SetColor(global::Android.Graphics.Color.Transparent);
                Control.SetBackground(gd);
                //Control.SetRawInputType(Android.Text.InputTypes.TextFlagNoSuggestions);
                Control.SetHintTextColor(ColorStateList.ValueOf(global::Android.Graphics.Color.White));
                Control.SetPadding(5, 0, 0, 0);

                Control.ImeOptions = Android.Views.InputMethods.ImeAction.Next;
                Control.SetImeActionLabel("次へ", Android.Views.InputMethods.ImeAction.Next);

                Control.SetSelectAllOnFocus(true);
            }
        }
    }
}