using GoDaMobile.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Controls
{
    public class OrderNoLabel : Label
    {
        public static readonly BindableProperty OrderNoProperty
            = BindableProperty.Create(nameof(OrderNo), typeof(int?), typeof(OrderNoLabel), default(int?), propertyChanged: OnOrderNoChanged);

        public static readonly BindableProperty LineNoProperty
            = BindableProperty.Create(nameof(LineNo), typeof(int?), typeof(OrderNoLabel), default(int?), propertyChanged: OnLineNoChanged);

        public static readonly BindableProperty OrderTypeProperty
            = BindableProperty.Create(nameof(OrderType), typeof(PickingHolderItemType), typeof(OrderNoLabel), propertyChanged: OnOrderTypeChanged);

        public OrderNoLabel()
        {
        }


        public int? OrderNo
        {
            get { return (int?)GetValue(OrderNoProperty); }
            set { SetValue(OrderNoProperty, value); SetText(); }
        }

        public int? LineNo
        {
            get { return (int?)GetValue(LineNoProperty); }
            set { SetValue(LineNoProperty, value); SetText(); }
        }

        public PickingHolderItemType OrderType
        {
            get { return (PickingHolderItemType)GetValue(OrderTypeProperty); }
            set { SetValue(OrderTypeProperty, value); SetText(); }
        }

        protected void SetText()
        {
            if (!OrderNo.HasValue || OrderNo == 0)
            {
                if (OrderType == PickingHolderItemType.Purchase)
                {
                    Text = "M発注";
                    return;
                }
                Text = string.Empty;
                return;
            }
            if (!LineNo.HasValue || LineNo.Value == 0)
            {
                Text = string.Format("{0:D7}", OrderNo);
                return;
            }

            Text = string.Format("{0:D7}-{1:D2}", OrderNo, LineNo);
        }


        private static void OnOrderNoChanged(BindableObject bindable, object oldValue, object newValue)
        {
            (bindable as OrderNoLabel).SetText();
        }

        private static void OnLineNoChanged(BindableObject bindable, object oldValue, object newValue)
        {
            (bindable as OrderNoLabel).SetText();
        }

        private static void OnOrderTypeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            (bindable as OrderNoLabel).SetText();
        }
    }
}
