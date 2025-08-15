using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GoDaMobile.ViewModel
{
    public class ProductInquiryItemViewModel : ViewModelBase
    {
        private ProductInquiryPageViewModel parent;

        public ProductInquiryItemViewModel(ProductInquiryPageViewModel parent)
        {
            this.parent = parent;
        }

        public string CustomerName { get; set; }
        public string AnswerName { get; set; }
        public string OrderDate { get; set; }
        public string CustomerCD { get; set; }
        public string StaffCode { get; set; }
        public string Answerduedate { get; set; }
        public string Departure { get; set; }
        public int OrderReceived { get; set; }
        public int Shipping { get; set; }
        public int ReceiveBalance { get; set; }
        public string OrderClass { get; set; }
        public string SaleMark { get; set; }

    }
}
