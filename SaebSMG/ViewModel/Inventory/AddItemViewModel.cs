using SaebSMG.Modelo.Inventory;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Inventory
{
    public class AddItemViewModel : ViewModelBase
    {
        private readonly ItemService _service = new();
        private readonly bool _isUpdate;

        // ── Fields ──────────────────────────────────────────────
        private string _code = string.Empty;
        private string _name = string.Empty;
        private string _weight = string.Empty;
        private string _minStock = "0";
        private EnumPresentation _selectedPresentation = EnumPresentation.Unidad;
        private string _errorMessage = string.Empty;

        // ── Properties ──────────────────────────────────────────
        public string Code
        {
            get => _code;
            set { _code = value; OnPropertyChanged(nameof(Code)); }
        }
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }
        public string Weight
        {
            get => _weight;
            set { _weight = value; OnPropertyChanged(nameof(Weight)); }
        }
        public string MinStock
        {
            get => _minStock;
            set { _minStock = value; OnPropertyChanged(nameof(MinStock)); }
        }
        public EnumPresentation SelectedPresentation
        {
            get => _selectedPresentation;
            set { _selectedPresentation = value; OnPropertyChanged(nameof(SelectedPresentation)); }
        }
        public ObservableCollection<EnumPresentation> Presentations { get; } =
            new(Enum.GetValues<EnumPresentation>());

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        public bool IsUpdate => _isUpdate;
        public string DialogTitle => _isUpdate ? "Editar artículo" : "Crear artículo";
        public string SaveButtonText => _isUpdate ? "Actualizar" : "Crear";
        public bool IsCodeReadOnly => _isUpdate;

        // ── Commands ────────────────────────────────────────────
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // ── CloseAction ─────────────────────────────────────────
        public Action<bool>? CloseAction { get; set; }

        // ── Constructors ────────────────────────────────────────
        public AddItemViewModel()
        {
            _isUpdate = false;
            SaveCommand = new ViewModelCommand(_ => Save());
            CancelCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));
        }

        public AddItemViewModel(Item item) : this()
        {
            _isUpdate = true;
            Code = item.Code.ToString();
            Name = item.Name;
            Weight = item.Weight.ToString();
            MinStock = item.MinStock.ToString();
            SelectedPresentation = item.Presentation;

            OnPropertyChanged(nameof(DialogTitle));
            OnPropertyChanged(nameof(SaveButtonText));
            OnPropertyChanged(nameof(IsCodeReadOnly));
        }

        // ── Save ────────────────────────────────────────────────
        private void Save()
        {
            if (!int.TryParse(Code, out int code) || code <= 0)
            { ErrorMessage = "Ingrese un código válido."; return; }
            if (string.IsNullOrWhiteSpace(Name))
            { ErrorMessage = "Ingrese un nombre."; return; }
            if (!decimal.TryParse(Weight, out decimal weight) || weight < 0)
            { ErrorMessage = "Ingrese un peso válido (formato: 00.00)."; return; }
            if (!decimal.TryParse(MinStock, out decimal minStock) || minStock < 0)
            { ErrorMessage = "Ingrese un stock mínimo válido."; return; }

            ErrorMessage = string.Empty;

            var item = new Item
            {
                Code = code,
                Name = Name,
                Weight = weight,
                MinStock = minStock,
                Presentation = SelectedPresentation,
                IsActive = true
            };

            Result result = _isUpdate ? _service.Update(item) : _service.Create(item);

            if (!result.Success)
            { ErrorMessage = result.Message; return; }

            CloseAction?.Invoke(true);
        }
    }
}
