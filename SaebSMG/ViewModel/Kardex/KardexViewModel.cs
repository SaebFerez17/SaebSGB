using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Kardex;
using SaebSMG.Tools;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Kardex
{
    public class KardexViewModel : ViewModelBase
    {
        private readonly ItemMovementsRepository _repository = new();
        private readonly StoreRepository _storeRepository = new();

        // ── Fields ──────────────────────────────────────────────
        private DataView _movements = new();
        private string _searchText = string.Empty;
        private DateTime _dateFrom = DateTime.Today;
        private DateTime _dateTo = DateTime.Today;
        private bool _isAdvancedFilterVisible = false;
        private bool _showAll = false;
        private Store? _selectedStore;
        private string _selectedMovementType = "Cualquiera";
        private string _selectedOrigin = "Cualquiera";
        private ObservableCollection<Store> _stores = new();

        // ── Properties ──────────────────────────────────────────
        public DataView Movements
        {
            get => _movements;
            set { _movements = value; OnPropertyChanged(nameof(Movements)); }
        }
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); LoadData(); }
        }
        public DateTime DateFrom
        {
            get => _dateFrom;
            set { _dateFrom = value; OnPropertyChanged(nameof(DateFrom)); LoadData(); }
        }
        public DateTime DateTo
        {
            get => _dateTo;
            set { _dateTo = value; OnPropertyChanged(nameof(DateTo)); LoadData(); }
        }
        public bool IsAdvancedFilterVisible
        {
            get => _isAdvancedFilterVisible;
            set { _isAdvancedFilterVisible = value; OnPropertyChanged(nameof(IsAdvancedFilterVisible)); }
        }
        public bool ShowAll
        {
            get => _showAll;
            set { _showAll = value; OnPropertyChanged(nameof(ShowAll)); LoadData(); }
        }
        public Store? SelectedStore
        {
            get => _selectedStore;
            set { _selectedStore = value; OnPropertyChanged(nameof(SelectedStore)); LoadData(); }
        }
        public string SelectedMovementType
        {
            get => _selectedMovementType;
            set { _selectedMovementType = value; OnPropertyChanged(nameof(SelectedMovementType)); LoadData(); }
        }
        public string SelectedOrigin
        {
            get => _selectedOrigin;
            set { _selectedOrigin = value; OnPropertyChanged(nameof(SelectedOrigin)); LoadData(); }
        }
        public ObservableCollection<Store> Stores
        {
            get => _stores;
            set { _stores = value; OnPropertyChanged(nameof(Stores)); }
        }

        // Listas para ComboBox
        public List<string> MovementTypes { get; } = new() { "Cualquiera", "Entrada", "Salida" };
        public List<string> Origins { get; } = new()
        {
            "Cualquiera",
            "Envío Factura",
            "Factura Proveedor",
            "Cancelación Factura Proveedor"
        };

        // ── Commands ────────────────────────────────────────────
        public ICommand ClearFilterCommand { get; }
        public ICommand ToggleAdvancedFilterCommand { get; }

        // ── Constructor ─────────────────────────────────────────
        public KardexViewModel()
        {
            ClearFilterCommand = new ViewModelCommand(_ => ClearFilters());
            ToggleAdvancedFilterCommand = new ViewModelCommand(_ => IsAdvancedFilterVisible = !IsAdvancedFilterVisible);

            LoadStores();
            LoadData();
        }

        // ── Methods ─────────────────────────────────────────────
        private void LoadStores()
        {
            Result result = _storeRepository.GetAll(true, out List<Store> stores);
            if (result.Success)
            {
                var allOption = new Store { Id = -1, Name = "Todas" };
                Stores = new ObservableCollection<Store> { allOption };
                foreach (var s in stores)
                    Stores.Add(s);
                // Asignamos directo al campo para no disparar LoadData antes de tiempo
                _selectedStore = allOption;
                OnPropertyChanged(nameof(SelectedStore));
            }
        }

        private void LoadData()
        {
            DateTime? from = _showAll ? null : (DateTime?)DateFrom;
            DateTime? to = _showAll ? null : (DateTime?)DateTo.AddDays(1);

            Result result = _repository.GetAllWithDetailsFiltered(
                SearchText, from, to, out DataTable dt);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var rows = dt.AsEnumerable();

            if (SelectedMovementType != "Cualquiera")
                rows = rows.Where(r => r["Tipo"].ToString() == SelectedMovementType);

            if (SelectedStore != null && SelectedStore.Id != -1)
                rows = rows.Where(r => r["Bodega"].ToString() == SelectedStore.Name);

            if (SelectedOrigin != "Cualquiera")
                rows = rows.Where(r => r["Referencia"].ToString()!
                    .StartsWith(SelectedOrigin, StringComparison.OrdinalIgnoreCase));

            Movements = rows.Any()
                ? rows.CopyToDataTable().DefaultView
                : new DataTable().DefaultView;
        }

        private void ClearFilters()
        {
            _showAll = false;
            OnPropertyChanged(nameof(ShowAll));
            _searchText = string.Empty;
            OnPropertyChanged(nameof(SearchText));
            _dateFrom = DateTime.Today;
            OnPropertyChanged(nameof(DateFrom));
            _dateTo = DateTime.Today;
            OnPropertyChanged(nameof(DateTo));
            _selectedMovementType = "Cualquiera";
            OnPropertyChanged(nameof(SelectedMovementType));
            _selectedOrigin = "Cualquiera";
            OnPropertyChanged(nameof(SelectedOrigin));
            _selectedStore = Stores.FirstOrDefault();
            OnPropertyChanged(nameof(SelectedStore));
            IsAdvancedFilterVisible = false;
            LoadData();
        }
    }
}