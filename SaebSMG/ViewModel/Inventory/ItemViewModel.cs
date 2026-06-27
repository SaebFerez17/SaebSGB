using SaebSMG.Modelo.Inventory;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.View.Item;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Inventory
{
    public class ItemViewModel : ViewModelBase
    {
        private readonly ItemService _service = new();

        // ── Fields ──────────────────────────────────────────────
        private DataTable _dataTable;
        private ObservableCollection<DataRowView> _items = new();
        private string _searchText = string.Empty;
        private bool _isDeletedView = false;

        // ── Properties ──────────────────────────────────────────
        public DataTable DataTable
        {
            get => _dataTable;
            set { _dataTable = value; OnPropertyChanged(nameof(DataTable)); }
        }

        public ObservableCollection<DataRowView> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(nameof(Items)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); }
        }

        public bool IsDeletedView
        {
            get => _isDeletedView;
            set
            {
                _isDeletedView = value;
                OnPropertyChanged(nameof(IsDeletedView));
                OnPropertyChanged(nameof(ToggleText));
                LoadData();
            }
        }

        public string ToggleText => IsDeletedView ? "Ver activos" : "Ver eliminados";

        // ── Commands ────────────────────────────────────────────
        public ICommand SearchCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand CreateCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand ToggleActiveCommand { get; }
        public ICommand ToggleViewCommand { get; }

        // ── Event for view to regenerate columns ────────────────
        public event Action DataLoaded;

        // ── Constructor ─────────────────────────────────────────
        public ItemViewModel()
        {
            SearchCommand = new ViewModelCommand(_ => LoadData());
            ClearCommand = new ViewModelCommand(_ => { SearchText = string.Empty; LoadData(); });
            CreateCommand = new ViewModelCommand(_ => ExecuteCreate());
            EditCommand = new ViewModelCommand(obj => ExecuteEdit(obj), obj => obj != null);
            ToggleActiveCommand = new ViewModelCommand(obj => ExecuteToggleActive(obj), obj => obj != null);
            ToggleViewCommand = new ViewModelCommand(_ => IsDeletedView = !IsDeletedView);

            LoadData();
        }

        // ── Load ────────────────────────────────────────────────
        public void LoadData()
        {
            Result result = _service.SearchWithStock(SearchText, IsDeletedView, out DataTable dt);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DataTable = dt;
            Items = new ObservableCollection<DataRowView>(dt.DefaultView.Cast<DataRowView>());
            DataLoaded?.Invoke();
        }

        // ── Actions ─────────────────────────────────────────────
        private void ExecuteCreate()
        {
            var vm = new AddItemViewModel();
            var dialog = new AddItemDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        private void ExecuteEdit(object? obj)
        {
            if (obj is not DataRowView row) return;

            int code = Convert.ToInt32(row["Código"]);
            string name = row["Nombre"]?.ToString() ?? "";
            decimal weight = Convert.ToDecimal(row["Peso / kg"]);
            string presentationStr = row["Presentación"]?.ToString() ?? "Unidad";
            decimal minStock = Convert.ToDecimal(row["MinStock"]);

            var item = new Modelo.Inventory.Item
            {
                Code = code,
                Name = name,
                Weight = weight,
                Presentation = Enum.TryParse<Tools.Enums.EnumPresentation>(presentationStr, out var p) ? p : 0,
                MinStock = minStock
            };

            var vm = new AddItemViewModel(item);
            var dialog = new AddItemDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        private void ExecuteToggleActive(object? obj)
        {
            if (obj is not DataRowView row) return;

            int code = Convert.ToInt32(row["Código"]);
            string name = row["Nombre"]?.ToString() ?? "";

            _service.GetAll(null, out List<Modelo.Inventory.Item> allItems);
            var item = allItems.FirstOrDefault(i => i.Code == code);
            if (item == null) return;

            if (IsDeletedView)
            {
                var confirm = MessageBox.Show(
                    $"¿Activar el ítem '{name}'?",
                    "Confirmar activación",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;

                Result result = _service.Activate(item);
                if (!result.Success)
                    MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                else LoadData();
            }
            else
            {
                var confirm = MessageBox.Show(
                    $"¿Desactivar el ítem '{name}'?",
                    "Confirmar desactivación",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (confirm != MessageBoxResult.Yes) return;

                Result result = _service.Deactivate(item);
                if (!result.Success)
                    MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                else LoadData();
            }
        }

        // ── Get store column names (for color formatting) ────────
        public List<string> GetStoreColumns()
        {
            if (DataTable == null) return new List<string>();

            var fixedCols = new[] { "Código", "Nombre", "Peso / kg", "Presentación", "Total", "MinStock" };
            return DataTable.Columns.Cast<DataColumn>()
                .Select(c => c.ColumnName)
                .Where(n => !fixedCols.Contains(n))
                .ToList();
        }
    }
}
