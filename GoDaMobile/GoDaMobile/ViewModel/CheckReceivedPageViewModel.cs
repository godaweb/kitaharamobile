using GoDaMobile.Data;
using GoDaMobile.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    ///// <summary>
    /////     検品済みデータ確認画面ビューモデル
    ///// </summary>
    //public class CheckReceivedPageViewModel : PageViewModel<CheckReceivedPage>
    //{
    //    /// <summary>
    //    ///     コンストラクタ。
    //    /// </summary>
    //    public CheckReceivedPageViewModel()
    //    {
    //    }


    //    /// <summary>
    //    ///     検品済みデータを取得し画面に出力する
    //    /// </summary>
    //    /// <param name="productCode"></param>
    //    public async void LoadReceivedList(string productCode)
    //    {
    //        var histories = await Sqlite.Instance.Get<PickingHistoryTable>().GetHistoriesAsync(DateTime.Now);
            
    //        Device.BeginInvokeOnMainThread(() =>
    //        {
    //            foreach (var history in histories)
    //            {
    //                var model = ConvertToModel(history);
    //                if (model != null)
    //                {
    //                    Items.Add(model);
    //                }
    //            }
    //        });
    //    }

    //    private CheckReceivedPageItemViewModel ConvertToModel(PickingHistoryItem item)
    //    {
    //        var model = new CheckReceivedPageItemViewModel()
    //        {
    //            OrderType = item.OrderType,
    //            ReceiveOrderNo = item.ReceiveOrderNo,
    //            ReceiveOrderLineNo = item.ReceiveOrderLineNo,
    //            PurchaseOrderNo = item.PurchaseOrderNo,
    //            PurchaseOrderLineNo = item.PurchaseOrderLineNo,
    //            NumberOfInspection = item.NumberOfInspection,
    //            OperatorCode = item.OperatorCode,
    //        };

    //        return model;
    //    }



    //    /// <summary>
    //    ///     明細
    //    /// </summary>
    //    public ObservableCollection<CheckReceivedPageItemViewModel> Items
    //    {
    //        get;
    //    }
    //    = new ObservableCollection<CheckReceivedPageItemViewModel>();
    //}
}
