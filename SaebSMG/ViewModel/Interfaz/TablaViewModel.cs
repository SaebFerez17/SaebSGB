using FontAwesome.Sharp;
using SaebSMG.ViewModel.Inventory;
using System.Windows.Input;

namespace SaebSMG.ViewModel
{
    public class TablaViewModel : ViewModelBase
    {
        // ── Fields ──────────────────────────────────────────────
        private ViewModelBase _currentTableViewModel;

        // ── Properties ──────────────────────────────────────────
        public ViewModelBase CurrentTableViewModel
        {
            get => _currentTableViewModel;
            set { _currentTableViewModel = value; OnPropertyChanged(nameof(CurrentTableViewModel)); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand ShowClientCommand     { get; }
        public ICommand ShowSupplierCommand   { get; }
        public ICommand ShowFreighterCommand  { get; }
        public ICommand ShowStoreCommand      { get; }

        // ── Constructor ─────────────────────────────────────────
        public TablaViewModel()
        {
            ShowClientCommand    = new ViewModelCommand(_ => CurrentTableViewModel = new ClientViewModel());
            ShowSupplierCommand  = new ViewModelCommand(_ => CurrentTableViewModel = new SupplierViewModel());
            ShowFreighterCommand = new ViewModelCommand(_ => CurrentTableViewModel = new FreighterViewModel());
            ShowStoreCommand     = new ViewModelCommand(_ => CurrentTableViewModel = new StoreViewModel());

            // Vista por defecto
            CurrentTableViewModel = new ClientViewModel();
        }
    }
}
