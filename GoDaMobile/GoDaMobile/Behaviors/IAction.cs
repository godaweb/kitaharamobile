using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Behaviors
{
    public interface IAction
    {
        object BindingContext { get; set; }

        void Execute(object parameter);
    }
}
