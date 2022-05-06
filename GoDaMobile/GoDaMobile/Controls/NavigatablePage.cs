using GoDaMobile.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific.AppCompat;

namespace GoDaMobile.Controls
{
    public class NavigatablePage : Xamarin.Forms.NavigationPage
    {
        public NavigatablePage()
        {
            HookEvents();

            On<Android>().SetBarHeight(55);
        }

        public NavigatablePage(Page page)
            : base(page)
        {
            HookEvents();

            

            On<Android>().SetBarHeight(50);
        }

        private void HookEvents()
        {
            //Pushed += OnPushed;
            //Popped += OnPopped;
            //PoppedToRoot += OnPoppedToRoot;
        }


        public static Task PushModalAsync(Page from, Page to)
        {
            return Task.Run(() =>
            {
                (to as INavigatable)?.OnEntry();
                from.Navigation.PushModalAsync(to);
                (from as INavigatable)?.OnExit();

                switch(to)
                {
                    case Xamarin.Forms.NavigationPage navigationPage:
                        navigationPage.Behaviors.Add(new NavigationBehavior());
                        break;
                }
            });
        }

        public static Task PushAsync(Page from, Page to)
        {
            return Task.Run(() =>
            {
                (to as INavigatable)?.OnEntry();
                from.Navigation.PushAsync(to);
                (from as INavigatable)?.OnExit();

                switch (to)
                {
                    case Xamarin.Forms.NavigationPage navigationPage:
                        navigationPage.Behaviors.Add(new NavigationBehavior());
                        break;
                }
            });
        }

        public static async Task PopModalAsync(Page from, Page to)
        {
            if (from.Navigation.ModalStack[from.Navigation.ModalStack.Count - 1] is INavigatable entry)
            {
                entry.OnEntry();
            }

            await from.Navigation.PopModalAsync();
        }




        private void OnPushed(object sender, Xamarin.Forms.NavigationEventArgs e)
        {
            var previousPage = Navigation.NavigationStack[0];

            if(Navigation.NavigationStack.Count > 2)
            {
                previousPage = Navigation.NavigationStack[Navigation.NavigationStack.Count - 2];
            }

            if(previousPage is INavigatable previous)
            {
                previous.OnNavigatedFrom(new NavigatableEventArgs(e.Page, NavigationMode.New));
            }
            if(e.Page is INavigatable next)
            {
                next.OnNavigatedTo(new NavigatableEventArgs(previousPage, NavigationMode.New));
            }
        }

        private void OnPopped(object sender, Xamarin.Forms.NavigationEventArgs e)
        {
            (CurrentPage as INavigatable)?.OnEntry();
            (e.Page as INavigatable)?.OnDestroy();


            var newTopPage = Navigation.NavigationStack[Navigation.NavigationStack.Count - 1];

            if(Device.RuntimePlatform == Device.iOS)
            {
                newTopPage = Navigation.NavigationStack[Navigation.NavigationStack.Count - 2];
            }

            if(e.Page is INavigatable previous)
            {
                previous.OnNavigatedFrom(new NavigatableEventArgs(newTopPage, NavigationMode.Back));
            }

            if(Navigation.NavigationStack.Count > 0)
            {
                if(newTopPage is INavigatable next)
                {
                    next.OnNavigatedTo(new NavigatableEventArgs(e.Page, NavigationMode.Back));
                }
            }
        }

        private void OnPoppedToRoot(object sender, Xamarin.Forms.NavigationEventArgs e)
        {
            if(e.Page is INavigatable previous)
            {
                previous.OnNavigatedFrom(new NavigatableEventArgs(e.Page, NavigationMode.Back));
            }

            if(Navigation.NavigationStack.Count > 0)
            {
                if(Navigation.NavigationStack[0] is INavigatable next)
                {
                    next.OnNavigatedTo(new NavigatableEventArgs(e.Page, NavigationMode.Back));
                }
            }
        }
    }
}
