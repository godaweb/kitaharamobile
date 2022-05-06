using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Services
{
    public interface IApplicationService
    {
        /// <summary>
        ///     アイドル時間が経過したときに発生します。
        /// </summary>
        event EventHandler<EventArgs> IdleTimeout;

        /// <summary>
        ///     アプリケーションを終了します。
        /// </summary>
        void Exit();

        /// <summary>
        ///     アプリケーションがショートカットで起動されたときのキー文字列を取得します。
        /// </summary>
        string ShortcutKey
        {
            get;
        }
    }
}
