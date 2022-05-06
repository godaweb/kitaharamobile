using GoDaMobile.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    public class InventoryCheckPageItemViewModel : ViewModelBase
    {

        private static readonly Color EqualsCustomerColor = Color.FromHex("#9BC2E6");
        private static readonly Color EqualsInspectionColor = Color.FromHex("#FFFF00");
        private static readonly Color DirectDeliveryColor = Color.FromHex("#FFB7B7");
        private static readonly Color DifferentCustomerColor = Color.FromHex("#FF6666");
        public static Color differentCustomColor
        {
            get => DifferentCustomerColor;
        }

        /// <summary>
        ///     検品済で受注残があるとき
        /// </summary>
        private static readonly Color InspectedAndRemainingColor = Color.FromHex("#FF9933"); // オレンジ
        private Color shippingQtyTextColor = Color.Black;
        private Color shippingQtyBackgroundColor = Color.Transparent;
        private Color shippingQtyBorderColor = Color.Black;
        private bool firstItemTapped = true;
        private Color productBackGroundColor = Color.Yellow;
        public int chkcountup = 0, chkcountdown = 0; // 20200603

        /// <summary>
        ///     親モデル
        /// </summary>
        private InventoryCheckPageViewModel parent;

        /// <summary>
        ///     行背景色
        /// </summary>
        private Color backgroundColor = Color.FromHex("#87CEFA");

        private bool isReadOnly = true;


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        /// <param name="parent"></param>
        public InventoryCheckPageItemViewModel(InventoryCheckPageViewModel parent)
        {
            this.parent = parent;
        }

        /// <summary>
        ///     Tドラスタ指示書データ連番を取得または設定します。
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        ///     発注残を取得または設定します。
        /// </summary>
        //public int? PossibleNumber { get; set; }

        /// <summary>
        ///     在庫数を取得または設定します。
        /// </summary>
        public int? ResidualNumber { get; set; }

        /// <summary>
        ///     出荷可能数を取得または設定します。
        /// </summary>
        public int? Counting { get; set; }

        /// <summary>
        ///     受注数を取得または設定します。
        /// </summary>
        public int? NumberOfPurchase { get; set; }

        /// <summary>
        ///     出荷数を取得または設定します。
        /// </summary>
        public int? NumberOfOrder { get; set; }


        /// <summary>
        ///     最新発注を取得または設定します。
        /// </summary>
        //public int? NumberOfShipment { get; set; }

        public string OrderNo { get; set; }
        public string OrderLineNo { get; set; }



        private Color itemBackGroundColorNear = Color.White;
        private Color itemBackGroundColorFar = Color.White;
        private Color itemBackGroundColor = Color.White;
        private Color shippingQtyBackGroundColor = Color.White;

        public Color ShippingQtyBackGroungColor
        {
            set
            {
                shippingQtyBackGroundColor = value;
                ItemBackGroundColor = value;
                parent.BackgroundColor = ItemBackGroundColor;
                OnPropertyChanged();
            }
        }

        public Color ShippingQtyTextColor
        {
            get => shippingQtyTextColor;
            set
            {
                shippingQtyTextColor = value;
                OnPropertyChanged();
            }
        }
        public Color ShippingQtyBackgroundColor
        {
            get => shippingQtyBackgroundColor;
            set
            {
                shippingQtyBackgroundColor = value;
                OnPropertyChanged();
            }
        }
        public Color ShippingQtyBorderColor
        {
            get => shippingQtyBorderColor;
            set
            {
                shippingQtyBorderColor = value;
                OnPropertyChanged();
            }
        }
        public Color ProductBackGroundColor
        {
            set
            {
                ProductBackGroundColor = value;
                ItemBackGroundColor = value;
                parent.BackgroundColor = ItemBackGroundColor;
                OnPropertyChanged();
            }
        }
        public Color ProductBackgroundColor
        {
            get => productBackGroundColor;
            set
            {
                productBackGroundColor = value;
                OnPropertyChanged();
            }
        }
        public Color ItemBackGroundColor
        {
            get => itemBackGroundColor;
            set
            {
                // 引数は使わない
                itemBackGroundColor = itemBackGroundColorNear == Color.White ? itemBackGroundColorFar : itemBackGroundColorNear;
                OnPropertyChanged();
            }
        }
        public Color ItemBackGroundColorFar
        {
            set
            {
                itemBackGroundColorFar = value;
                ItemBackGroundColor = value;
                parent.BackgroundColor = ItemBackGroundColor;
                OnPropertyChanged();
            }
        }
        public Color ItemBackGroundColorNear
        {
            set
            {
                itemBackGroundColorNear = value;
                ItemBackGroundColor = value;
                parent.BackgroundColor = ItemBackGroundColor;
                OnPropertyChanged();
            }
        }


        private Color itemFrameColor = Color.White;
        public Color ItemFrameColor
        {
            get => itemFrameColor;
            set
            {
                itemFrameColor = value;
                parent.ItemFrameColor = value;
                OnPropertyChanged();
            }
        }
        public int NumberOfCheckedShippingQty { get; set; }
        /// <summary>
        ///     チェック状態
        /// </summary>
        private bool _checked;
        public bool Checked
        {
            get => _checked;
            set
            {
                _checked = value;
                OnCheckedChanged();
                OnPropertyChanged();
            }
        }
        public bool IsReadOnly
        {
            get => isReadOnly;
            set
            {
                isReadOnly = value;
                OnPropertyChanged();
            }
        }
        public int cou;
        public string UP;
        public int? numberofship;
        public int? NumberOfShipment
        {
            get => numberofship;
            set
            {
                numberofship = value;
                if (NumberOfOrder == numberofship && numberofship != 0)
                {
                    ItemBackGroundColorFar = Color.FromHex("#87CEFA");
                }
                else
                {
                    ItemBackGroundColorFar = Color.FromHex("#ffff00");
                }
                if (parent.BindbtnInvBackColor != Color.Red) //20200925
                {
                    //    PossibleNumber = PossibleNumber - NumberOfShipment;                   
                    //}
                    //else
                    //{
                    if (numberofship == 0)
                        PossibleNumber = (NumberOfPurchase - parent.OrderLogDayBefore) - parent.scancount;
                    else
                        PossibleNumber = (NumberOfPurchase - parent.OrderLogDayBefore) - parent.scancount;
                }
                OnPropertyChanged();
            }
        }
        public ICommand CountUpCommand
        {
            get => new Command(() =>
            {
                chkcountdown = 0;
                if (NumberOfOrder != NumberOfShipment)
                {
                    NumberOfShipment++;
                }
                else
                    NumberOfShipment = NumberOfOrder;
            });
        }
        public ICommand CountDownCommand
        {
            get => new Command(() =>
            {
                if (NumberOfShipment > 0)
                {
                    parent.scancount--;
                    chkcountup = 0;
                    chkcountdown++;
                    parent.ShippingQty_Count = 0;
                    parent.ShippingQty_Count_R = 0;
                    NumberOfShipment--;
                }
                if (chkcountdown == 2)// 20200603
                    NumberOfShipment = 0;
            });
        }
        public ICommand NumberOfShipChangedCommand
        {
            get => new Command((p) =>
            {
                try
                {
                    //parent.scancount = NumberOfOrder <= NumberOfShipment && numberofship != 0 ? parent.scancount + 1 : parent.scancount;                   
                    parent.scancount = NumberOfOrder >= NumberOfShipment && numberofship != 0 ? parent.scancount + 1 : parent.scancount; // 20200925
                    NumberOfShipment = NumberOfOrder < numberofship ? NumberOfOrder : numberofship;
                    if (parent.BindbtnInvBackColor == Color.Red) //20200925
                    {
                        PossibleNumber = parent.RowQty - NumberOfShipment;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
                OnPropertyChanged();
            });
        }
        protected virtual void OnCheckedChanged()
        {
            ItemBackGroundColorNear = Checked ? Color.FromHex("#FFB4AB") : Color.White;
        }

        public int? possibleNumber;
        public int? PossibleNumber
        {
            get => possibleNumber;
            set
            {
                possibleNumber = value;
                OnPropertyChanged();
            }
        }

    }
    public class InventoryCheckSaveItem
    {
        // To set save items
        public string JANCode { get; set; }
        public string CustomerCode { get; set; }
        public string StaffCode { get; set; }
        public string OrderNum { get; set; }
        public string OrderLine { get; set; }
        public int? NumberOfShipment { get; set; }
        //
    }
}
