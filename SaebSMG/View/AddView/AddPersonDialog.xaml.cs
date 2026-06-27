using SaebSMG.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace SaebSMG.View.Dialogs
{
    public partial class AddPersonDialog : Window
    {


        public AddPersonDialog(AddPersonViewModel viewModel)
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
