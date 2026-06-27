using SaebSMG.ViewModel.SupplierBill;
using System.Windows.Controls;

namespace SaebSMG.View.SupplierBill
{
    public partial class SupplierBillView : UserControl
    {
        public SupplierBillView()
        {
            InitializeComponent();
            DataContext = new SupplierBillViewModel();
        }
    }
}
