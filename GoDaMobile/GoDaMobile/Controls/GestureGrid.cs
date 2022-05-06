using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.Controls
{
    public class GestureGrid : Grid
    {
        public static readonly BindableProperty TappedProperty =
            BindableProperty.Create(nameof(SwipeLeft), typeof(ICommand), typeof(GestureGrid));

        public static readonly BindableProperty SwipeRightProperty = 
            BindableProperty.Create(nameof(SwipeRight), typeof(ICommand), typeof(GestureGrid));

        public static readonly BindableProperty SwipeLeftProperty =
            BindableProperty.Create(nameof(SwipeLeft), typeof(ICommand), typeof(GestureGrid));

        private double gestureX;
        private double gestureY;
        private bool isSwipe;


        public GestureGrid()
        {
            var panGesture = new PanGestureRecognizer();
            panGesture.PanUpdated += OnPanUpdated;

            var tapGesture = new TapGestureRecognizer();
            tapGesture.NumberOfTapsRequired = 2;
            tapGesture.Tapped += OnTapped;

            GestureRecognizers.Add(panGesture);
            GestureRecognizers.Add(tapGesture);
        }


        public ICommand Tapped
        {
            get { return (ICommand)GetValue(TappedProperty); }
            set { SetValue(TappedProperty, value); }
        }

        public ICommand SwipeRight
        {
            get { return (ICommand)GetValue(SwipeRightProperty); }
            set { SetValue(SwipeRightProperty, value); }
        }

        public ICommand SwipeLeft
        {
            get { return (ICommand)GetValue(SwipeLeftProperty); }
            set { SetValue(SwipeLeftProperty, value); }
        }


        private void OnTapped(object sender, EventArgs e)
        {
            if (!isSwipe)
            {
                Tapped?.Execute(this);
            }

            isSwipe = false;
        }

        protected virtual void OnSwipeRight()
        {
            SwipeRight?.Execute(this);
        }

        protected virtual void OnSwipeLeft()
        {
            SwipeLeft?.Execute(this);
        }


        private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
        {
            switch (e.StatusType)
            {
                case GestureStatus.Running:
                    gestureX = e.TotalX;
                    gestureY = e.TotalY;
                    break;

                case GestureStatus.Completed:
                    isSwipe = true;
                    if (Math.Abs(gestureX) > Math.Abs(gestureY))
                    {
                        if (gestureX > 0)
                        {
                            OnSwipeRight();
                        }
                        else
                        {
                            OnSwipeLeft();
                        }
                    }
                    break;
            }
        }
    }
}
