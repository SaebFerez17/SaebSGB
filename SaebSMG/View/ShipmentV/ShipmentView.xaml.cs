using SaebSMG.ViewModel.Shipment;
using System.Windows.Controls;

namespace SaebSMG.View.Shipment
{
    public partial class ShipmentView : UserControl
    {
        public ShipmentView()
        {
            InitializeComponent();
            DataContext = new ShipmentViewModel();
        }
    }
}
