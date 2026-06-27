using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Inventory
{
    public class LowStockAlertViewModel : ViewModelBase
    {
        private readonly LowStockAlertRepository _repo = new();

        private ObservableCollection<DataRowView> _alerts = new();
        public ObservableCollection<DataRowView> Alerts
        {
            get => _alerts;
            set { _alerts = value; OnPropertyChanged(nameof(Alerts)); }
        }

        private int _count;
        public int Count
        {
            get => _count;
            set { _count = value; OnPropertyChanged(nameof(Count)); }
        }

        public ICommand RefreshCommand { get; }

        public Action<int>? OnCountChanged { get; set; }

        public LowStockAlertViewModel()
        {
            RefreshCommand = new ViewModelCommand(_ => LoadData());
            LoadData();
        }

        public void LoadData()
        {
            Result result = _repo.GetAllWithDetails(out DataTable dt);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Alerts = new ObservableCollection<DataRowView>(dt.DefaultView.Cast<DataRowView>());
            Count = dt.Rows.Count;
            OnCountChanged?.Invoke(Count);
        }
    }
}
