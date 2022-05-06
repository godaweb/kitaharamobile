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

using GoDaMobile.Controls;
using GoDaMobile.Droid.Controls;

using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(GestureScrollView), typeof(GestureScrollViewRenderer))]

namespace GoDaMobile.Droid.Controls
{
    public class GestureScrollViewRenderer : ScrollViewRenderer
    {
        readonly GestureListener listener;
        readonly GestureDetector detector;


        public GestureScrollViewRenderer(Context context)
            : base(context)
        {
            listener = new GestureListener();
            detector = new GestureDetector(context, listener);
        }


        public override bool OnTouchEvent(MotionEvent e)
        {
            base.OnTouchEvent(e);

            if (detector != null)
            {
                return detector.OnTouchEvent(e);
            }

            return false;
        }


        public override bool DispatchTouchEvent(MotionEvent e)
        {
            if (detector != null)
            {
                detector.OnTouchEvent(e);
                base.DispatchTouchEvent(e);
                return true;
            }

            return base.DispatchTouchEvent(e);
        }

        protected override void OnElementChanged(VisualElementChangedEventArgs e)
        {
            base.OnElementChanged(e);

            if (e.NewElement == null)
            {
                listener.OnSwipeLeft -= HandleOnSwipeLeft;
                listener.OnSwipeRight -= HandleOnSwipeRight;
            }

            if (e.OldElement == null)
            {
                listener.OnSwipeLeft += HandleOnSwipeLeft;
                listener.OnSwipeRight += HandleOnSwipeRight;
            }
        }

        void HandleOnSwipeLeft(object sender, EventArgs e)
        {
            ((GestureScrollView)Element).OnSwipeLeft(listener.X, listener.Y);
        }

        void HandleOnSwipeRight(object sender, EventArgs e)
        {
            ((GestureScrollView)Element).OnSwipeRight(listener.X, listener.Y);
        }
    }
}