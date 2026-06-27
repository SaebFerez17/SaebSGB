using SaebSMG.ViewModel.Shipment;
using System.Windows;

namespace SaebSMG.View.Shipment
{
    public partial class AddShipmentDialog : Window
    {
        public AddShipmentDialog(AddShipmentViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };
        }
    }
}
