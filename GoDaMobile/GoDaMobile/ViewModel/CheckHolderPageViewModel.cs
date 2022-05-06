using GoDaMobile.Data;
using GoDaMobile.Data.Sql.Lite;
using GoDaMobile.Data.Sql.Server;
using GoDaMobile.Pages;
using GoDaMobile.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    /// <summary>
    ///     検品画面データモデル
    /// </summary>
    public class CheckHolderPageViewModel : PageViewModel<CheckHolderPage>
    {
        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        public CheckHolderPageViewModel()
        {
            Items = new ObservableCollection<CheckHolderPageItemViewModel>();
        }

        /// <summary>
        ///     オペレーター変更ボタンがタップされたとき。
        /// </summary>
        public ICommand ChangeOperator
        {
            get
            {
                return new Command(() =>
                {
                    var dialog = OperatorPopupPage.PushPopupAsync(Page.Navigation);
                });
            }
        }

        /// <summary>
        ///     確定ボタンタップ時
        /// </summary>
        public ICommand SendTapped
        {
            get
            {
                return new Command(() =>
                {
                    SendHolderItemsAsync((result) =>
                    {
                        if (result)
                        {
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                await Page.DisplayAlert("完了", "お疲れ様でした。\n検品OKです", "終了");
                                await Page.Navigation.PopAsync();
                            });
                        }
                    });
                });
            }
        }


        /// <summary>
        ///     保留データを取得し一覧に追加します。
        /// </summary>
        /// <returns></returns>
        public Task LoadHolderItemsAsync()
        {
            return Task.Run(async () =>
            {
                using (var connection = SqlServer.Connect())
                {
                    var models = new List<CheckHolderPageItemViewModel>();
                    var items = await Sqlite.Instance.Get<PickingHolderTable>().GetGroupItemsAsync();
                    foreach (var item in items)
                    {
                        CheckHolderPageItemViewModel model = null;
                        var type = item.GetOrderType();
                        switch (type)
                        {
                            case OrderType.Received:
                                model = Holder.LoadReceiveOrderItemDetails(connection, item);
                                break;
                            case OrderType.Purchase:
                                model = Holder.LoadPurchaseOrderItemDetails(connection, item);
                                break;
                            case OrderType.ReceivedAndPurchase:
                                model = Holder.LoadReceivedAndPurchaseItemDetails(connection, item);
                                break;
                        }

                        // 取得に成功したかチェック
                        if (model != null)
                        {
                            // 既に発注数と検品数が一致しているものは出力しない
                            if (model.MaxInspection == item.NumberOfInspection)
                            {
                                continue;
                            }

                            // 一覧になければ追加
                            if (!models.Contains(model))
                            {
                                model.NumberOfInspection = item.NumberOfInspection;
                                model.NumberOfCheckedInspection = model.NumberOfInspection;
                                models.Add(model);
                            }
                        }
                    }
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        // 一覧をクリア
                        Items.Clear();

                        // リストに追加表示
                        foreach (var model in models)
                        {
                            Items.Add(model);
                        }

                        var button = Page.FindByName<Button>("commit");
                        button.Focus();

                        if (Items.Count == 0)
                        {
                            SendTapped.Execute(null);
                        }
                    });
                }
            });
        }


        /// <summary>
        ///     保留データを確定（サーバーに送信）
        /// </summary>
        /// <param name="completed"></param>
        /// <returns></returns>
        public Task SendHolderItemsAsync(Action<bool> completed = null)
        {
            return Task.Run(async () =>
            {
                // 明細がない場合は特に何もせず完了
                if (Items.Count == 0)
                {
                    completed?.Invoke(true);
                    return;
                }

                var successed = false;
                try
                {
                    using (var connection = SqlServer.Connect())
                    {
                        try
                        {
                            connection.BeginTransaction();

                            foreach (var item in Items)
                            {
                                var result = false;
                                switch (item.OrderType)
                                {
                                    case OrderType.Received:
                                        result = Inspection.SendReceiveItem(connection, item);
                                        break;

                                    case OrderType.Purchase:
                                        result = Inspection.SendPurchaseItem(connection, item);
                                        break;

                                    case OrderType.ReceivedAndPurchase:
                                        result = Inspection.SendReceivedAndPurchaseItem(connection, item);
                                        break;
                                }
                                //if (item.PurchaseType == PickingHolderItemType.Received)
                                //{
                                //    result = Inspection.SendReceiveItem(connection, item);
                                //}
                                //else if (item.PurchaseType == PickingHolderItemType.Purchase)
                                //{
                                //    result = Inspection.SendPurchaseItem(connection, item);
                                //}

                                if (!result)
                                {
                                    throw new InvalidOperationException("検品数の登録に失敗しました");
                                }
                            }

                            var items = await Sqlite.Instance.Get<PickingHolderTable>().GetItemsAsync();
                            for (var i = items.Count - 1; i >= 0; i--)
                            {
                                await Sqlite.Instance.Get<PickingHolderTable>().DeleteItemAsync(items[i]);
                            }

                            connection.CommitTransaction();
                            successed = true;
                        }
                        catch (Exception ex)
                        {
                            connection.RollbackTransaction();

                            Device.BeginInvokeOnMainThread(() =>
                            {
                                Page.DisplayAlert("エラー", ex.Message, "OK");
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    completed?.Invoke(successed);
                }
            });
        }


        ///// <summary>
        /////     受注情報を取得
        ///// </summary>
        ///// <param name="receiveId"></param>
        ///// <returns></returns>
        //private DataRow QueryReceiveItem(ISqlServerConnection connection, int receiveId)
        //{
        //    var sql = "SELECT R.*, H.発注行番号 FROM T受注ファイル R";
        //    sql += " LEFT JOIN T発注ファイル AS H ON R.発注番号 = H.発注番号 AND R.受注行番号 = H.発注行番号";
        //    sql += " WHERE 受注連番 = @Id";

        //    var table = connection.ExecuteQuery(sql, new SqlParameter("@Id", receiveId));
        //    return table.Rows.Count == 1 ? table.Rows[0] : null;
        //}

        ///// <summary>
        /////     発注情報を取得
        ///// </summary>
        ///// <param name="purchaseId"></param>
        ///// <returns></returns>
        //private DataRow QueryPurchaseItem(ISqlServerConnection connection, int purchaseId)
        //{
        //    var sql = "SELECT * FROM T発注ファイル WHERE 発注連番 = @Id";
        //    var table = connection.ExecuteQuery(sql, new SqlParameter("@Id", purchaseId));
        //    return table.Rows.Count == 1 ? table.Rows[0] : null;
        //}


        /// <summary>
        ///     明細行
        /// </summary>
        public ObservableCollection<CheckHolderPageItemViewModel> Items
        {
            get;
        }
    }
}
