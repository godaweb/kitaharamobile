using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace GoDaMobile.Pages
{
    public class AwaitableContentPage<T> : ContentPage
    {
        private TaskCompletionSource<T> tcs;

        protected T pageResult;


        public Task<T> PageClosedTask
        {
            get => tcs.Task;
        }


        public AwaitableContentPage()
        {
            tcs = new TaskCompletionSource<T>();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            //tcs.SetResult(pageResult);
        }
    }
}
