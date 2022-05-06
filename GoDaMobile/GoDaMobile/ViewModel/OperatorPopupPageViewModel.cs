using GoDaMobile.Controls;
using GoDaMobile.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;
using Rg.Plugins.Popup.Extensions;
using GoDaMobile.Data;
using System.Threading.Tasks;
using Rg.Plugins.Popup.Services;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     オペレーター選択ポップアップページ用ビューモデル
    /// </summary>
    public class OperatorPopupPageViewModel : PageViewModel<OperatorPopupPage>
    {
        /// <summary>
        ///     オペレーターコード
        /// </summary>
        private string operatorCode = string.Empty;


        /// <summary>
        ///     オペレーターコードが変更されたとき。
        /// </summary>
        public ICommand OperatorCodeTextChanged
        {
            get
            {
                return new Command(async () =>
                {
                    if (OperatorCode.Length == 2)
                    {
                        if (await CheckOperatorAsync())
                        {
                            if (PopupNavigation.Instance.PopupStack.Count > 0)
                            {
                                await Page.Navigation.PopPopupAsync();
                            }
                        }
                    }
                });
            }
        }

        /// <summary>
        ///     OKボタンがタップされたとき。
        /// </summary>
        public ICommand OkButtonTapped
        {
            get
            {
                return new Command(async (obj) =>
                {
                    if (await CheckOperatorAsync())
                    {
                        if (PopupNavigation.Instance.PopupStack.Count > 0)
                        {
                            await Page.Navigation.PopPopupAsync();
                        }
                    }
                    else
                    {
                        var entry = obj as DataGridEntry;
                        entry.Focus();
                        entry.CursorPosition = 0;
                        entry.SelectionLength = entry.Text.Length;
                    }
                });
            }
        }

        /// <summary>
        ///     ページが関連付けられたとき。
        /// </summary>
        protected override void OnBindPage()
        {
            Page.Appearing += async (s, e) =>
            {
                await Task.Run(() =>
                {
                    Task.Delay(600);
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        var entry = Page.FindByName("OperatorCodeEntry") as Entry;
                        entry.Focus();
                    });
                });
            };
        }

        /// <summary>
        ///     オペレーターコードを検索し結果をグローバル設定に設定する。
        /// </summary>
        /// <returns>該当オペレーターが見つかったかどうか</returns>
        private Task<bool> CheckOperatorAsync()
        {
            return Task.Run(() =>
            {
                if (OperatorCode.Length != 2)
                {
                    return false;
                }

                using (var connection = SqlServer.Connect())
                {
                    var table = connection.ExecuteQuery(
                        "SELECT * FROM Tオペレーターマスタ WHERE オペレーターコード = @CODE",
                        new SqlParameter("@CODE", OperatorCode)
                    );

                    if (table.Rows.Count == 1)
                    {
                        var row = table.Rows[0];
                        GlobalSettings.Instance.Operator = new OperatorViewModel()
                        {
                            Code = row["オペレーターコード"].ToString(),
                            Name = row["オペレーター名"].ToString(),
                        };
                        return true;
                    }
                }

                return false;
            });
        }


        /// <summary>
        ///     オペレーターコードを取得または設定します。
        /// </summary>
        public string OperatorCode
        {
            get { return operatorCode; }
            set
            {
                operatorCode = value;
                OnPropertyChanged();
            }
        }
    }
}
