using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GoDaMobile.ViewModel
{
    public class ScanPageItemViewModel : ViewModelBase
    {
        private ScanPageViewModel parent;
        private Color saleInspectionBorderColor = Color.Black;
        private Color entranceExamBorderColor = Color.Black;
        private Color entranceExamBackgroundColor = Color.White;
        private Color backgroundcolor = Color.White;

        public ScanPageItemViewModel(ScanPageViewModel parent)
        {
            this.parent = parent;
        }
        
        public string ManufactureName { get; set; }
        public string ManufacturePartNum { get; set; }
        public int? NumberOfPurchase { get; set; }
        public int? EntranceExam { get; set; }
        public int? EntranceExamOld { get; set; }
        public int? SaleInspection { get; set; }
        public int? SaleInspectionOld { get; set; }
        public string ProductName { get; set; }
        public string PersonInCharge { get; set; }
        public string CustomerName { get; set; }
        public string OrderNumber { get; set; }
        public string OperatorCode { get; set; }
        public string CustomerCode { get; set; }
        public string StaffCode { get; set; }
        public string OrderLineNumber { get; set; }
        public string OrderNum { get; set; }
        public string OrderNum1 { get; set; }
        public string Ordernumber1 { get; set; }
        public string NumofOrder { get; set; }

        public string Flg1 { get; set; }
        public string Flg2 { get; set; }
        public string SerialNo { get; set; } // 20200804

        private bool isdisable = false;
        public Color SaleInspectionBorderColor
        {
            get => saleInspectionBorderColor;
            set
            {
                saleInspectionBorderColor = value;
                OnPropertyChanged();
            }
        }

        public Color EntranceExamBorderColor
        {
            get => entranceExamBorderColor;
            set
            {
                entranceExamBorderColor = value;
                OnPropertyChanged();
            }
        }
        public Color EntranceExamBackgroundColor
        {
            get => entranceExamBackgroundColor;
            set
            {
                entranceExamBackgroundColor = value;
                OnPropertyChanged();
            }
        }

        public Color BackGroundColor
        {
            get => backgroundcolor;
            set
            {
                backgroundcolor = value;
                OnPropertyChanged();
            }
        }
        public bool Isdisable
        {
            get => isdisable;
            set
            {
                isdisable = value;
                OnPropertyChanged();
            }
        }

    }
}
