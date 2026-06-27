using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.View.Shipment;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Shipment
{
    public class ShipmentViewModel : ViewModelBase
    {
        private readonly ShipmentService _service = new();

        // ── Fields ──────────────────────────────────────────────
        private int _selectedTabIndex = 0;
        private ObservableCollection<DataRowView> _pendingItems = new();
        private ObservableCollection<DataRowView> _historyItems = new();
        private DataView? _historyDataView;
        private DateTime? _fromDate;
        private DateTime? _toDate;
        private string _searchText = string.Empty;

        // ── Properties ──────────────────────────────────────────
        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                _selectedTabIndex = value;
                OnPropertyChanged(nameof(SelectedTabIndex));
                OnPropertyChanged(nameof(IsPendingTab));
                OnPropertyChanged(nameof(IsHistoryTab));
                if (value == 0) LoadPending();
                else LoadHistory();
            }
        }

        public bool IsPendingTab => _selectedTabIndex == 0;
        public bool IsHistoryTab => _selectedTabIndex == 1;

        public ObservableCollection<DataRowView> PendingItems
        {
            get => _pendingItems;
            set { _pendingItems = value; OnPropertyChanged(nameof(PendingItems)); }
        }

        public ObservableCollection<DataRowView> HistoryItems
        {
            get => _historyItems;
            set { _historyItems = value; OnPropertyChanged(nameof(HistoryItems)); }
        }

        public DateTime? FromDate
        {
            get => _fromDate;
            set { _fromDate = value; OnPropertyChanged(nameof(FromDate)); ApplyHistoryFilter(); }
        }

        public DateTime? ToDate
        {
            get => _toDate;
            set { _toDate = value; OnPropertyChanged(nameof(ToDate)); ApplyHistoryFilter(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); ApplyHistoryFilter(); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand OpenShipmentCommand { get; }
        public ICommand ClearFiltersCommand { get; }
        public ICommand ShowPendingTabCommand { get; }
        public ICommand ShowHistoryTabCommand { get; }
        public ICommand CreateShipmentCommand { get; }

        // ── Constructor ─────────────────────────────────────────
        public ShipmentViewModel()
        {
            OpenShipmentCommand = new ViewModelCommand(obj => ExecuteOpenShipment(obj), obj => obj != null);
            ClearFiltersCommand = new ViewModelCommand(_ => ClearFilters());
            ShowPendingTabCommand = new ViewModelCommand(_ => SelectedTabIndex = 0);
            ShowHistoryTabCommand = new ViewModelCommand(_ => SelectedTabIndex = 1);
            CreateShipmentCommand = new ViewModelCommand(_ => ExecuteCreateShipment());

            LoadPending();
        }

        // ── Generar envío (multi-factura) ───────────────────────
        private void ExecuteCreateShipment()
        {
            var vm = new AddShipmentViewModel();
            var dialog = new AddShipmentDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true)
            {
                SelectedTabIndex = 0;
                LoadPending();
            }
        }

        // ── Load Pending ────────────────────────────────────────
        public void LoadPending()
        {
            Result result = _service.GetPendingWithDetails(out DataTable dt);
            if (!result.Success)
            {
                ShowErrorDeferred(result.Message);
                return;
            }
            PendingItems = new ObservableCollection<DataRowView>(dt.DefaultView.Cast<DataRowView>());
        }

        // ── Load History ────────────────────────────────────────
        public void LoadHistory()
        {
            Result result = _service.GetHistoryWithDetails(out DataTable dt, FromDate, ToDate, SearchText);
            if (!result.Success)
            {
                ShowErrorDeferred(result.Message);
                return;
            }
            _historyDataView = dt.DefaultView;
            HistoryItems = new ObservableCollection<DataRowView>(_historyDataView.Cast<DataRowView>());
        }

        // Muestra el error DESPUÉS del pase de layout/navegación actual. Llamar a
        // MessageBox.Show() durante la carga (que ocurre al construir el VM en la
        // navegación) lanza "Se ha suspendido el procesamiento del distribuidor…"
        // porque el dispatcher está suspendido; al diferirlo se evita ese crash.
        private static void ShowErrorDeferred(string message)
        {
            Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error)));
        }

        // ── Apply History Filter ────────────────────────────────
        private void ApplyHistoryFilter()
        {
            if (SelectedTabIndex != 1) return;
            LoadHistory();
        }

        // ── Clear Filters ───────────────────────────────────────
        private void ClearFilters()
        {
            FromDate = null;
            ToDate = null;
            SearchText = string.Empty;
        }

        // ── Actions ─────────────────────────────────────────────
        private void ExecuteOpenShipment(object? obj)
        {
            if (obj is not DataRowView row) return;

            int shipmentId = (int)row["Id"];
            var vm = new ShipmentDetailViewModel(shipmentId);
            var dialog = new ShipmentDetailDialog(vm) { Owner = Application.Current.MainWindow };

            if (dialog.ShowDialog() == true)
            {
                if (SelectedTabIndex == 0) LoadPending();
                else LoadHistory();
            }
        }
    }
}
