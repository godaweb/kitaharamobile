using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Selectors
{
    public class AlternateItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate DefaultTemplate { get; set; }
        public DataTemplate AlternateTemplate { get; set; }


        public override DataTemplate SelectTemplate(object item, BindableObject container, int? index = null)
        {
            if(!index.HasValue || index.Value % 2 == 0 || this.AlternateTemplate == null)
            {
                return this.DefaultTemplate;
            }

            return this.AlternateTemplate;
        }
    }
}
