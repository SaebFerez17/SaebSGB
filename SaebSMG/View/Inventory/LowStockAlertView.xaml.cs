using SaebSMG.ViewModel.Inventory;
using System.Windows.Controls;

namespace SaebSMG.View.Item
{
    public partial class LowStockAlertView : UserControl
    {
        public LowStockAlertView()
        {
            InitializeComponent();
            DataContextChanged += (_, e) =>
            {
                if (e.OldValue is LowStockAlertViewModel old)
                    old.OnCountChanged = null;
            };
        }
    }
}
