using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Behaviors
{
    public class EventTriggerBehavior : TriggerBehaviorBase<VisualElement>
    {
        public static readonly BindableProperty EventNameProperty =
            BindableProperty.Create(nameof(EventName), typeof(string), typeof(EventTriggerBehavior));

        private Delegate EventHandler { get; set; }

        private EventInfo EventInfo { get; set; }

        public string EventName
        {
            get { return (string)GetValue(EventNameProperty); }
            set { SetValue(EventNameProperty, value); }
        }

        protected override void OnAttachedTo(VisualElement bindable)
        {
            base.OnAttachedTo(bindable);

            if (string.IsNullOrEmpty(this.EventName))
            {
                return;
            }

            EventInfo = AssociatedObject.GetType().GetRuntimeEvent(EventName);
            if (EventInfo == null)
            {
                throw new InvalidOperationException($"{this.EventName} is not found.");
            }

            var methodInfo = typeof(EventTriggerBehavior).GetTypeInfo().GetDeclaredMethod(nameof(OnEvent));
            EventHandler = methodInfo.CreateDelegate(EventInfo.EventHandlerType, this);
            EventInfo.AddEventHandler(bindable, EventHandler);
        }

        protected override void OnDetachingFrom(VisualElement bindable)
        {
            base.OnDetachingFrom(bindable);

            EventInfo.RemoveEventHandler(bindable, EventHandler);
        }

        private void OnEvent(object sender, object e)
        {
            InvokeActions(e);
        }
    }
}
