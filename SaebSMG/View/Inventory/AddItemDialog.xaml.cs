using SaebSMG.ViewModel.Inventory;
using System.Windows;

namespace SaebSMG.View.Item
{
    public partial class AddItemDialog : Window
    {
        public AddItemDialog(AddItemViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };
        }
    }
}
