using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.View.SupplierBill;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.SupplierBill
{
    public class SupplierBillViewModel : ViewModelBase
    {
        private readonly SupplierBillService _service = new();

        // ── Fields ──────────────────────────────────────────────
        private ObservableCollection<DataRowView> _items = new();
        private DataView? _dataView;
        private string _searchText = string.Empty;

        // ── Properties ──────────────────────────────────────────
        public ObservableCollection<DataRowView> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(nameof(Items)); }
        }
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); ApplyFilter(); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand CreateCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ClearCommand  { get; }

        // ── Constructor ─────────────────────────────────────────
        public SupplierBillViewModel()
        {
            CreateCommand = new ViewModelCommand(_ => ExecuteCreate());
            CancelCommand = new ViewModelCommand(obj => ExecuteCancel(obj), obj => obj != null);
            ClearCommand  = new ViewModelCommand(_ => SearchText = string.Empty);

            LoadData();
        }

        // ── Load ────────────────────────────────────────────────
        public void LoadData()
        {
            Result result = _service.GetAllWithDetails(out DataTable dt);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            _dataView = dt.DefaultView;
            ApplyFilter();
        }

        // ── Filter ───────────────────────────────────────────────
        private void ApplyFilter()
        {
            if (_dataView == null) return;

            _dataView.RowFilter = string.IsNullOrWhiteSpace(SearchText)
                ? string.Empty
                : $"Código LIKE '%{SearchText}%' OR Proveedor LIKE '%{SearchText}%' OR Ítem LIKE '%{SearchText}%'";

            Items = new ObservableCollection<DataRowView>(_dataView.Cast<DataRowView>());
        }

        // ── Actions ─────────────────────────────────────────────
        private void ExecuteCreate()
        {
            var vm = new AddSupplierBillViewModel();
            var dialog = new AddSupplierBillDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        private void ExecuteCancel(object? obj)
        {
            if (obj is not DataRowView row) return;

            int billId = (int)row["Id"];
            string code = row["Código"]?.ToString() ?? billId.ToString();

            var confirm = MessageBox.Show(
                $"Cancel supplier bill #{code}? This will revert the stock.",
                "Confirm cancellation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            Result result = _service.CancelWithDetails(billId);
            if (!result.Success)
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                LoadData();
        }
    }
}
