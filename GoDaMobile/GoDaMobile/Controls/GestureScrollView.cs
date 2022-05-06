using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Controls
{
    public class GestureScrollView : ScrollView
    {
        public event EventHandler SwipeLeft;
        public event EventHandler SwipeRight;

        public void OnSwipeLeft(float x, float y)
        {
            var parent = (View)Parent;
            y = y - (float)Y - (float)parent.Y;

            var stack = this.Content as StackLayout;
            var grid = stack.Children[0] as DataGridControl;
            var content = grid.Content as StackLayout;

            foreach (var child in content.Children)
            {
                var bounds = child.Bounds.Offset(0, ScrollY);
                if (bounds.Contains(x, y))
                {
                    SwipeLeft?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public void OnSwipeRight(float x, float y)
        {
            SwipeRight?.Invoke(this, EventArgs.Empty);
        }
    }
}
