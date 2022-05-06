using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;
using System.Runtime.Serialization;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     ViewModelの基本クラス。INotifyPropertyChangedの実装を提供します。
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        ///     プロパティの変更があったときに発行されます。
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;


        /// <summary>
        ///     グローバル設定を取得します。
        /// </summary>
        [IgnoreDataMember]
        public GlobalSettings Settings
        {
            get { return GlobalSettings.Instance; }
        }


        /// <summary>
        ///     PropertyChanged イベントを発行します。
        /// </summary>
        /// <param name="propertyName">プロパティ名</param>
        protected virtual void OnPropertyChanged([CallerMemberName]string propertyName = "")
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
