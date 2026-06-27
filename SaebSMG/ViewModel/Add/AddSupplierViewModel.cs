using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;

namespace SaebSMG.ViewModel
{
    public class AddSupplierViewModel : ViewModelBase
    {
        private readonly SupplierRepository _repository = new();

        private string _nit = string.Empty;
        private string _name = string.Empty;
        private string _address = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isUpdate;

        public string Nit
        {
            get => _nit;
            set { _nit = value; OnPropertyChanged(nameof(Nit)); RaiseCanSave(); }
        }
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); RaiseCanSave(); }
        }
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); RaiseCanSave(); }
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
        public string Title => IsUpdate ? "Actualizar proveedor" : "Nuevo proveedor";

        public System.Windows.Input.ICommand SaveCommand { get; }
        public System.Windows.Input.ICommand CancelCommand { get; }
        public Action<bool>? CloseAction { get; set; }

        public AddSupplierViewModel()
        {
            SaveCommand   = new ViewModelCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));
        }

        public void LoadFromSupplier(Supplier supplier)
        {
            IsUpdate = true;
            Nit      = supplier.Nit.ToString();
            Name     = supplier.Name;
            Address  = supplier.Address;
        }

        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(Nit) &&
            int.TryParse(Nit, out _) &&
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(Address);

        private void RaiseCanSave() =>
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();

        private void ExecuteSave()
        {
            if (!int.TryParse(Nit, out int nit))
            {
                ErrorMessage = "El NIT debe ser un número válido.";
                return;
            }
            var supplier = new Supplier(Address, Name, nit);
            Result result = IsUpdate ? _repository.Update(supplier) : _repository.Create(supplier);
            if (!result.Success) { ErrorMessage = result.Message; return; }
            CloseAction?.Invoke(true);
        }
    }
}
