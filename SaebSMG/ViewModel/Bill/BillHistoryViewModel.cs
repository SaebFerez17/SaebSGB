using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Person;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using SaebSMG.View.Bill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Bill
{
    /// <summary>
    /// Historial de facturas entregadas, en forma de tabla, con filtros por rango de
    /// fechas, cliente/número de factura y producto. Al abrir muestra las del día de hoy.
    /// </summary>
    public class BillHistoryViewModel : ViewModelBase
    {
        private readonly BillService _service = new();
        private readonly ClientRepository _clientRepo = new();
        private readonly ItemRepository _itemRepo = new();
        private readonly BillDetailRepository _detailRepo = new();

        private List<BillHistoryRowViewModel> _all = new();

        private DateTime? _dateFrom = DateTime.Today;
        private DateTime? _dateTo = DateTime.Today;
        private string _clientSearch = string.Empty;
        private string _productSearch = string.Empty;

        // ── Properties ──────────────────────────────────────────
        public ObservableCollection<BillHistoryRowViewModel> Rows { get; } = new();

        public DateTime? DateFrom
        {
            get => _dateFrom;
            set { _dateFrom = value; OnPropertyChanged(nameof(DateFrom)); ApplyFilter(); }
        }
        public DateTime? DateTo
        {
            get => _dateTo;
            set { _dateTo = value; OnPropertyChanged(nameof(DateTo)); ApplyFilter(); }
        }
        public string ClientSearch
        {
            get => _clientSearch;
            set { _clientSearch = value; OnPropertyChanged(nameof(ClientSearch)); ApplyFilter(); }
        }
        public string ProductSearch
        {
            get => _productSearch;
            set { _productSearch = value; OnPropertyChanged(nameof(ProductSearch)); ApplyFilter(); }
        }

        public string ResultSummary => $"{Rows.Count} factura(s)";

        // ── Commands ────────────────────────────────────────────
        public ICommand ClearFiltersCommand { get; }
        public ICommand ShowAllCommand { get; }

        // ── Constructor ─────────────────────────────────────────
        public BillHistoryViewModel()
        {
            ClearFiltersCommand = new ViewModelCommand(_ => ClearFilters());
            ShowAllCommand = new ViewModelCommand(_ => ShowAll());
            Load();
        }

        // ── Load ────────────────────────────────────────────────
        public void Load()
        {
            _all = new List<BillHistoryRowViewModel>();

            Result r = _service.GetByState(EnumBillState.Delivered, out List<BillM> bills);
            if (!r.Success)
            {
                MessageBox.Show(r.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _itemRepo.GetAll(true, out List<Item> items);

            foreach (var b in bills)
            {
                _clientRepo.GetById($"{b.ClientId}", out Cliente client);
                string clientName = client != null
                    ? $"{client.Name} {client.LastName} {client.LastName2}".Trim()
                    : "Cliente desconocido";

                _detailRepo.GetByBillId(b.Id, out List<BillDetail> details);
                var lines = details.Select(d =>
                {
                    var item = items.FirstOrDefault(i => i.Id == d.ProductId);
                    return new BillDetailViewModel
                    {
                        Code     = item?.Code.ToString() ?? "-",
                        Name     = item?.Name ?? "-",
                        Quantity = d.Quantity
                    };
                }).ToList();

                var row = new BillHistoryRowViewModel(b, clientName, lines);
                row.OpenRequested += OpenReadOnly;
                _all.Add(row);
            }

            ApplyFilter();
        }

        // Abre la factura en modo solo lectura.
        private void OpenReadOnly(BillHistoryRowViewModel row)
        {
            var vm = new OpenBillViewModel(row.Bill, readOnly: true);
            var dialog = new OpenBillDialog(vm) { Owner = Application.Current.MainWindow };
            dialog.ShowDialog();
        }

        // ── Filter ──────────────────────────────────────────────
        private void ApplyFilter()
        {
            IEnumerable<BillHistoryRowViewModel> q = _all;

            if (DateFrom.HasValue)
                q = q.Where(x => x.Bill.CreationDate.Date >= DateFrom.Value.Date);
            if (DateTo.HasValue)
                q = q.Where(x => x.Bill.CreationDate.Date <= DateTo.Value.Date);

            if (!string.IsNullOrWhiteSpace(ClientSearch))
                q = q.Where(x => x.ClientName.Contains(ClientSearch, StringComparison.OrdinalIgnoreCase)
                              || x.Bill.BillNumber.ToString().Contains(ClientSearch));

            if (!string.IsNullOrWhiteSpace(ProductSearch))
                q = q.Where(x => x.PreviewItems.Any(p =>
                        p.Name.Contains(ProductSearch, StringComparison.OrdinalIgnoreCase)
                     || p.Code.Contains(ProductSearch, StringComparison.OrdinalIgnoreCase)));

            var ordered = q.OrderByDescending(x => x.Bill.CreationDate).ToList();

            Rows.Clear();
            foreach (var row in ordered) Rows.Add(row);
            OnPropertyChanged(nameof(ResultSummary));
        }

        // Limpiar: vuelve al estado por defecto (facturas del día de hoy).
        private void ClearFilters()
        {
            _dateFrom = DateTime.Today;
            _dateTo = DateTime.Today;
            _clientSearch = string.Empty;
            _productSearch = string.Empty;
            NotifyFilters();
            ApplyFilter();
        }

        // Todo: muestra todas las facturas entregadas (sin filtro de fecha).
        private void ShowAll()
        {
            _dateFrom = null;
            _dateTo = null;
            _clientSearch = string.Empty;
            _productSearch = string.Empty;
            NotifyFilters();
            ApplyFilter();
        }

        private void NotifyFilters()
        {
            OnPropertyChanged(nameof(DateFrom));
            OnPropertyChanged(nameof(DateTo));
            OnPropertyChanged(nameof(ClientSearch));
            OnPropertyChanged(nameof(ProductSearch));
        }
    }

    /// <summary>Fila de la tabla del historial; incluye su contenido para la vista previa.</summary>
    public class BillHistoryRowViewModel : ViewModelBase
    {
        private bool _isPreviewOpen;

        public BillM Bill { get; }
        public string ClientName { get; }
        public ObservableCollection<BillDetailViewModel> PreviewItems { get; }

        public int BillNumber       => Bill.BillNumber;
        public string BillTitle     => $"Factura #{Bill.BillNumber}";
        public string DateFormatted => Bill.CreationDate.ToString("dd/MM/yyyy");
        public int ItemsCount       => PreviewItems.Count;
        public bool PreviewEmpty    => PreviewItems.Count == 0;

        public bool IsPreviewOpen
        {
            get => _isPreviewOpen;
            set { _isPreviewOpen = value; OnPropertyChanged(nameof(IsPreviewOpen)); }
        }

        public ICommand OpenCommand { get; }
        public event Action<BillHistoryRowViewModel>? OpenRequested;

        public BillHistoryRowViewModel(BillM bill, string clientName, List<BillDetailViewModel> items)
        {
            Bill        = bill;
            ClientName  = clientName;
            PreviewItems = new ObservableCollection<BillDetailViewModel>(items);
            OpenCommand = new ViewModelCommand(_ => OpenRequested?.Invoke(this));
        }
    }
}
