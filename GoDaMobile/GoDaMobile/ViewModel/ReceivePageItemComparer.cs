using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.ViewModel
{
    class ReceivePageItemComparer : IComparer<ReceivePageItemViewModel>
    {
        public int Compare(ReceivePageItemViewModel x, ReceivePageItemViewModel y)
        {
            if (!x.PurchaseOrderNo.HasValue && !y.PurchaseOrderNo.HasValue)
            {
                return 0;
            }
            else if (!x.PurchaseOrderNo.HasValue)
            {
                return -1;
            }
            else if (!y.PurchaseOrderNo.HasValue)
            {
                return 1;
            }
            else if (x.PurchaseOrderNo < y.PurchaseOrderNo)
            {
                return -1;
            }
            else if (x.PurchaseOrderNo > y.PurchaseOrderNo)
            {
                return 1;
            }
            else
            {
                if (!x.PurchaseOrderLineNo.HasValue && !y.PurchaseOrderLineNo.HasValue)
                {
                    return 0;
                }
                else if (!x.PurchaseOrderLineNo.HasValue)
                {
                    return -1;
                }
                else if (!y.PurchaseOrderLineNo.HasValue)
                {
                    return 1;
                }
                else if (x.PurchaseOrderLineNo < y.PurchaseOrderLineNo)
                {
                    return -1;
                }
                else if (x.PurchaseOrderLineNo > y.PurchaseOrderLineNo)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}
