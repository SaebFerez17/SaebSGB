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
using SaebSMG.ViewModel.Bill;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Shipment
{
    /// <summary>
    /// Genera un envío que puede llevar ítems de varias facturas (incluso de distintos
    /// clientes). A la izquierda se listan las facturas con material pendiente; al hacer
    /// clic en una se ven SOLO sus ítems para asignar cantidad y bodega. El botón "Envío"
    /// muestra el consolidado: todos los artículos seleccionados de todas las facturas.
    /// </summary>
    public class AddShipmentViewModel : ViewModelBase
    {
        private readonly BillService _billService = new();
        private readonly BillDetailRepository _detailRepo = new();
        private readonly ShipmentDetailRepository _shipmentDetailRepo = new();
        private readonly ItemRepository _itemRepo = new();
        private readonly StoreRepository _storeRepo = new();
        private readonly FreighterRepository _freighterRepo = new();
        private readonly ClientRepository _clientRepo = new();
        private readonly ShipmentService _shipmentService = new();

        private Freighter? _selectedFreighter;
        private decimal _totalWeight;
        private ShipmentBillRow? _selectedBill;
        private bool _isShipmentView;
        private string _searchText = string.Empty;

        // ── Facturas elegibles ──────────────────────────────────
        private readonly List<ShipmentBillRow> _allBills = new();
        public ObservableCollection<ShipmentBillRow> Bills { get; } = new();
        public bool NoBills => Bills.Count == 0;

        /// <summary>Filtra las facturas por número o por nombre del cliente.</summary>
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); ApplyFilter(); }
        }

        // ── Factura enfocada: solo sus ítems se editan a la vez ──
        public ShipmentBillRow? SelectedBill
        {
            get => _selectedBill;
            set
            {
                if (_selectedBill != null) _selectedBill.IsSelected = false;
                _selectedBill = value;
                if (_selectedBill != null) _selectedBill.IsSelected = true;

                OnPropertyChanged(nameof(SelectedBill));
                OnPropertyChanged(nameof(CurrentItems));
                OnPropertyChanged(nameof(HasSelectedBill));
                OnPropertyChanged(nameof(CurrentBillTitle));

                // Enfocar una factura siempre vuelve a la vista de edición.
                IsShipmentView = false;
            }
        }

        /// <summary>Ítems pendientes de la factura enfocada (los únicos visibles al editar).</summary>
        public IEnumerable<DispatchItemViewModel> CurrentItems =>
            _selectedBill?.Items ?? Enumerable.Empty<DispatchItemViewModel>();
        public bool HasSelectedBill => _selectedBill != null;
        public string CurrentBillTitle => _selectedBill != null
            ? $"{_selectedBill.BillTitle} — {_selectedBill.ClientName}"
            : string.Empty;

        // ── Consolidado del envío (artículos de todas las facturas) ──
        public ObservableCollection<DispatchItemViewModel> ShipmentItems { get; } = new();
        /// <summary>Vista del consolidado agrupada por factura (un encabezado por factura).</summary>
        public ICollectionView ShipmentItemsView { get; }
        public bool HasShipmentItems => ShipmentItems.Count > 0;
        public int ShipmentItemCount => ShipmentItems.Count;
        public string ShipmentButtonLabel =>
            ShipmentItemCount > 0 ? $"Envío  ({ShipmentItemCount})" : "Envío";

        /// <summary>Alterna el panel derecho entre edición de factura y consolidado del envío.</summary>
        public bool IsShipmentView
        {
            get => _isShipmentView;
            set
            {
                _isShipmentView = value;
                OnPropertyChanged(nameof(IsShipmentView));
                OnPropertyChanged(nameof(IsBillView));
                if (value) RebuildShipment();
            }
        }
        public bool IsBillView => !_isShipmentView;

        public List<Freighter> Freighters { get; private set; } = new();
        public Freighter? SelectedFreighter
        {
            get => _selectedFreighter;
            set { _selectedFreighter = value; OnPropertyChanged(nameof(SelectedFreighter)); }
        }

        public decimal TotalWeight
        {
            get => _totalWeight;
            private set { _totalWeight = value; OnPropertyChanged(nameof(TotalWeight)); OnPropertyChanged(nameof(TotalWeightLabel)); }
        }
        public string TotalWeightLabel => $"{TotalWeight:0.00} kg";

        // ── Commands ────────────────────────────────────────────
        public ICommand SelectBillCommand { get; }
        public ICommand ShowShipmentCommand { get; }
        public ICommand GenerateCommand { get; }
        public ICommand CancelCommand { get; }
        public Action<bool>? CloseAction { get; set; }

        public AddShipmentViewModel()
        {
            SelectBillCommand   = new ViewModelCommand(o => { if (o is ShipmentBillRow r) SelectedBill = r; });
            ShowShipmentCommand = new ViewModelCommand(_ => IsShipmentView = true);
            GenerateCommand     = new ViewModelCommand(_ => Generate());
            CancelCommand       = new ViewModelCommand(_ => CloseAction?.Invoke(false));

            ShipmentItemsView = CollectionViewSource.GetDefaultView(ShipmentItems);
            ShipmentItemsView.GroupDescriptions.Add(
                new PropertyGroupDescription(nameof(DispatchItemViewModel.BillGroupHeader)));

            Load();
        }

        private void Load()
        {
            _freighterRepo.GetAll(true, out List<Freighter> freighters);
            Freighters = freighters;
            OnPropertyChanged(nameof(Freighters));
            SelectedFreighter = freighters.FirstOrDefault();

            _storeRepo.GetAll(true, out List<Store> stores);
            _itemRepo.GetAll(null, out List<Item> items);

            // Facturas activas (Pendiente + Congelada) con material pendiente por entregar.
            var bills = new List<BillM>();
            if (_billService.GetByState(EnumBillState.Pending, out var pending).Success) bills.AddRange(pending);
            if (_billService.GetByState(EnumBillState.Frozen, out var frozen).Success) bills.AddRange(frozen);

            foreach (var b in bills.OrderByDescending(x => x.CreationDate))
            {
                _detailRepo.GetByBillId(b.Id, out List<BillDetail> details);
                _shipmentDetailRepo.GetTotalDispatchedByBill(b.Id, out Dictionary<int, decimal> dispatched);

                var rowItems = new List<DispatchItemViewModel>();
                foreach (var d in details)
                {
                    decimal sent = dispatched.TryGetValue(d.ProductId, out decimal v) ? v : 0;
                    decimal pendingQty = d.Quantity - sent;
                    if (pendingQty <= 0) continue;

                    var item = items.FirstOrDefault(i => i.Id == d.ProductId);
                    rowItems.Add(new DispatchItemViewModel(
                        d, item?.Code.ToString() ?? "-", item?.Name ?? "-", pendingQty, item?.Weight ?? 0, stores));
                }
                if (rowItems.Count == 0) continue;

                _clientRepo.GetById($"{b.ClientId}", out Cliente client);
                string clientName = client != null
                    ? $"{client.Name} {client.LastName} {client.LastName2}".Trim()
                    : "Cliente desconocido";

                var row = new ShipmentBillRow(b, clientName, rowItems);
                foreach (var it in rowItems)
                {
                    it.BillNumber = b.BillNumber;
                    it.ClientName = clientName;
                    it.DispatchQuantityChanged += () => OnItemChanged(row);
                }

                _allBills.Add(row);
            }

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<ShipmentBillRow> source = string.IsNullOrWhiteSpace(SearchText)
                ? _allBills
                : _allBills.Where(b =>
                    b.BillNumber.ToString().Contains(SearchText) ||
                    b.ClientName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            Bills.Clear();
            foreach (var b in source) Bills.Add(b);

            OnPropertyChanged(nameof(NoBills));
        }

        // Cambió la cantidad de un ítem: refresca el peso total, el badge de su factura
        // y el consolidado del envío.
        private void OnItemChanged(ShipmentBillRow row)
        {
            row.RefreshSelection();
            RecalculateWeight();
            RebuildShipment();
        }

        // Reúne todos los ítems con cantidad > 0 de todas las facturas (mismas instancias).
        private void RebuildShipment()
        {
            ShipmentItems.Clear();
            foreach (var row in Bills)
                foreach (var it in row.Items.Where(i => i.DispatchQuantity > 0))
                    ShipmentItems.Add(it);

            OnPropertyChanged(nameof(HasShipmentItems));
            OnPropertyChanged(nameof(ShipmentItemCount));
            OnPropertyChanged(nameof(ShipmentButtonLabel));
        }

        private void RecalculateWeight() =>
            TotalWeight = Bills.SelectMany(b => b.Items).Where(i => i.DispatchQuantity > 0).Sum(i => i.LineWeight);

        private void Generate()
        {
            if (SelectedFreighter == null)
            {
                MessageBox.Show("Selecciona un fletero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var toDispatch = Bills.SelectMany(b => b.Items).Where(i => i.DispatchQuantity > 0).ToList();
            if (!toDispatch.Any())
            {
                MessageBox.Show("Asigna una cantidad a despachar en al menos un ítem.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (toDispatch.Any(i => i.SelectedStore == null))
            {
                MessageBox.Show("Selecciona la bodega para todos los ítems a despachar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var shipment = new SaebSMG.Modelo.Entregas.Shipment
            {
                FreighterId = SelectedFreighter.Id,
                CreationDate = DateTime.Now
            };

            var details = toDispatch.Select(i => new ShipmentDetail
            {
                ItemId   = i.Detail.ProductId,
                StoreId  = i.SelectedStore!.Id,
                Quantity = i.DispatchQuantity,
                BillId   = i.Detail.BillId
            }).ToList();

            Result r = _shipmentService.CreateWithDetails(shipment, details);
            if (!r.Success)
            {
                MessageBox.Show(r.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Envío registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseAction?.Invoke(true);
        }
    }

    /// <summary>Factura elegible para el envío, con sus ítems pendientes precalculados.</summary>
    public class ShipmentBillRow : ViewModelBase
    {
        private bool _isSelected;

        public BillM Bill { get; }
        public string ClientName { get; }
        public List<DispatchItemViewModel> Items { get; }

        public int BillNumber       => Bill.BillNumber;
        public string BillTitle     => $"Factura #{Bill.BillNumber}";
        public string DateFormatted => Bill.CreationDate.ToString("dd/MM/yyyy");
        public int ItemsCount       => Items.Count;
        public decimal TotalPending => Items.Sum(i => i.Pending);
        public string Summary       => $"{ItemsCount} ítem(s) · pendiente {TotalPending:0.##}";

        // ── Estado del envío para esta factura (cuántos ítems y peso lleva seleccionados) ──
        public int SelectedCount     => Items.Count(i => i.DispatchQuantity > 0);
        public decimal SelectedWeight => Items.Where(i => i.DispatchQuantity > 0).Sum(i => i.LineWeight);
        public bool HasSelection     => SelectedCount > 0;
        public string SelectionBadge => $"En envío: {SelectedCount} ítem(s) · {SelectedWeight:0.##} kg";

        /// <summary>Indica si esta factura es la que se está editando (resaltada).</summary>
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public void RefreshSelection()
        {
            OnPropertyChanged(nameof(SelectedCount));
            OnPropertyChanged(nameof(SelectedWeight));
            OnPropertyChanged(nameof(HasSelection));
            OnPropertyChanged(nameof(SelectionBadge));
        }

        public ShipmentBillRow(BillM bill, string clientName, List<DispatchItemViewModel> items)
        {
            Bill = bill;
            ClientName = clientName;
            Items = items;
        }
    }
}
