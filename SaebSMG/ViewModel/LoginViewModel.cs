using SaebSMG.Repository.Person;
using SaebSMG.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel
{
    public class LoginViewModel : ViewModelBase
    {
        ///Fields
        private string _username;
        private SecureString _password;
        private string _errorMessage;
        private bool _isViewVisible=true;

        private IUserReposirty _userRepository;

        //Properties
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }
        public SecureString Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
        public bool IsViewVisible
        {
            get => _isViewVisible;
            set
            {
                _isViewVisible = value;
                OnPropertyChanged(nameof(IsViewVisible));
            }
        }

        //Comands
        public ICommand LoginCommand { get; }
        public ICommand RecoverPassword { get; }
        public ICommand ShowPassword { get; }
        public ICommand RememberPasswordCommand { get; }

        //Constructor
        public LoginViewModel()
        {
            _userRepository = new UserRepository();
            LoginCommand = new ViewModelCommand(ExecuteLoginCommand, CanExecuteLoginCommand);
            RecoverPassword = new ViewModelCommand(p => ExecuteRecoverPasswordCommand(Username));
        }

        private void ExecuteRecoverPasswordCommand(string Username)
        {
            bool isValidUser = _userRepository.AutenticateUser(new System.Net.NetworkCredential(Username, Password));
            if (isValidUser)
            {
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(Username), null);
                IsViewVisible = false;

            }
            else
            {
                ErrorMessage = "Usuario o contraseña incorrectos.";
            }
        }

        private bool CanExecuteLoginCommand(object? obj)
        {
            bool validateData;
            if(string.IsNullOrEmpty(Username) || Username.Length < 3 || Password == null || Password.Length < 3)
            {
                validateData = false;
            }
            else
            {
                validateData = true;
                ErrorMessage = string.Empty;
            }
            return validateData;
        }

        private void ExecuteLoginCommand(object? obj)
        {
            bool isValidUser = _userRepository.AutenticateUser(
                new System.Net.NetworkCredential(Username, Password));

            if (isValidUser)
            {
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(Username), null);
                IsViewVisible = false;
            }
            else
            {
                ErrorMessage = "Usuario o contraseña incorrectos.";
            }
        }
    }
}
