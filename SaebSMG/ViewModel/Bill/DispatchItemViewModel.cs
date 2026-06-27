using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;

namespace SaebSMG.ViewModel.Bill
{
    public class DispatchItemViewModel : ViewModelBase
    {
        private decimal _dispatchQuantity = 0;
        private Store? _selectedStore;

        public BillDetail Detail { get; }
        public string Code { get; }
        public string Name { get; }
        public decimal Pending { get; }
        public decimal Weight { get; }
        public List<Store> Stores { get; }

        // Contexto de la factura de origen (para mostrar al armar un envío multi-factura).
        public int BillNumber { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string BillLabel => $"Factura #{BillNumber}";
        /// <summary>Clave/título para agrupar el consolidado del envío por factura.</summary>
        public string BillGroupHeader => $"Factura #{BillNumber}  ·  {ClientName}";

        /// <summary>Se dispara cuando cambia la cantidad a despachar, para que el padre recalcule el peso total.</summary>
        public event Action? DispatchQuantityChanged;

        public decimal DispatchQuantity
        {
            get => _dispatchQuantity;
            set
            {
                if (value < 0) value = 0;
                if (value > Pending) value = Pending;
                _dispatchQuantity = value;
                OnPropertyChanged(nameof(DispatchQuantity));
                OnPropertyChanged(nameof(LineWeight));
                DispatchQuantityChanged?.Invoke();
            }
        }

        /// <summary>Peso de esta línea (cantidad a despachar × peso unitario).</summary>
        public decimal LineWeight => DispatchQuantity * Weight;
        public Store? SelectedStore
        {
            get => _selectedStore;
            set { _selectedStore = value; OnPropertyChanged(nameof(SelectedStore)); }
        }

        public System.Windows.Input.ICommand IncrementCommand { get; }
        public System.Windows.Input.ICommand DecrementCommand { get; }

        public DispatchItemViewModel(BillDetail detail, string code, string name, decimal pending, decimal weight, List<Store> stores)
        {
            Detail  = detail;
            Code    = code;
            Name    = name;
            Pending = pending;
            Weight  = weight;
            Stores  = stores;

            if (stores.Any()) SelectedStore = stores.First();

            IncrementCommand = new ViewModelCommand(_ => DispatchQuantity++);
            DecrementCommand = new ViewModelCommand(_ => DispatchQuantity--);
        }
    }
}
