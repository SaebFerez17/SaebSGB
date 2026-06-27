using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Person;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Bill
{
    public class AddBillViewModel : ViewModelBase
    {
        private readonly BillService _service = new();
        private readonly ClientRepository _clientRepo = new();
        private readonly ItemRepository _itemRepo = new();

        // ── Fields ──────────────────────────────────────────────
        private string _billNumber = string.Empty;
        private DateTime _creationDate = DateTime.Today;
        private string _address = string.Empty;
        private Cliente? _selectedClient;
        private Item? _selectedItem;
        private decimal _quantity = 1;
        private string _itemSearch = string.Empty;
        private string _clientSearch = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isUpdate;
        private int _billId;

        // ── Source lists ─────────────────────────────────────────
        private List<Item> _allItems = new();
        private List<Cliente> _allClients = new();

        // ── Collections ─────────────────────────────────────────
        public ObservableCollection<Cliente> FilteredClients { get; } = new();
        public ObservableCollection<Item> FilteredItems { get; } = new();
        public ObservableCollection<BillDetailRow> Details { get; } = new();

        // ── Properties ──────────────────────────────────────────
        public string BillNumber
        {
            get => _billNumber;
            set { _billNumber = value; OnPropertyChanged(nameof(BillNumber)); }
        }
        public DateTime CreationDate
        {
            get => _creationDate;
            set { _creationDate = value; OnPropertyChanged(nameof(CreationDate)); }
        }
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }
        public Cliente? SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(nameof(SelectedClient)); }
        }
        public Item? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); }
        }
        public decimal Quantity
        {
            get => _quantity;
            set { _quantity = Math.Max(1, value); OnPropertyChanged(nameof(Quantity)); }
        }
        public string ItemSearch
        {
            get => _itemSearch;
            set { _itemSearch = value; OnPropertyChanged(nameof(ItemSearch)); FilterItems(); }
        }
        public string ClientSearch
        {
            get => _clientSearch;
            set { _clientSearch = value; OnPropertyChanged(nameof(ClientSearch)); FilterClients(); }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }
        public bool IsUpdate
        {
            get => _isUpdate;
            set { _isUpdate = value; OnPropertyChanged(nameof(IsUpdate)); OnPropertyChanged(nameof(Title)); }
        }
        public string Title => IsUpdate ? "Editar factura" : "Nueva factura";

        // ── Commands ────────────────────────────────────────────
        public ICommand AddDetailCommand    { get; }
        public ICommand RemoveDetailCommand { get; }
        public ICommand IncrementCommand    { get; }
        public ICommand DecrementCommand    { get; }
        public ICommand SaveCommand         { get; }
        public ICommand CancelCommand       { get; }
        public ICommand CreateItemCommand   { get; }

        // ── CloseAction ─────────────────────────────────────────
        public Action<bool>? CloseAction { get; set; }

        // ── Constructor ─────────────────────────────────────────
        public AddBillViewModel()
        {
            AddDetailCommand    = new ViewModelCommand(_ => AddDetail(), _ => SelectedItem != null);
            RemoveDetailCommand = new ViewModelCommand(obj => RemoveDetail(obj as BillDetailRow));
            IncrementCommand    = new ViewModelCommand(_ => Quantity++);
            DecrementCommand    = new ViewModelCommand(_ => Quantity--);
            SaveCommand         = new ViewModelCommand(_ => Save());
            CancelCommand       = new ViewModelCommand(_ => CloseAction?.Invoke(false));
            CreateItemCommand   = new ViewModelCommand(_ => { }); // TODO: migrar AddItemDialog

            LoadCombos();
        }

        // ── Load para edición ────────────────────────────────────
        public void LoadFromBill(BillM bill, List<BillDetail> details)
        {
            IsUpdate = true;
            _billId = bill.Id;
            BillNumber = bill.BillNumber.ToString();
            CreationDate = bill.CreationDate;
            Address = bill.Address;
            SelectedClient = _allClients.FirstOrDefault(c => c.Id == bill.ClientId);

            foreach (var d in details)
            {
                var item = _allItems.FirstOrDefault(i => i.Id == d.ProductId);
                if (item != null)
                    Details.Add(new BillDetailRow(d.Id, item, d.Quantity));
            }
        }

        // ── Private ──────────────────────────────────────────────
        private void LoadCombos()
        {
            _clientRepo.GetAll(true, out List<Cliente> clients);
            _allClients = clients;
            foreach (var c in clients) FilteredClients.Add(c);

            _itemRepo.GetAll(true, out List<Item> items);
            _allItems = items;
            foreach (var i in items) FilteredItems.Add(i);
        }

        public void FilterItems(string search)
        {
            _itemSearch = search;
            FilteredItems.Clear();
            var filtered = string.IsNullOrWhiteSpace(search)
                ? _allItems
                : _allItems.Where(i =>
                    i.Code.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    i.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var i in filtered) FilteredItems.Add(i);
        }

        public void FilterClients(string search)
        {
            _clientSearch = search;
            FilteredClients.Clear();
            var filtered = string.IsNullOrWhiteSpace(search)
                ? _allClients
                : _allClients.Where(c =>
                    c.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Cc.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var c in filtered) FilteredClients.Add(c);
        }

        private void FilterItems() => FilterItems(_itemSearch);
        private void FilterClients() => FilterClients(_clientSearch);

        private void AddDetail()
        {
            if (SelectedItem == null) return;
            if (Details.Any(d => d.ProductId == SelectedItem.Id))
            {
                ErrorMessage = "Este artículo ya fue agregado.";
                return;
            }
            ErrorMessage = string.Empty;
            Details.Add(new BillDetailRow(0, SelectedItem, Quantity));
            Quantity = 1;
            SelectedItem = null;
        }

        private void RemoveDetail(BillDetailRow? row)
        {
            if (row != null) Details.Remove(row);
        }

        private void Save()
        {
            if (!int.TryParse(BillNumber, out int billNum) || billNum <= 0)
            { ErrorMessage = "Código de factura inválido."; return; }
            if (SelectedClient == null)
            { ErrorMessage = "Selecciona un cliente."; return; }
            if (!Details.Any())
            { ErrorMessage = "Agrega al menos un ítem."; return; }

            ErrorMessage = string.Empty;

            var bill = new BillM
            {
                Id = _billId,
                BillNumber = billNum,
                CreationDate = CreationDate,
                ClientId = SelectedClient.Id,
                Address = Address,
                State = EnumBillState.Pending
            };

            var details = Details.Select(d => new BillDetail
            {
                Id = d.Id,
                ProductId = d.ProductId,
                Quantity = d.Quantity
            }).ToList();

            Result result = IsUpdate
                ? _service.UpdateWithDetails(bill, details)
                : _service.CreateWithDetails(bill, details);

            if (!result.Success)
            { ErrorMessage = result.Message; return; }

            CloseAction?.Invoke(true);
        }
    }

    // ── Row helper ───────────────────────────────────────────────
    public class BillDetailRow : ViewModelBase
    {
        private decimal _quantity;

        public int Id        { get; }
        public int ProductId { get; }
        public string Code   { get; }
        public string Name   { get; }
        public decimal Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); }
        }

        public BillDetailRow(int id, Item item, decimal quantity)
        {
            Id = id;
            ProductId = item.Id;
            Code = item.Code.ToString();
            Name = item.Name;
            _quantity = quantity;
        }
    }
}
