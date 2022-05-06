using GoDaMobile.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Behaviors
{
    public class NavigationBehavior : Behavior<NavigationPage>
    {
        private NavigationPage navigationPage;


        protected override void OnAttachedTo(NavigationPage navigationPage)
        {
            base.OnAttachedTo(navigationPage);

            this.navigationPage = navigationPage;
            this.navigationPage.Popped += OnPopped;
        }

        protected override void OnDetachingFrom(NavigationPage navigationPage)
        {
            base.OnDetachingFrom(navigationPage);

            this.navigationPage.Popped -= OnPopped;
        }

        private void OnPopped(object sender, NavigationEventArgs e)
        {
            (this.navigationPage.CurrentPage as INavigatable)?.OnEntry();
            (e.Page as INavigatable)?.OnDestroy();
        }
    }
}
