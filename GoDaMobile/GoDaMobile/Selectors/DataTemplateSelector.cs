using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Selectors
{
    public abstract class DataTemplateSelector
    {
        public virtual DataTemplate SelectTemplate(object item, BindableObject container, int? index = null)
        {
            return null;
        }
    }
}
