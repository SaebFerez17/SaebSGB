using SaebSMG.ViewModel.Shipment;
using System.Windows;

namespace SaebSMG.View.Shipment
{
    public partial class ShipmentDetailDialog : Window
    {
        public ShipmentDetailDialog(ShipmentDetailViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };
        }
    }
}
