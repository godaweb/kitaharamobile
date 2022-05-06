using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Controls
{
    public class DataGridEntry : Entry
    {
        public DataGridEntry()
        {
            this.Focused += OnFocused;
            this.Unfocused += OnUnfocused;
            this.Completed += OnCompleted;

            this.ReturnType = ReturnType.Next;
        }


        private void OnFocused(object sender, FocusEventArgs e)
        {
            if (sender is DataGridEntry entry)
            {
                if (entry.Text != null)
                {
                    entry.CursorPosition = 0;
                    entry.SelectionLength = entry.Text.Length;
                }

                BackgroundColor = Color.Yellow;
            }
        }

        private void OnUnfocused(object sender, FocusEventArgs e)
        {
            if (sender is DataGridEntry entry)
            {
                entry.BackgroundColor = Color.Transparent;
            }
        }

        private void OnCompleted(object sender, EventArgs e)
        {
            if (sender is DataGridEntry entry)
            {
                int count;
                var dict = this.GetSortedTabIndexesOnParentPage(out count);

                int temp = 0;
                var element = this.FindNextElement(true, dict, ref temp) as View;
                element.Focus();
            }
        }
    }
}
