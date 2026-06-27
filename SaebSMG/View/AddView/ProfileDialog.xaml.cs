// ProfileDialog.xaml.cs
using SaebSMG.ViewModel;
using System.Windows;

namespace SaebSMG.View.Dialogs
{
    public partial class ProfileDialog : Window
    {
        private readonly ProfileViewModel _viewModel;

        public ProfileDialog(ProfileViewModel viewModel)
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

        private void NewPwdBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.NewPassword = NewPwdBox.Password;
        }

        private void ConfirmPwdBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.ConfirmPassword = ConfirmPwdBox.Password;
        }
    }
}
