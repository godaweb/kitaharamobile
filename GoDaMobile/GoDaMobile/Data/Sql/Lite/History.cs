using GoDaMobile.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile.Data.Sql.Lite
{
    public static class History
    {
        /// <summary>
        ///     検品履歴を保存する
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static Task SaveToHistoryAsync(ReceivePageItemViewModel model, string productCode)
        {
            return Task.Run(async () =>
            {
                var item = new PickingHistoryItem()
                {
                    OrderType = model.Type,
                    OrderId = model.Id,
                    OperatorCode = GlobalSettings.Instance.Operator.Code,
                    ProductCode = productCode,
                    ReceiveOrderNo = model.ReceiveOrderNo,
                    ReceiveOrderLineNo = model.ReceiveOrderLineNo,
                    PurchaseOrderNo = model.PurchaseOrderNo,
                    PurchaseOrderLineNo = model.PurchaseOrderLineNo,
                    NumberOfInspection = model.NumberOfInspection,
                    Timestamp = DateTime.Now,
                };
                await Sqlite.Instance.Get<PickingHistoryTable>().InsertAsync(item);
            });
        }
    }
}
