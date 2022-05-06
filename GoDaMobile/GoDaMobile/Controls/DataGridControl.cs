using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Controls
{
    /// <summary>
    ///     データグリッド風コントロール
    /// </summary>
    public class DataGridControl : ContentView
    {
        public static readonly BindableProperty ItemsPanelProperty = BindableProperty.Create(
            "ItemsPanel",
            typeof(Layout<View>),
            typeof(DataGridControl),
            new StackLayout(),
            BindingMode.OneWay,
            null,
            OnItemsPanelChanged,
            null,
            null);

        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
            "ItemsSource",
            typeof(IEnumerable),
            typeof(DataGridControl),
            new ObservableCollection<object>(),
            BindingMode.OneWay,
            null,
            OnItemSourceChanged,
            null,
            null);

        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create(
            "ItemTemplate",
            typeof(DataTemplate),
            typeof(DataGridControl),
            default(DataTemplate));

        public static readonly BindableProperty ItemTemplateSelectorProperty = BindableProperty.Create(
            "ItemTemplateSelector",
            typeof(GoDaMobile.Selectors.DataTemplateSelector),
            typeof(DataGridControl),
            default(GoDaMobile.Selectors.DataTemplateSelector),
            BindingMode.OneWay,
            null,
            OnItemTemplateSelectorChanged);

        public Layout<View> ItemsPanel
        {
            get { return (Layout<View>)this.GetValue(ItemsPanelProperty); }
            set { this.SetValue(ItemsPanelProperty, value); }
        }

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)this.GetValue(ItemsSourceProperty); }
            set { this.SetValue(ItemsSourceProperty, value); }
        }

        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)this.GetValue(ItemTemplateProperty); }
            set { this.SetValue(ItemTemplateProperty, value); }
        }

        public GoDaMobile.Selectors.DataTemplateSelector ItemTemplateSelector
        {
            get { return (GoDaMobile.Selectors.DataTemplateSelector)this.GetValue(ItemTemplateSelectorProperty); }
            set { this.SetValue(ItemTemplateSelectorProperty, value); }
        }



        public DataGridControl()
        {
            this.Content = this.ItemsPanel;
        }


        private static void OnItemsPanelChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = bindable as DataGridControl;
            if(control == null || !(newValue is Layout<View>))
            {
                return;
            }
            if(oldValue is Layout<View> oldLayout)
            {
                oldLayout.Children.Clear();
            }
            if(newValue == null)
            {
                return;
            }

            control.ItemsRender();
            control.Content = newValue as Layout<View>;
            control.UpdateChildrenLayout();
            control.InvalidateLayout();
        }

        private static void OnItemSourceChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = bindable as DataGridControl;
            if(control == null)
            {
                return;
            }

            var oldCollection = oldValue as INotifyCollectionChanged;
            if(oldCollection != null)
            {
                oldCollection.CollectionChanged -= control.OnCollectionChanged;
            }

            if(newValue == null)
            {
                return;
            }

            control.ItemsRender();

            var newCollection = newValue as INotifyCollectionChanged;
            if(newCollection != null)
            {
                newCollection.CollectionChanged += control.OnCollectionChanged;
            }

            control.UpdateChildrenLayout();
            control.InvalidateLayout();
        }

        private static void OnItemTemplateSelectorChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = bindable as DataGridControl;
            if(control == null)
            {
                return;
            }

            control.ItemsRender();
        }


        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if(e.Action == NotifyCollectionChangedAction.Reset)
            {
                ItemsPanel.Children.Clear();
                UpdateChildrenLayout();
                InvalidateLayout();
                return;
            }

            if(e.OldItems != null)
            {
                this.ItemsPanel.Children.RemoveAt(e.OldStartingIndex);
                this.UpdateChildrenLayout();
                this.InvalidateLayout();
            }

            var collection = this.ItemsSource as IList;
            if(e.NewItems == null || collection == null)
            {
                return;
            }

            foreach(var item in e.NewItems)
            {
                var template = this.ItemTemplateSelector != null
                    ? ItemTemplateSelector.SelectTemplate(item, null, collection.IndexOf(item))
                    : ItemTemplate;

                var content = template.CreateContent();

                View view;
                var cell = content as ViewCell;
                if(cell != null)
                {
                    view = cell.View;
                }
                else
                {
                    view = (View)content;
                }

                view.BindingContext = item;
                this.ItemsPanel.Children.Insert(collection.IndexOf(item), view);
            }

            this.UpdateChildrenLayout();
            this.InvalidateLayout();
        }


        private void ItemsRender()
        {
            this.ItemsPanel.Children.Clear();

            if(this.ItemsSource == null)
            {
                return;
            }

            var index = 0;
            foreach(var item in this.ItemsSource)
            {
                var template = this.ItemTemplateSelector != null
                    ? this.ItemTemplateSelector.SelectTemplate(item, null, index)
                    : this.ItemTemplate;

                var content = template.CreateContent();
                View view;
                var cell = content as ViewCell;
                if(cell != null)
                {
                    view = cell.View;
                }
                else
                {
                    view = (View)content;
                }

                try { view.BindingContext = item; }
                finally { this.ItemsPanel.Children.Add(view); }
                index++;
            }
        }
    }
}
