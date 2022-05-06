using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    public abstract class PageViewModel<T> : ViewModelBase where T : Page
    {
        /// <summary>
        ///     関連付けられたビューページ
        /// </summary>
        private T page;


        /// <summary>
        ///     関連付けられたビューページを取得または設定します。
        /// </summary>
        public T Page
        {
            get { return page; }
            set
            {
                page = value;
                OnPropertyChanged();
                OnBindPage();
            }
        }

        /// <summary>
        ///     Pageプロパティに値が設定されたときに呼び出されます。
        /// </summary>
        protected virtual void OnBindPage()
        {
        }
    }
}
