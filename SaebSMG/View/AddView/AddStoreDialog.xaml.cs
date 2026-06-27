using SaebSMG.ViewModel;
using System.Windows;

namespace SaebSMG.View.Dialogs
{
    public partial class AddStoreDialog : Window
    {
        public AddStoreDialog(AddStoreViewModel viewModel)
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
