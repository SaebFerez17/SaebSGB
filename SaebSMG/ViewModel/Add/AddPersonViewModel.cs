using SaebSMG.Modelo.Persona;
using SaebSMG.Tools;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel
{
    public abstract class AddPersonViewModel : ViewModelBase
    {
        // ── Fields ──────────────────────────────────────────────
        private string _cc = string.Empty;
        private string _name = string.Empty;
        private string _lastName = string.Empty;
        private string? _lastName2;
        private string _phone = string.Empty;
        private string _address = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isUpdate;

        // ── Properties ──────────────────────────────────────────
        public string Cc
        {
            get => _cc;
            set { _cc = value; OnPropertyChanged(nameof(Cc)); ValidateCanSave(); }
        }
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); ValidateCanSave(); }
        }
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); ValidateCanSave(); }
        }
        public string? LastName2
        {
            get => _lastName2;
            set { _lastName2 = value; OnPropertyChanged(nameof(LastName2)); }
        }
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(nameof(Phone)); ValidateCanSave(); }
        }
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); ValidateCanSave(); }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }
        public bool IsUpdate
        {
            get => _isUpdate;
            set { _isUpdate = value; OnPropertyChanged(nameof(IsUpdate)); OnPropertyChanged(nameof(Title)); }
        }
        public abstract string Title { get; }

        // ── Commands ────────────────────────────────────────────
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // ── Action para cerrar el dialog desde el ViewModel ─────
        public Action<bool>? CloseAction { get; set; }

        // ── Constructor ─────────────────────────────────────────
        protected AddPersonViewModel()
        {
            SaveCommand   = new ViewModelCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));
        }

        // ── Load para edición ───────────────────────────────────
        public virtual void LoadFromPerson(Person person)
        {
            IsUpdate  = true;
            Cc        = person.Cc;
            Name      = person.Name;
            LastName  = person.LastName;
            LastName2 = person.LastName2;
            Phone     = person.Phone;
            Address   = person.Address;
        }

        // ── Save ────────────────────────────────────────────────
        private void ExecuteSave()
        {
            Result result = Save();
            if (!result.Success)
            {
                ErrorMessage = result.Message;
                return;
            }
            CloseAction?.Invoke(true);
        }

        // ── Validation ──────────────────────────────────────────
        protected virtual bool CanSave() =>
            !string.IsNullOrWhiteSpace(Cc) &&
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(LastName) &&
            !string.IsNullOrWhiteSpace(Phone) &&
            !string.IsNullOrWhiteSpace(Address);

        private void ValidateCanSave() =>
            ((ViewModelCommand)SaveCommand).RaiseCanExecuteChanged();

        // ── Abstract ─────────────────────────────────────────────
        protected abstract Result Save();
    }
}
