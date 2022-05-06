using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using GoDaMobile.Droid;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(ContentPage), typeof(ContentPageRenderer))]

namespace GoDaMobile.Droid
{
    public class ContentPageRenderer : PageRenderer
    {
        public ContentPageRenderer(Context context) : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<Page> e)
        {
            base.OnElementChanged(e);

            var activity = new WeakReference<MainActivity>(Context as MainActivity);

            e.NewElement.Appearing += (_, __) =>
            {
                if (activity.TryGetTarget(out MainActivity a))
                {
                    a.ContentPage = e.NewElement;
                }
            };
        }
    }
}