using SaebSMG.ViewModel.Bill;
using System.Windows;

namespace SaebSMG.View.Bill
{
    public partial class OpenBillDialog : Window
    {
        public OpenBillDialog(OpenBillViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };
            viewModel.Closed += () => { DialogResult = true; Close(); };
        }
    }
}
