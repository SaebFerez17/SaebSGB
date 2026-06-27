using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository;
using SaebSMG.Repository.Entregas;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Person;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using SaebSMG.View.Bill;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Bill
{
    /// <summary>
    /// Factura abierta (solo información): muestra los datos de la factura y el detalle
    /// de ítems con lo que ya se entregó y lo pendiente. Permite editar, congelar y
    /// cancelar. Los envíos se generan aparte, desde el apartado de Envíos.
    /// </summary>
    public class OpenBillViewModel : ViewModelBase
    {
        // ── Repositories / services ─────────────────────────────
        private readonly BillService _billService = new();
        private readonly BillDetailRepository _detailRepo = new();
        private readonly ItemRepository _itemRepo = new();
        private readonly ShipmentDetailRepository _shipmentDetailRepo = new();
        private readonly ClientRepository _clientRepo = new();

        // ── Fields ──────────────────────────────────────────────
        private SaebSMG.Modelo.Factura.BillM _bill;
        private string _clientName = string.Empty;
        private ObservableCollection<BillDetailViewModel> _details = new();
        private List<Item> _items = new();

        // ── Properties ──────────────────────────────────────────
        public SaebSMG.Modelo.Factura.BillM Bill
        {
            get => _bill;
            set { _bill = value; OnPropertyChanged(nameof(Bill)); OnPropertyChanged(nameof(BillTitle)); OnPropertyChanged(nameof(StateLabel)); OnPropertyChanged(nameof(FreezeLabel)); }
        }
        public string ClientName
        {
            get => _clientName;
            set { _clientName = value; OnPropertyChanged(nameof(ClientName)); }
        }

        public ObservableCollection<BillDetailViewModel> Details
        {
            get => _details;
            set { _details = value; OnPropertyChanged(nameof(Details)); }
        }

        public string BillTitle     => $"Factura #{Bill?.BillNumber}";
        public string StateLabel    => Bill?.State.ToSpanish() ?? string.Empty;
        public string FreezeLabel   => Bill?.State == EnumBillState.Frozen ? "Descongelar" : "Congelar";
        public string DateFormatted => Bill?.CreationDate.ToString("dd/MM/yyyy") ?? string.Empty;

        public bool CanEdit   => Bill?.State != EnumBillState.Delivered && Bill?.State != EnumBillState.Canceled;
        public bool CanFreeze => Bill?.State != EnumBillState.Delivered && Bill?.State != EnumBillState.Canceled;
        public bool CanCancel => Bill?.State != EnumBillState.Delivered && Bill?.State != EnumBillState.Canceled;

        // Solo lectura: oculta todas las acciones (usado al abrir desde el historial).
        public bool IsReadOnly { get; }
        public bool ShowEdit   => CanEdit && !IsReadOnly;
        public bool ShowFreeze => CanFreeze && !IsReadOnly;
        public bool ShowCancel => CanCancel && !IsReadOnly;

        // ── Commands ────────────────────────────────────────────
        public ICommand EditCommand       { get; }
        public ICommand FreezeCommand     { get; }
        public ICommand CancelBillCommand { get; }
        public ICommand CloseCommand      { get; }

        // ── Actions / events ────────────────────────────────────
        public Action<bool>? CloseAction { get; set; }
        public event Action? Closed;

        // ── Constructor ─────────────────────────────────────────
        public OpenBillViewModel(SaebSMG.Modelo.Factura.BillM bill, bool readOnly = false)
        {
            _bill = bill;
            IsReadOnly = readOnly;

            EditCommand       = new ViewModelCommand(_ => ExecuteEdit(), _ => CanEdit);
            FreezeCommand     = new ViewModelCommand(_ => ExecuteFreeze(), _ => CanFreeze);
            CancelBillCommand = new ViewModelCommand(_ => ExecuteCancel(), _ => CanCancel);
            CloseCommand      = new ViewModelCommand(_ => CloseAction?.Invoke(false));

            LoadData();
        }

        // ── Load ────────────────────────────────────────────────
        private void LoadData()
        {
            _clientRepo.GetById($"{Bill.ClientId}", out Cliente client);
            ClientName = client != null ? $"{client.Name} {client.LastName} {client.LastName2}".Trim() : "Desconocido";

            _itemRepo.GetAll(null, out _items);
            _detailRepo.GetByBillId(Bill.Id, out List<BillDetail> details);
            _shipmentDetailRepo.GetTotalDispatchedByBill(Bill.Id, out Dictionary<int, decimal> dispatched);

            Details = new ObservableCollection<BillDetailViewModel>(details.Select(d =>
            {
                var item = _items.FirstOrDefault(i => i.Id == d.ProductId);
                decimal disp = dispatched.TryGetValue(d.ProductId, out decimal v) ? v : 0;
                return new BillDetailViewModel
                {
                    Code     = item?.Code.ToString() ?? "-",
                    Name     = item?.Name ?? "-",
                    Quantity = d.Quantity,
                    Pending  = Math.Max(d.Quantity - disp, 0)
                };
            }));

            OnPropertyChanged(nameof(CanEdit));
            OnPropertyChanged(nameof(CanFreeze));
            OnPropertyChanged(nameof(CanCancel));
            OnPropertyChanged(nameof(FreezeLabel));
            OnPropertyChanged(nameof(ShowEdit));
            OnPropertyChanged(nameof(ShowFreeze));
            OnPropertyChanged(nameof(ShowCancel));
        }

        // ── Actions ─────────────────────────────────────────────
        private void ExecuteFreeze()
        {
            Result r = Bill.State == EnumBillState.Frozen
                ? _billService.MarkAsPending(Bill.Id)
                : _billService.MarkAsFrozen(Bill.Id);

            if (!r.Success) { MessageBox.Show(r.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            Bill.State = Bill.State == EnumBillState.Frozen ? EnumBillState.Pending : EnumBillState.Frozen;
            OnPropertyChanged(nameof(FreezeLabel));
            OnPropertyChanged(nameof(StateLabel));
            Closed?.Invoke();
        }

        private void ExecuteCancel()
        {
            var confirm = MessageBox.Show($"¿Cancelar la factura #{Bill.BillNumber}?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            Result r = _billService.Cancel(Bill.Id);
            if (!r.Success) { MessageBox.Show(r.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            Closed?.Invoke();
        }

        private void ExecuteEdit()
        {
            _detailRepo.GetByBillId(Bill.Id, out List<BillDetail> details);
            var vm = new AddBillViewModel();
            vm.LoadFromBill(Bill, details);
            var dialog = new AddBillDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }
    }

    public class BillDetailViewModel
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Pending { get; set; }
    }
}
