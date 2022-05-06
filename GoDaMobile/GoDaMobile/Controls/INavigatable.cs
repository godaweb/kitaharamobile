using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Controls
{
    public interface INavigatable
    {
        void OnNavigatedTo(NavigatableEventArgs e);
        void OnNavigatedFrom(NavigatableEventArgs e);

        void OnEntry();
        void OnExit();
        void OnDestroy();
    }
}
