using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Behaviors
{
    [ContentProperty("Actions")]
    public class TriggerBehaviorBase<T> : BehaviorBase<T> where T : BindableObject
    {
        public ICollection<IAction> Actions { get; } = new List<IAction>();

        protected void InvokeActions(object parameter)
        {
            foreach (var action in this.Actions)
            {
                action.Execute(parameter);
            }
        }

        protected override void OnAttachedTo(T bindable)
        {
            base.OnAttachedTo(bindable);

            foreach (var action in this.Actions)
            {
                action.BindingContext = this.BindingContext;
            }
        }

        protected override void OnDetachingFrom(T bindable)
        {
            base.OnDetachingFrom(bindable);

            foreach (var action in this.Actions)
            {
                action.BindingContext = null;
            }
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            foreach (var action in this.Actions)
            {
                action.BindingContext = this.BindingContext;
            }
        }
    }
}
