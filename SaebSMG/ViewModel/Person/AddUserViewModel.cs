using SaebSMG.Model.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using System.Collections.Generic;

namespace SaebSMG.ViewModel
{
    public class AddUserViewModel : ViewModelBase
    {
        private readonly IUserReposirty _repository = new UserRepository();

        private int _id;
        private string _cc = string.Empty;
        private string _name = string.Empty;
        private string _lastName = string.Empty;
        private string _lastName2 = string.Empty;
        private string _phone = string.Empty;
        private string _address = string.Empty;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _role = "Bodeguero";
        private string _errorMessage = string.Empty;
        private bool _isUpdate;

        public List<string> Roles { get; } = new() { "Admin", "Bodeguero" };

        public string Cc
        {
            get => _cc;
            set { _cc = value; OnPropertyChanged(nameof(Cc)); RaiseCanSave(); }
        }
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
            set { _username = value; OnPropertyChanged(nameof(Username)); RaiseCanSave(); }
        }
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); RaiseCanSave(); }
        }
        public string Role
        {
            get => _role;
            set { _role = value; OnPropertyChanged(nameof(Role)); RaiseCanSave(); }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }
        public bool IsUpdate
        {
            get => _isUpdate;
            set
            {
                _isUpdate = value;
                OnPropertyChanged(nameof(IsUpdate));
                OnPropertyChanged(nameof(Title));
                OnPropertyChanged(nameof(IsCreate));
            }
        }
        public bool IsCreate => !_isUpdate;
        public string Title => IsUpdate ? "Actualizar usuario" : "Nuevo usuario";

        public System.Windows.Input.ICommand SaveCommand { get; }
        public System.Windows.Input.ICommand CancelCommand { get; }
        public System.Action<bool>? CloseAction { get; set; }

        public AddUserViewModel()
        {
            SaveCommand   = new ViewModelCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));
        }

        public void LoadFromUser(User user)
        {
            IsUpdate  = true;
            _id       = user.Id;
            Cc        = user.Cc;
            Name      = user.Name;
            LastName  = user.LastName;
            LastName2 = user.LastName2 ?? string.Empty;
            Phone     = user.Phone;
            Address   = user.Address;
            Username  = user.Username;
            Role      = user.Role;
        }

        private bool CanSave()
        {
            bool baseOk =
                !string.IsNullOrWhiteSpace(Cc) &&
                !string.IsNullOrWhiteSpace(Name) &&
                !string.IsNullOrWhiteSpace(LastName) &&
                !string.IsNullOrWhiteSpace(Phone) &&
                !string.IsNullOrWhiteSpace(Address) &&
                !string.IsNullOrWhiteSpace(Username) &&
                !string.IsNullOrWhiteSpace(Role);

            // La contraseña solo se exige al crear.
            return baseOk && (IsUpdate || !string.IsNullOrWhiteSpace(Password));
        }

        private void RaiseCanSave() =>
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();

        private void ExecuteSave()
        {
            var user = new User
            {
                Id        = _id,
                Cc        = Cc.Trim(),
                Name      = Name.Trim(),
                LastName  = LastName.Trim(),
                LastName2 = string.IsNullOrWhiteSpace(LastName2) ? null : LastName2.Trim(),
                Phone     = Phone.Trim(),
                Address   = Address.Trim(),
                Username  = Username.Trim(),
                Password  = Password,
                Role      = Role,
                CreationDate = System.DateTime.Now,
                IsActive  = true
            };

            Result result;
            if (IsUpdate)
            {
                result = _repository.Edit(user);
            }
            else
            {
                Result existResult = _repository.Exist(user.Username, out bool exists);
                if (existResult.Success && exists)
                {
                    ErrorMessage = "El nombre de usuario ya existe.";
                    return;
                }
                result = _repository.Add(user);
            }

            if (!result.Success) { ErrorMessage = result.Message; return; }
            CloseAction?.Invoke(true);
        }
    }
}
