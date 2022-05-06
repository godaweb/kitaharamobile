using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace GoDaMobile
{
    [DataContract]
    public class GlobalSettings : ViewModelBase
    {
        private static GlobalSettings instance;

        private OperatorViewModel @operator;

        [IgnoreDataMember]
        public static GlobalSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSettings();
                }
                return instance;
            }
        }


        [IgnoreDataMember]
        public OperatorViewModel Operator
        {
            get { return @operator; }
            set
            {
                @operator = value;
                OnPropertyChanged();
            }
        }
    }
}
