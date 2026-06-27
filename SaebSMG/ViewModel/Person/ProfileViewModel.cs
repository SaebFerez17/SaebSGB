using SaebSMG.Model.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using System.Threading;

namespace SaebSMG.ViewModel
{
    public class ProfileViewModel : ViewModelBase
    {
        private readonly IUserReposirty _repository = new UserRepository();
        private int _id;

        private string _name = string.Empty;
        private string _lastName = string.Empty;
        private string _lastName2 = string.Empty;
        private string _phone = string.Empty;
        private string _address = string.Empty;
        private string _username = string.Empty;
        private string _role = string.Empty;
        private string _newPassword = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); RaiseCanSave(); }
        }
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); RaiseCanSave(); }
        }
        public string LastName2
        {
            get => _lastName2;
            set { _lastName2 = value; OnPropertyChanged(nameof(LastName2)); }
        }
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(nameof(Phone)); RaiseCanSave(); }
        }
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); RaiseCanSave(); }
        }
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }
        public string Role
        {
            get => _role;
            set { _role = value; OnPropertyChanged(nameof(Role)); }
        }
        public string NewPassword
        {
            get => _newPassword;
            set { _newPassword = value; OnPropertyChanged(nameof(NewPassword)); }
        }
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { _confirmPassword = value; OnPropertyChanged(nameof(ConfirmPassword)); }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        public System.Windows.Input.ICommand SaveCommand { get; }
        public System.Windows.Input.ICommand CancelCommand { get; }
        public System.Action<bool>? CloseAction { get; set; }

        public ProfileViewModel()
        {
            SaveCommand   = new ViewModelCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));
            LoadCurrentUser();
        }

        private void LoadCurrentUser()
        {
            string? username = Thread.CurrentPrincipal?.Identity?.Name;
            if (string.IsNullOrEmpty(username)) return;

            Result result = _repository.GetByUsername(username, out User user);
            if (!result.Success || user == null) return;

            _id       = user.Id;
            Name      = user.Name;
            LastName  = user.LastName;
            LastName2 = user.LastName2 ?? string.Empty;
            Phone     = user.Phone;
            Address   = user.Address;
            Username  = user.Username;
            Role      = user.Role;
        }

        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(LastName) &&
            !string.IsNullOrWhiteSpace(Phone) &&
            !string.IsNullOrWhiteSpace(Address);

        private void RaiseCanSave() =>
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();

        private void ExecuteSave()
        {
            var user = new User
            {
                Id        = _id,
                Name      = Name.Trim(),
                LastName  = LastName.Trim(),
                LastName2 = string.IsNullOrWhiteSpace(LastName2) ? null : LastName2.Trim(),
                Phone     = Phone.Trim(),
                Address   = Address.Trim(),
                Username  = Username,
                Role      = Role
            };

            Result result = _repository.Edit(user);
            if (!result.Success) { ErrorMessage = result.Message; return; }

            // Cambio de contraseña opcional.
            if (!string.IsNullOrWhiteSpace(NewPassword) || !string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                if (NewPassword.Length < 3)
                {
                    ErrorMessage = "La contraseña debe tener al menos 3 caracteres.";
                    return;
                }
                if (NewPassword != ConfirmPassword)
                {
                    ErrorMessage = "Las contraseñas no coinciden.";
                    return;
                }

                Result pwdResult = _repository.UpdatePassword(_id, PasswordHasher.Hash(NewPassword));
                if (!pwdResult.Success) { ErrorMessage = pwdResult.Message; return; }
            }

            CloseAction?.Invoke(true);
        }
    }
}
