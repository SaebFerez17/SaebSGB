using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository;
using SaebSMG.Repository.Inventory;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Bill
{
    public class BillCardViewModel : ViewModelBase
    {
        private readonly BillService _service;
        private readonly ShipmentService _shipmentService = new();
        private readonly BillDetailRepository _detailRepo = new();
        private readonly ItemRepository _itemRepo = new();
        private bool _previewLoaded = false;

        // ── Fields ──────────────────────────────────────────────
        private SaebSMG.Modelo.Factura.BillM _bill;
        private string _clientName = string.Empty;
        private bool _isLocked = false;
        private bool _isInTurn = false;
        private bool _isPreviewOpen = false;
        private bool _hasShipmentInProcess = false;

        // ── Properties ──────────────────────────────────────────
        public SaebSMG.Modelo.Factura.BillM Bill
        {
            get => _bill;
            set { _bill = value; OnPropertyChanged(nameof(Bill)); }
        }
        public string ClientName
        {
            get => _clientName;
            set { _clientName = value; OnPropertyChanged(nameof(ClientName)); }
        }
        public bool IsLocked
        {
            get => _isLocked;
            set { _isLocked = value; OnPropertyChanged(nameof(IsLocked)); OnPropertyChanged(nameof(LockLabel)); }
        }
        public bool IsInTurn
        {
            get => _isInTurn;
            set { _isInTurn = value; OnPropertyChanged(nameof(IsInTurn)); }
        }

        /// <summary>Controla la visibilidad del popup de vista previa (usado en tarjetas de turno).</summary>
        public bool IsPreviewOpen
        {
            get => _isPreviewOpen;
            set { _isPreviewOpen = value; OnPropertyChanged(nameof(IsPreviewOpen)); }
        }

        /// <summary>True si la factura tiene al menos un envío sin entregar (en proceso).</summary>
        public bool HasShipmentInProcess
        {
            get => _hasShipmentInProcess;
            set { _hasShipmentInProcess = value; OnPropertyChanged(nameof(HasShipmentInProcess)); }
        }

        public string BillTitle     => $"Factura #{Bill.BillNumber}";
        public string DateFormatted => Bill.CreationDate.ToString("dd/MM/yyyy");
        public string LockLabel     => IsLocked ? "Desbloquear" : "Bloquear";
        public string StateLabel    => Bill.State.ToSpanish();

        /// <summary>Consulta los envíos de la factura para saber si alguno está en proceso.</summary>
        public void LoadShipmentStatus()
        {
            if (_shipmentService.GetByBillId(Bill.Id, out List<SaebSMG.Modelo.Entregas.Shipment> shipments).Success)
                HasShipmentInProcess = shipments.Any(s => !s.IsDelivered);
        }

        // ── Vista previa (contenido de la factura) ──────────────
        public ObservableCollection<BillDetailViewModel> PreviewItems { get; } = new();
        public bool PreviewEmpty => _previewLoaded && PreviewItems.Count == 0;

        /// <summary>Carga los ítems de la factura la primera vez que se solicita la vista previa.</summary>
        public void LoadPreview()
        {
            if (_previewLoaded) return;
            _previewLoaded = true;

            _itemRepo.GetAll(true, out List<Item> items);
            _detailRepo.GetByBillId(Bill.Id, out List<BillDetail> details);

            foreach (var d in details)
            {
                var item = items.FirstOrDefault(i => i.Id == d.ProductId);
                PreviewItems.Add(new BillDetailViewModel
                {
                    Code     = item?.Code.ToString() ?? "-",
                    Name     = item?.Name ?? "-",
                    Quantity = d.Quantity
                });
            }

            OnPropertyChanged(nameof(PreviewEmpty));
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand OpenCommand           { get; }
        public ICommand ToggleLockCommand     { get; }
        public ICommand FreezeCommand         { get; }
        public ICommand CancelCommand         { get; }
        public ICommand RemoveFromTurnCommand { get; }

        // ── Events ──────────────────────────────────────────────
        public event Action<BillCardViewModel>? OpenRequested;
        public event Action<BillCardViewModel>? Changed;
        public event Action<BillCardViewModel>? RemoveRequested;

        // ── Constructor ─────────────────────────────────────────
        public BillCardViewModel(SaebSMG.Modelo.Factura.BillM bill, string clientName, BillService service)
        {
            _service    = service;
            _bill       = bill;
            _clientName = clientName;
            _isLocked = bill.IsBlock;

            OpenCommand           = new ViewModelCommand(_ => OpenRequested?.Invoke(this));
            ToggleLockCommand = new ViewModelCommand(_ => ExecuteToggleLock());
            FreezeCommand         = new ViewModelCommand(_ => ExecuteFreeze());
            CancelCommand         = new ViewModelCommand(_ => ExecuteCancel());
            RemoveFromTurnCommand = new ViewModelCommand(_ => RemoveRequested?.Invoke(this));
        }

        // ── Methods ─────────────────────────────────────────────
        private void ExecuteFreeze()
        {
            Result result = Bill.State == EnumBillState.Frozen
                ? _service.MarkAsPending(Bill.Id)
                : _service.MarkAsFrozen(Bill.Id);

            if (!result.Success)
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            else
            {
                Bill.State = Bill.State == EnumBillState.Frozen
                    ? EnumBillState.Pending
                    : EnumBillState.Frozen;
                OnPropertyChanged(nameof(StateLabel));
                Changed?.Invoke(this);
            }
        }

        private void ExecuteCancel()
        {
            var confirm = MessageBox.Show(
                $"¿Cancelar la factura #{Bill.BillNumber}?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            Result result = _service.Cancel(Bill.Id);
            if (!result.Success)
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                Changed?.Invoke(this);
        }
        private void ExecuteToggleLock()
        {
            bool newValue = !IsLocked;
            Result result = _service.UpdateBlock(Bill.Id, newValue);

            if (!result.Success)
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            else
            {
                IsLocked = newValue;
                Bill.IsBlock = newValue;
            }
        }
    }
}
