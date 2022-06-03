using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace GoDaMobile.ViewModel
{
    public class EditShelfNumberItemViewModel : ViewModelBase
    {
        /// <summary>
        ///     得意先と同じとき
        /// </summary>
        private static readonly Color EqualsCustomerColor = Color.FromHex("#9BC2E6");

        /// <summary>
        ///     検品と同じとき
        /// </summary>
        private static readonly Color EqualsInspectionColor = Color.FromHex("#FFFF00");

        /// <summary>
        ///     直送のとき
        /// </summary>
        private static readonly Color DirectDeliveryColor = Color.FromHex("#FFB7B7");

        /// <summary>
        ///     得意先が異なるとき
        /// </summary>
        private static readonly Color DifferentCustomerColor = Color.FromHex("#FF6666"); // 赤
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
        private Color shippableQtyTextColor = Color.Black; // 20201103_1
        private Color calculatedQtyTextColor = Color.Black; // 20201103_1
        private Color storedqtyTextColor = Color.Black; // 20201221

        public int chkcountup = 0, chkcountdown = 0; // 20200603

        /// <summary>
        ///     親モデル
        /// </summary>
        private EditShelfNumberPageViewModel parent;

        /// <summary>
        ///     行背景色
        /// </summary>
        private Color backgroundColor = Color.FromHex("#87CEFA");

        /// <summary>
        ///     読み取り専用かどうか
        /// </summary>
        private bool isReadOnly = false;


        /// <summary>
        ///     コンストラクタ。
        /// </summary>
        /// <param name="parent"></param>
        public EditShelfNumberItemViewModel(EditShelfNumberPageViewModel parent)
        {
            this.parent = parent;
        }

        /// <summary>
        ///     Tドラスタ指示書データ連番を取得または設定します。
        /// </summary>
        public int RowId { get; set; }
     //   public string SaleCodeLabel { get; set; }  //20211207

        /// <summary>
        ///     発注残を取得または設定します。
        /// </summary>
        public int? OrderedResting { get; set; }

        /// <summary>
        ///     在庫数を取得または設定します。
        /// </summary>
        public int? StoredQty { get; set; }

        /// <summary>
        ///     出荷可能数を取得または設定します。
        /// </summary>
        public int? ShippableQty { get; set; }

        /// <summary>
        ///     受注数を取得または設定します。
        /// </summary>
        public int? OrderedQty { get; set; }

        /// <summary>
        ///     出荷数を取得または設定します。
        /// </summary>
        private int? shippingQty;
        public int? ShippingQty
        {
            get => shippingQty;
            set
            {
                shippingQty = value;
                /// 背景色調整
                if (OrderedQty == shippingQty)
                {
                    ItemBackGroundColorFar = Color.FromHex("#87CEFA");
                }
                else
                {
                    ItemBackGroundColorFar = Color.FromHex("#ffff00"); ;
                }
                OnPropertyChanged();
            }
        }

        /// <summary>
        ///     最新発注を取得または設定します。
        /// </summary>
        public string LatestOrderedQty { get; set; }

        /// <summary>
        ///     現在庫を取得または設定します。
        /// </summary>
        public int? StoredQtyRightNow { get; set; }

        /// <summary>
        ///     最新可能を取得または設定します。
        /// </summary>
        public string CalculatedQty { get; set; }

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

        public Color ShippableQtyTextColor  // 20201103_1
        {
            get => shippableQtyTextColor;
            set
            {
                //if (ShippableQty < 0)
                //    value = Color.Red;                
                shippableQtyTextColor = value;
                OnPropertyChanged();
            }
        }

        public Color CalculatedQtyTextColor     // 20201103_1
        {
            get => calculatedQtyTextColor;
            set
            {
                //if (CalculatedQty < 0)
                //    value = Color.Red;
                calculatedQtyTextColor = value;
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

        private Color inslabelbackcolor = Color.White; // 20201110
        public Color BackgroundColorInsLabel // 20201110
        {
            get => inslabelbackcolor;
            set
            {
                inslabelbackcolor = value;
                OnPropertyChanged();
            }
        }

        //private Color SaleCodeLabelColor = Color.White; // 20211207
        //public Color BackgroundColorSaleCodeLabel // 20211207
        //{
        //    get => SaleCodeLabelColor;
        //    set
        //    {
        //        SaleCodeLabelColor = value;
        //        OnPropertyChanged();
        //    }
        //}

        public Color StoredQtyTextColor // 20201221
        {
            get => storedqtyTextColor;
            set
            {
                storedqtyTextColor = value;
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

        private bool _checkedflag; // 20201103
        public bool CheckedFlag
        {
            get => _checkedflag;
            set
            {
                _checkedflag = value;
                OnPropertyChanged();

            }
        }

        private bool _isvisible = false;
        public bool IsVisibleflag
        {
            get => _isvisible;
            set
            {
                _isvisible = value;
                OnPropertyChanged();
            }

        }

        private string inspectedlabel = "";
        public string InspectedLabel
        {
            get => inspectedlabel;
            set
            {
                inspectedlabel = value;
                OnPropertyChanged();
            }
        }
        /// <summary>
        ///     検品数++
        /// </summary>
        public ICommand CountUpCommand // changed by TTW 20201028
        {
            get => new Command(() =>
            {
                var temp = shippingQty == null ? 1 : shippingQty + 1;
                // chkcountup++;
                // chkcountdown = 0;
                if (OrderedQty == null)
                    ShippingQty = 0;
                //else if (chkcountup == 2 && OrderedQty != null) // 20200603
                //    ShippingQty = OrderedQty;
                else
                    ShippingQty = OrderedQty < temp ? OrderedQty : temp;
                //20201110
                ShippingQtyBorderColor = ShippingQty > 0 ? Color.Red : Color.Black;
                ShippingQtyBackgroundColor = ShippingQty > 0 ? Color.Pink : Color.White;
                ShippingQtyTextColor = ShippingQty > 0 ? Color.Red : Color.Black;
                parent.nextclick = 0;
                parent.clickpre = 0;
                parent.btnExiclick = 0;
            });
        }

        /// <summary>
        ///     検品数--
        /// </summary>
        public ICommand CountDownCommand //changed by TTW 20201028
        {
            get => new Command(() =>
            {
                // 制限なし
                // ShippingQty = shippingQty == null ? -1 : shippingQty - 1;
                if (ShippingQty > 0)
                {
                    ShippingQty--;
                    parent.ShippingQty_Count_R--;//20201007
                                                 // chkcountup = 0; // 20200603
                                                 //chkcountdown++;// 20200603
                }
                //20201110
                ShippingQtyBorderColor = ShippingQty > 0 ? Color.Red : Color.Black;
                ShippingQtyBackgroundColor = ShippingQty > 0 ? Color.Pink : Color.White;
                ShippingQtyTextColor = ShippingQty > 0 ? Color.Red : Color.Black;
                parent.nextclick = 0;
                parent.clickpre = 0;
                parent.btnExiclick = 0;
                //if (chkcountdown == 2)// 20200603
                //  ShippingQty = 0;
            });
        }

        /// <summary>
        ///     検品数が変更されたとき。
        /// </summary>
        public ICommand ShippingQtyChangedCommand
        {
            get => new Command((p) =>
            {
                try
                {
                    var entry = (Xamarin.Forms.Entry)p;
                    var temp = int.Parse(entry.Text);
                    if (OrderedQty == null)
                        ShippingQty = 0;
                    else
                        ShippingQty = OrderedQty < temp ? OrderedQty : temp;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
                OnShippingQtyChanged();
            });
        }

        protected virtual void OnCheckedChanged()
        {
            ItemBackGroundColorNear = Checked ? Color.FromHex("#FFB4AB") : Color.White;
        }
        protected virtual void OnShippingQtyChanged()
        {
            ShippingQtyTextColor = (ShippingQty != 0)
                ? Color.Red : Color.Black;
            ShippingQtyBorderColor = (ShippingQty != 0 && ShippingQty != NumberOfCheckedShippingQty ? Color.Red : Color.Black);
            if (ShippingQty == 0 || ShippingQty != OrderedQty)
            {
                ShippingQtyBackgroundColor = Color.White;
                ProductBackgroundColor = Color.Yellow;
            }
            else if (ShippingQty == OrderedQty)
            {
                ProductBackgroundColor = Color.FromHex("#87CEFA");
                ShippingQtyBackgroundColor = Color.FromHex("#ffcccc");
            }
            else
            {
                ShippingQtyBackgroundColor = Color.FromHex("#ffcccc");
                //ShippingQtyBorderColor = (ShippingQty > 0 && ShippingQty != NumberOfCheckedShippingQty ? Color.Red : Color.Black);
            }
        }
    }
}
