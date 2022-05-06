using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.ViewModel
{
    public class OperatorViewModel : ViewModelBase
    {
        private string code;
        private string name;


        public string Code
        {
            get { return code; }
            set
            {
                code = value;
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }
    }
}
