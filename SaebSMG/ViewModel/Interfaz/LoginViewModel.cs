using SaebSMG.Model.Persona;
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

        //Constructor
        public LoginViewModel()
        {
            _userRepository = new UserRepository();
            LoginCommand = new ViewModelCommand(ExecuteLoginCommand, CanExecuteLoginCommand);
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
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(Username), GetRoles(Username));
                IsViewVisible = false;
            }
            else
            {
                ErrorMessage = "Usuario o contraseña incorrectos.";
            }
        }

        private string[] GetRoles(string username)
        {
            if (_userRepository.GetByUsername(username, out User user).Success && user != null && !string.IsNullOrEmpty(user.Role))
                return new[] { user.Role };
            return Array.Empty<string>();
        }
    }
}
