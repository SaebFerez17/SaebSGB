using SaebSMG.Tools;
using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel
{
    public abstract class CrudViewModel<T> : ViewModelBase
    {
        // ── Fields ──────────────────────────────────────────────
        private ObservableCollection<T> _items = new();
        private string _searchText = string.Empty;
        private bool _isDeletedView = false;
        private T? _selectedItem;
        private string _toggleDeletedLabel = "Eliminados";

        // ── Properties ──────────────────────────────────────────
        public ObservableCollection<T> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(nameof(Items)); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                LoadData();
            }
        }

        public bool IsDeletedView
        {
            get => _isDeletedView;
            set { _isDeletedView = value; OnPropertyChanged(nameof(IsDeletedView)); }
        }

        public T? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); }
        }

        public string ToggleDeletedLabel
        {
            get => _toggleDeletedLabel;
            set { _toggleDeletedLabel = value; OnPropertyChanged(nameof(ToggleDeletedLabel)); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand OpenCreateCommand { get; }
        public ICommand OpenUpdateCommand { get; }
        public ICommand ToggleDeletedCommand { get; }
        public ICommand ActivateDeactivateCommand { get; }
        public ICommand ClearSearchCommand { get; }

        // ── Constructor ─────────────────────────────────────────
        protected CrudViewModel()
        {
            OpenCreateCommand          = new ViewModelCommand(_ => OpenCreate());
            OpenUpdateCommand          = new ViewModelCommand(obj => OpenUpdate(obj), obj => obj != null);
            ToggleDeletedCommand       = new ViewModelCommand(_ => ToggleDeleted());
            ActivateDeactivateCommand  = new ViewModelCommand(obj => ToggleActivation(obj), obj => obj != null);
            ClearSearchCommand         = new ViewModelCommand(_ => SearchText = string.Empty);

            LoadData();
        }

        // ── Public ──────────────────────────────────────────────
        public void LoadData()
        {
            Result result = Search(SearchText, IsDeletedView, out IList list);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Items = new ObservableCollection<T>(list.Cast<T>());
        }

        // ── Private helpers ─────────────────────────────────────
        private void ToggleDeleted()
        {
            IsDeletedView = !IsDeletedView;
            ToggleDeletedLabel = IsDeletedView ? "Activos" : "Eliminados";
            LoadData();
        }

        private void ToggleActivation(object? obj)
        {
            if (obj is not T item) return;
            Result result = IsDeletedView ? Activate(item) : Deactivate(item);
            if (!result.Success)
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            LoadData();
        }

        private void OpenUpdate(object? obj)
        {
            if (obj is not T item) return;
            OnOpenUpdate(item);
        }

        // ── Abstract / virtual ──────────────────────────────────
        protected abstract Result Search(string txt, bool isDeleted, out IList list);
        protected abstract Result Activate(T item);
        protected abstract Result Deactivate(T item);
        protected abstract void OnOpenCreate();
        protected abstract void OnOpenUpdate(T item);

        private void OpenCreate() => OnOpenCreate();
    }
}
