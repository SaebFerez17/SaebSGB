// AddSupplierDialog.xaml.cs
using SaebSMG.ViewModel;
using System.Windows;

namespace SaebSMG.View.Dialogs
{
    public partial class AddSupplierDialog : Window
    {
        public AddSupplierDialog(AddSupplierViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success =>
            {
                DialogResult = success;
                Close();
            };
        }
    }
}
