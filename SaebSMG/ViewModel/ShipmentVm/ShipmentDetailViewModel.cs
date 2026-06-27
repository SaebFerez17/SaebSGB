using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Person;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Printing;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Shipment
{
    /// <summary>
    /// Detalle de un envío. Como un envío puede llevar ítems de varias facturas (y de
    /// distintos clientes), los ítems se muestran agrupados por factura/cliente.
    /// </summary>
    public class ShipmentDetailViewModel : ViewModelBase
    {
        private readonly ShipmentService _service = new();
        private readonly ItemRepository _itemRepo = new();
        private readonly StoreRepository _storeRepo = new();
        private readonly FreighterRepository _freighterRepo = new();
        private readonly BillRepository _billRepo = new();
        private readonly ClientRepository _clientRepo = new();

        // ── Fields ──────────────────────────────────────────────
        private int _shipmentId;
        private string _shipmentCode = string.Empty;
        private string _freighterName = string.Empty;
        private decimal _totalWeight;
        private DateTime _creationDate;
        private bool _isDelivered;
        private int _billsCount;
        private int _clientsCount;
        private string _errorMessage = string.Empty;

        // ── Collections ─────────────────────────────────────────
        public ObservableCollection<ShipmentBillGroup> Groups { get; } = new();

        // ── Properties ──────────────────────────────────────────
        public string ShipmentCode
        {
            get => _shipmentCode;
            set { _shipmentCode = value; OnPropertyChanged(nameof(ShipmentCode)); }
        }
        public string FreighterName
        {
            get => _freighterName;
            set { _freighterName = value; OnPropertyChanged(nameof(FreighterName)); }
        }
        public decimal TotalWeight
        {
            get => _totalWeight;
            set { _totalWeight = value; OnPropertyChanged(nameof(TotalWeight)); }
        }
        public DateTime CreationDate
        {
            get => _creationDate;
            set { _creationDate = value; OnPropertyChanged(nameof(CreationDate)); }
        }
        public bool IsDelivered
        {
            get => _isDelivered;
            set { _isDelivered = value; OnPropertyChanged(nameof(IsDelivered)); OnPropertyChanged(nameof(CanDeliver)); }
        }
        public int BillsCount
        {
            get => _billsCount;
            set { _billsCount = value; OnPropertyChanged(nameof(BillsCount)); OnPropertyChanged(nameof(SummaryLabel)); }
        }
        public int ClientsCount
        {
            get => _clientsCount;
            set { _clientsCount = value; OnPropertyChanged(nameof(ClientsCount)); OnPropertyChanged(nameof(SummaryLabel)); }
        }
        public string SummaryLabel => $"{BillsCount} factura(s) · {ClientsCount} cliente(s)";
        public bool CanDeliver => !IsDelivered;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand MarkAsDeliveredCommand { get; }
        public ICommand PrintCommand { get; }
        public ICommand CloseCommand { get; }
        public Action<bool>? CloseAction { get; set; }

        public bool CanPrint => Groups.Count > 0;

        // ── Constructor ─────────────────────────────────────────
        public ShipmentDetailViewModel(int shipmentId)
        {
            _shipmentId = shipmentId;

            MarkAsDeliveredCommand = new ViewModelCommand(_ => MarkAsDelivered(), _ => CanDeliver);
            PrintCommand = new ViewModelCommand(_ => PrintDeliveryOrders(), _ => CanPrint);
            CloseCommand = new ViewModelCommand(_ => CloseAction?.Invoke(false));

            LoadData();
        }

        // ── Load ────────────────────────────────────────────────
        private void LoadData()
        {
            Result result = _service.GetById(_shipmentId, out SaebSMG.Modelo.Entregas.Shipment shipment);
            if (!result.Success || shipment == null)
            {
                ErrorMessage = result.Message;
                return;
            }

            ShipmentCode = shipment.Id.ToString();
            TotalWeight = shipment.TotalWeight;
            CreationDate = shipment.CreationDate;
            IsDelivered = shipment.IsDelivered;

            _freighterRepo.GetById($"{shipment.FreighterId}", out var freighter);
            FreighterName = freighter?.Name ?? "N/A";

            Result detailsResult = _service.GetDetails(_shipmentId, out List<ShipmentDetail> details);
            if (!detailsResult.Success)
            {
                ErrorMessage = detailsResult.Message;
                return;
            }

            _itemRepo.GetAll(null, out List<Item> items);
            _storeRepo.GetAll(true, out List<Store> stores);

            var clientIds = new HashSet<int>();

            foreach (int billId in details.Select(d => d.BillId).Distinct())
            {
                _billRepo.GetById(billId, out BillM bill);

                string billLabel = bill != null ? $"#{bill.BillNumber}" : $"#{billId}";
                string clientName = "Cliente desconocido";
                string address = "N/A";

                if (bill != null)
                {
                    clientIds.Add(bill.ClientId);
                    _clientRepo.GetById($"{bill.ClientId}", out Cliente client);
                    if (client != null)
                    {
                        clientName = $"{client.Name} {client.LastName} {client.LastName2}".Trim();
                        address = client.Address;
                    }
                }

                var rows = details
                    .Where(d => d.BillId == billId)
                    .Select(d =>
                    {
                        var item = items.FirstOrDefault(i => i.Id == d.ItemId);
                        var store = stores.FirstOrDefault(s => s.Id == d.StoreId);
                        return new ShipmentDetailRow(
                            item?.Code.ToString() ?? "-",
                            item?.Name ?? "-",
                            store?.Name ?? "-",
                            d.Quantity);
                    })
                    .ToList();

                Groups.Add(new ShipmentBillGroup(billLabel, clientName, address, rows));
            }

            BillsCount = Groups.Count;
            ClientsCount = clientIds.Count;
            OnPropertyChanged(nameof(CanPrint));
        }

        // ── Impresión ───────────────────────────────────────────
        // Cada factura del envío se convierte en una orden de entrega independiente.
        // Un envío con 3 facturas imprime 3 órdenes, cada una con sus propios ítems,
        // cliente, dirección, entregador y línea de firma.
        private void PrintDeliveryOrders()
        {
            // Si el envío tiene varias facturas, se pregunta a cuál(es) imprimir.
            List<ShipmentBillGroup> groupsToPrint;
            if (Groups.Count > 1)
            {
                var picker = new View.Shipment.PrintOrderSelectionDialog(Groups.ToList())
                {
                    Owner = System.Windows.Application.Current.MainWindow
                };
                if (picker.ShowDialog() != true) return; // cancelado

                groupsToPrint = picker.PrintAll || picker.SelectedGroup == null
                    ? Groups.ToList()
                    : new List<ShipmentBillGroup> { picker.SelectedGroup };
            }
            else
            {
                groupsToPrint = Groups.ToList();
            }

            var orders = groupsToPrint.Select(g => new DeliveryOrder
            {
                ShipmentCode = ShipmentCode,
                BillLabel = g.BillLabel,
                ClientName = g.ClientName,
                Address = g.Address,
                FreighterName = FreighterName,
                CreationDate = CreationDate,
                Items = g.Items.Select(r => new DeliveryOrderItem
                {
                    Code = r.Code,
                    Name = r.Name,
                    Quantity = r.Quantity
                }).ToList()
            }).ToList();

            try
            {
                DeliveryOrderPrinter.Print(orders);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al imprimir: {ex.Message}";
            }
        }

        private void MarkAsDelivered()
        {
            Result result = _service.MarkAsDelivered(_shipmentId);
            if (!result.Success)
            {
                ErrorMessage = result.Message;
                return;
            }
            CloseAction?.Invoke(true);
        }
    }

    // ── Grupo: una factura del envío con sus ítems ──────────────────
    public class ShipmentBillGroup
    {
        public string BillLabel { get; }
        public string ClientName { get; }
        public string Address { get; }
        public ObservableCollection<ShipmentDetailRow> Items { get; }

        public string Title => $"Factura {BillLabel} — {ClientName}";

        public ShipmentBillGroup(string billLabel, string clientName, string address, List<ShipmentDetailRow> items)
        {
            BillLabel = billLabel;
            ClientName = clientName;
            Address = address;
            Items = new ObservableCollection<ShipmentDetailRow>(items);
        }
    }

    // ── Fila de ítem ────────────────────────────────────────────────
    public class ShipmentDetailRow
    {
        public string Code { get; }
        public string Name { get; }
        public string Store { get; }
        public decimal Quantity { get; }

        public ShipmentDetailRow(string code, string name, string store, decimal quantity)
        {
            Code = code;
            Name = name;
            Store = store;
            Quantity = quantity;
        }
    }
}
