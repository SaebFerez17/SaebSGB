using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using System.Windows.Input;

namespace SaebSMG.ViewModel
{
    public class AddStoreViewModel : ViewModelBase
    {
        private readonly StoreRepository _repository = new();

        private string _name = string.Empty;
        private string _location = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isUpdate;
        private int _id;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); RaiseCanSave(); }
        }
        public string Location
        {
            get => _location;
            set { _location = value; OnPropertyChanged(nameof(Location)); RaiseCanSave(); }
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
        public string Title => IsUpdate ? "Actualizar bodega" : "Nueva bodega";

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public Action<bool>? CloseAction { get; set; }

        public AddStoreViewModel()
        {
            SaveCommand = new ViewModelCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));
        }

        public void LoadFromStore(Store store)
        {
            IsUpdate = true;
            _id = store.Id;
            Name = store.Name;
            Location = store.Location;
        }

        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(Location);

        private void RaiseCanSave() =>
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();

        private void ExecuteSave()
        {
            var store = new Store { Id = _id, Name = Name, Location = Location };
            Result result = IsUpdate ? _repository.Update(store) : _repository.Create(store);
            if (!result.Success) { ErrorMessage = result.Message; return; }
            CloseAction?.Invoke(true);
        }
    }
}