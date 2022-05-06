using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Content.Res;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace GoDaMobile.Droid.Controls
{
    public class GestureListener : GestureDetector.SimpleOnGestureListener
    {
        static readonly int SWIPE_THRESHOLD = 100;
        static readonly int SWIPE_VELOCITY_THRESHOLD = 100;

        public event EventHandler OnSwipeLeft;
        public event EventHandler OnSwipeRight;

        MotionEvent lastOnDownEvent;

        public float X;
        public float Y;


        public override bool OnDown(MotionEvent e)
        {
            lastOnDownEvent = e;

            return base.OnDown(e);
        }

        public override bool OnFling(MotionEvent e1, MotionEvent e2, float velocityX, float velocityY)
        {
            if (e1 == null)
            {
                e1 = lastOnDownEvent;
            }

            X = (int)(e1.RawX / Resources.System.DisplayMetrics.Density);
            Y = (int)(e1.RawY / Resources.System.DisplayMetrics.Density);

            var diffY = e2.GetY() - e1.GetY();
            var diffX = e2.GetX() - e1.GetX();

            if (Math.Abs(diffX) > Math.Abs(diffY))
            {
                if (Math.Abs(diffX) > SWIPE_THRESHOLD && Math.Abs(velocityX) > SWIPE_VELOCITY_THRESHOLD)
                {
                    if (diffX > 0)
                    {
                        OnSwipeRight?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        OnSwipeLeft?.Invoke(this, EventArgs.Empty);
                    }
                }
            }

            return base.OnFling(e1, e2, velocityX, velocityY);
        }
    }
}