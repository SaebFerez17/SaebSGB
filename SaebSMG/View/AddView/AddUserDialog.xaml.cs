// AddUserDialog.xaml.cs
using SaebSMG.ViewModel;
using System.Windows;

namespace SaebSMG.View.Dialogs
{
    public partial class AddUserDialog : Window
    {
        private readonly AddUserViewModel _viewModel;

        public AddUserDialog(AddUserViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            viewModel.CloseAction = success =>
            {
                DialogResult = success;
                Close();
            };
        }

        private void PwdBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PwdBox.Password;
        }
    }
}
