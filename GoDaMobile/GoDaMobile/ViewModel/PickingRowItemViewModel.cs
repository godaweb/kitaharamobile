using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.ViewModel
{
    public class PickingRowItemViewModel : ViewModelBase
    {
        private string rproductcode;// 20210226
        private string rproductname;
        private PickingPageViewModel parent;
        public PickingRowItemViewModel(PickingPageViewModel parent)
        {
            this.parent = parent;
        }
        public string RProductCode
        {
            get => rproductcode;
            set
            {
                rproductcode = value;
                OnPropertyChanged();
            }
        } // 20210226
        public string RProductName
        {
            get => rproductname;
            set
            {
                rproductname = value;
                OnPropertyChanged();
            }
        }
        private bool _checked;
        public bool Checked
        {
            get => _checked;
            set
            {
                _checked = value;
                OnPropertyChanged();
            }
        }

        private string arrivalflag; // 20210301
        public string ArrivalFlag
        {
            get => arrivalflag;
            set
            {
                arrivalflag = value;
                OnPropertyChanged();
            }
        }

    }
}

