using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Text.Method;
using Android.Views;
using Android.Widget;
using GoDaMobile.Controls;
using GoDaMobile.Droid.Controls;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(PasswordCell), typeof(PasswordCellRenderer))]

namespace GoDaMobile.Droid.Controls
{
    public class PasswordCellRenderer : EntryCellRenderer
    {
        protected override Android.Views.View GetCellCore(Cell item, Android.Views.View convertView, ViewGroup parent, Context context)
        {
            var cell = base.GetCellCore(item, convertView, parent, context) as EntryCellView;

            if (cell != null)
            {
                var textField = cell.EditText as TextView;
                if (textField != null && textField.TransformationMethod != PasswordTransformationMethod.Instance)
                {
                    textField.TransformationMethod = PasswordTransformationMethod.Instance;
                }
            }

            return cell;
        }
    }
}