using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Person;
using SaebSMG.Services;
using SaebSMG.Tools;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SaebSMG.ViewModel.SupplierBill
{
    public class AddSupplierBillViewModel : ViewModelBase
    {
        private readonly SupplierBillService _service = new();
        private readonly SupplierRepository _supplierRepo = new();
        private readonly ItemRepository _itemRepo = new();
        private readonly StoreRepository _storeRepo = new();

        // ── Fields ──────────────────────────────────────────────
        private string _billNumber = string.Empty;
        private DateTime _creationDate = DateTime.Today;
        private Supplier? _selectedSupplier;
        private Item? _selectedItem;
        private Store? _selectedStore;
        private decimal _quantity = 1;
        private string _supplierSearch = string.Empty;
        private string _itemSearch = string.Empty;
        private string _errorMessage = string.Empty;

        // ── Source lists ─────────────────────────────────────────
        private List<Supplier> _allSuppliers = new();
        private List<Item> _allItems = new();

        // ── Collections ─────────────────────────────────────────
        public ObservableCollection<Supplier> FilteredSuppliers { get; } = new();
        public ObservableCollection<Item> FilteredItems { get; } = new();
        public ObservableCollection<Store> Stores { get; } = new();
        public ObservableCollection<SupplierBillDetailRow> Details { get; } = new();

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
        public Supplier? SelectedSupplier
        {
            get => _selectedSupplier;
            set { _selectedSupplier = value; OnPropertyChanged(nameof(SelectedSupplier)); }
        }
        public Item? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); }
        }
        public Store? SelectedStore
        {
            get => _selectedStore;
            set { _selectedStore = value; OnPropertyChanged(nameof(SelectedStore)); }
        }
        public decimal Quantity
        {
            get => _quantity;
            set { _quantity = Math.Max(1, value); OnPropertyChanged(nameof(Quantity)); }
        }
        public string SupplierSearch
        {
            get => _supplierSearch;
            set { _supplierSearch = value; OnPropertyChanged(nameof(SupplierSearch)); FilterSuppliers(value); }
        }
        public string ItemSearch
        {
            get => _itemSearch;
            set { _itemSearch = value; OnPropertyChanged(nameof(ItemSearch)); FilterItems(value); }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand AddDetailCommand    { get; }
        public ICommand RemoveDetailCommand { get; }
        public ICommand IncrementCommand    { get; }
        public ICommand DecrementCommand    { get; }
        public ICommand SaveCommand         { get; }
        public ICommand CancelCommand       { get; }

        // ── CloseAction ─────────────────────────────────────────
        public Action<bool>? CloseAction { get; set; }

        // ── Constructor ─────────────────────────────────────────
        public AddSupplierBillViewModel()
        {
            AddDetailCommand    = new ViewModelCommand(_ => AddDetail(), _ => SelectedItem != null && SelectedStore != null);
            RemoveDetailCommand = new ViewModelCommand(obj => RemoveDetail(obj as SupplierBillDetailRow));
            IncrementCommand    = new ViewModelCommand(_ => Quantity++);
            DecrementCommand    = new ViewModelCommand(_ => Quantity--);
            SaveCommand         = new ViewModelCommand(_ => Save());
            CancelCommand       = new ViewModelCommand(_ => CloseAction?.Invoke(false));

            LoadCombos();
        }

        // ── Private ──────────────────────────────────────────────
        private void LoadCombos()
        {
            _supplierRepo.GetAll(out List<Supplier> suppliers);
            _allSuppliers = suppliers;
            foreach (var s in suppliers) FilteredSuppliers.Add(s);

            _itemRepo.GetAll(true, out List<Item> items);
            _allItems = items;
            foreach (var i in items) FilteredItems.Add(i);

            _storeRepo.GetAll(true, out List<Store> stores);
            foreach (var s in stores) Stores.Add(s);
        }

        public void FilterSuppliers(string search)
        {
            FilteredSuppliers.Clear();
            var filtered = string.IsNullOrWhiteSpace(search)
                ? _allSuppliers
                : _allSuppliers.Where(s =>
                    s.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    s.Nit.ToString().Contains(search)).ToList();
            foreach (var s in filtered) FilteredSuppliers.Add(s);
        }

        public void FilterItems(string search)
        {
            FilteredItems.Clear();
            var filtered = string.IsNullOrWhiteSpace(search)
                ? _allItems
                : _allItems.Where(i =>
                    i.Code.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    i.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var i in filtered) FilteredItems.Add(i);
        }

        private void AddDetail()
        {
            if (SelectedItem == null || SelectedStore == null) return;

            if (Details.Any(d => d.ProductId == SelectedItem.Id && d.StoreId == SelectedStore.Id))
            {
                ErrorMessage = "This item has already been added for that store.";
                return;
            }

            ErrorMessage = string.Empty;
            Details.Add(new SupplierBillDetailRow(SelectedItem, SelectedStore, Quantity));
            SelectedItem = null;
            Quantity = 1;
        }

        private void RemoveDetail(SupplierBillDetailRow? row)
        {
            if (row != null) Details.Remove(row);
        }

        private void Save()
        {
            if (!int.TryParse(BillNumber, out int billNum) || billNum <= 0)
            { ErrorMessage = "Invalid bill number."; return; }
            if (SelectedSupplier == null)
            { ErrorMessage = "Select a supplier."; return; }
            if (!Details.Any())
            { ErrorMessage = "Add at least one item."; return; }

            ErrorMessage = string.Empty;

            var bill = new SaebSMG.Modelo.Factura.SupplierBill
            {
                BillNumber   = billNum,
                NitSupplier  = SelectedSupplier.Nit,
                CreationDate = CreationDate
            };

            var details = Details.Select(d => new SaebSMG.Modelo.Factura.SupplierBillDetail
            {
                ProductId = d.ProductId,
                StoreId   = d.StoreId,
                Quantity  = d.Quantity
            }).ToList();

            Result result = _service.CreateWithDetails(bill, details);

            if (!result.Success)
            { ErrorMessage = result.Message; return; }

            CloseAction?.Invoke(true);
        }
    }

    // ── Row helper ───────────────────────────────────────────────
    public class SupplierBillDetailRow : ViewModelBase
    {
        private decimal _quantity;

        public int ProductId { get; }
        public int StoreId   { get; }
        public string Code   { get; }
        public string Name   { get; }
        public string Store  { get; }
        public decimal Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); }
        }

        public SupplierBillDetailRow(Item item, Store store, decimal quantity)
        {
            ProductId = item.Id;
            StoreId   = store.Id;
            Code      = item.Code.ToString();
            Name      = item.Name;
            Store     = store.Name;
            _quantity = quantity;
        }
    }
}
