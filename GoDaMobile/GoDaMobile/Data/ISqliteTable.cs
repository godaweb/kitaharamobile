using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    public interface ISqliteTable
    {
        /// <summary>
        ///     テーブル名を取得します。
        /// </summary>
        string Name
        {
            get;
        }
    }
}
