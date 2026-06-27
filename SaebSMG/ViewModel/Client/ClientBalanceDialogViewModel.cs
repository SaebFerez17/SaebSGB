using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository;
using SaebSMG.Repository.Entregas;
using SaebSMG.Repository.Inventory;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using SaebSMG.ViewModel.Bill;
using SaebSMG.View.Bill;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Client
{
    /// <summary>
    /// Ventana flotante con el detalle de un cliente:
    ///  • "Pendientes": materiales que faltan por entregarle, divididos por factura activa
    ///    (Pendiente + Congelada) y agregados en un total general.
    ///  • "Facturas": todas las facturas que se le han hecho, con el mismo formato que el
    ///    historial de facturas.
    /// </summary>
    public class ClientBalanceDialogViewModel : ViewModelBase
    {
        private readonly BillService _billService = new();
        private readonly BillDetailRepository _detailRepo = new();
        private readonly ShipmentDetailRepository _shipmentDetailRepo = new();
        private readonly ItemRepository _itemRepo = new();

        private bool _showHistory;

        // ── Cabecera ────────────────────────────────────────────
        public string ClientName { get; }
        public string ClientTitle => $"Materiales pendientes — {ClientName}";

        // ── Pendientes ──────────────────────────────────────────
        /// <summary>Materiales pendientes agrupados por cada factura activa.</summary>
        public ObservableCollection<BillPendingGroupViewModel> PendingBills { get; } = new();
        /// <summary>Total de materiales pendientes agregados por ítem (sumando todas las facturas activas).</summary>
        public ObservableCollection<BillDetailViewModel> TotalPending { get; } = new();

        public decimal GrandTotalPending { get; private set; }
        public string PendingSummary =>
            $"Total pendiente: {GrandTotalPending:0.##} en {PendingBills.Count} factura(s) activa(s)";
        public bool HasPending => PendingBills.Count > 0;
        public bool NoPending => PendingBills.Count == 0;

        // ── Historial ───────────────────────────────────────────
        public ObservableCollection<BillHistoryRowViewModel> AllBills { get; } = new();
        public string HistorySummary => $"{AllBills.Count} factura(s)";

        // ── Toggle de vista ─────────────────────────────────────
        public bool ShowHistory
        {
            get => _showHistory;
            set { _showHistory = value; OnPropertyChanged(nameof(ShowHistory)); OnPropertyChanged(nameof(ShowPending)); }
        }
        public bool ShowPending => !_showHistory;

        // ── Commands ────────────────────────────────────────────
        public ICommand ShowPendingCommand { get; }
        public ICommand ShowHistoryCommand { get; }
        public ICommand CloseCommand { get; }
        public Action<bool>? CloseAction { get; set; }

        // ── Constructor ─────────────────────────────────────────
        public ClientBalanceDialogViewModel(Cliente client)
        {
            ClientName = $"{client.Name} {client.LastName} {client.LastName2}".Trim();

            ShowPendingCommand = new ViewModelCommand(_ => ShowHistory = false);
            ShowHistoryCommand = new ViewModelCommand(_ => ShowHistory = true);
            CloseCommand       = new ViewModelCommand(_ => CloseAction?.Invoke(false));

            Load(client.Id);
        }

        // ── Carga ───────────────────────────────────────────────
        private void Load(int clientId)
        {
            // Catálogo de ítems (incluye inactivos: una factura puede referenciar un ítem dado de baja).
            _itemRepo.GetAll(null, out List<Item> items);

            Result r = _billService.GetByClient(clientId, out List<BillM> bills);
            if (!r.Success)
            {
                MessageBox.Show(r.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            BuildHistory(bills, items);
            BuildPending(bills, items);
        }

        // Todas las facturas del cliente, con el formato del historial.
        private void BuildHistory(List<BillM> bills, List<Item> items)
        {
            AllBills.Clear();
            foreach (var b in bills)
            {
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

                var row = new BillHistoryRowViewModel(b, ClientName, lines);
                row.OpenRequested += OpenReadOnly;
                AllBills.Add(row);
            }
            OnPropertyChanged(nameof(HistorySummary));
        }

        // Materiales pendientes por factura activa + total agregado por ítem.
        private void BuildPending(List<BillM> bills, List<Item> items)
        {
            PendingBills.Clear();
            TotalPending.Clear();

            // ItemId -> (código, nombre, cantidad pendiente acumulada)
            var aggregate = new Dictionary<int, (string Code, string Name, decimal Qty)>();

            var activeBills = bills
                .Where(b => b.State == EnumBillState.Pending || b.State == EnumBillState.Frozen)
                .OrderByDescending(b => b.CreationDate);

            foreach (var b in activeBills)
            {
                _detailRepo.GetByBillId(b.Id, out List<BillDetail> details);
                _shipmentDetailRepo.GetTotalDispatchedByBill(b.Id, out Dictionary<int, decimal> dispatched);

                var pendingItems = new List<BillDetailViewModel>();
                foreach (var d in details)
                {
                    decimal sent = dispatched.TryGetValue(d.ProductId, out decimal v) ? v : 0;
                    decimal pending = d.Quantity - sent;
                    if (pending <= 0) continue;

                    var item = items.FirstOrDefault(i => i.Id == d.ProductId);
                    string code = item?.Code.ToString() ?? "-";
                    string name = item?.Name ?? "-";

                    pendingItems.Add(new BillDetailViewModel
                    {
                        Code     = code,
                        Name     = name,
                        Quantity = d.Quantity,
                        Pending  = pending
                    });

                    if (aggregate.TryGetValue(d.ProductId, out var agg))
                        aggregate[d.ProductId] = (code, name, agg.Qty + pending);
                    else
                        aggregate[d.ProductId] = (code, name, pending);
                }

                if (pendingItems.Count > 0)
                    PendingBills.Add(new BillPendingGroupViewModel(b, pendingItems));
            }

            decimal grandTotal = 0;
            foreach (var a in aggregate.Values.OrderBy(x => x.Name))
            {
                TotalPending.Add(new BillDetailViewModel { Code = a.Code, Name = a.Name, Pending = a.Qty });
                grandTotal += a.Qty;
            }

            GrandTotalPending = grandTotal;
            OnPropertyChanged(nameof(GrandTotalPending));
            OnPropertyChanged(nameof(PendingSummary));
            OnPropertyChanged(nameof(HasPending));
            OnPropertyChanged(nameof(NoPending));
        }

        // Abre la factura en modo solo lectura (igual que el historial de facturas).
        private void OpenReadOnly(BillHistoryRowViewModel row)
        {
            var vm = new OpenBillViewModel(row.Bill, readOnly: true);
            var dialog = new OpenBillDialog(vm) { Owner = Application.Current.MainWindow };
            dialog.ShowDialog();
        }
    }

    /// <summary>Una factura activa con la lista de materiales que faltan por entregar.</summary>
    public class BillPendingGroupViewModel
    {
        public BillM Bill { get; }
        public ObservableCollection<BillDetailViewModel> Items { get; }

        public string BillTitle     => $"Factura #{Bill.BillNumber}";
        public string DateFormatted => Bill.CreationDate.ToString("dd/MM/yyyy");
        public string StateLabel    => Bill.State.ToSpanish();
        public decimal Subtotal     => Items.Sum(i => i.Pending);
        public string SubtotalLabel => $"Subtotal pendiente: {Subtotal:0.##}";

        public BillPendingGroupViewModel(BillM bill, List<BillDetailViewModel> items)
        {
            Bill = bill;
            Items = new ObservableCollection<BillDetailViewModel>(items);
        }
    }
}
