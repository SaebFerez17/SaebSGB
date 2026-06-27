using SaebSMG.Modelo.Factura;
using ShipmentModel = SaebSMG.Modelo.Entregas.Shipment;
using SaebSMG.Repository.Entregas;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace SaebSMG.ViewModel
{
    internal class HomeViewModel : ViewModelBase
    {
        private readonly ShipmentRepository _shipmentRepo = new();
        private readonly BillRepository _billRepo = new();
        private readonly LowStockAlertRepository _alertRepo = new();

        private int _pendingShipmentsCount;
        private int _todayBillsCount;
        private int _lowStockCount;

        public int PendingShipmentsCount
        {
            get => _pendingShipmentsCount;
            set { _pendingShipmentsCount = value; OnPropertyChanged(nameof(PendingShipmentsCount)); OnPropertyChanged(nameof(NoPendingShipments)); }
        }
        public int TodayBillsCount
        {
            get => _todayBillsCount;
            set { _todayBillsCount = value; OnPropertyChanged(nameof(TodayBillsCount)); OnPropertyChanged(nameof(NoTodayBills)); }
        }
        public int LowStockCount
        {
            get => _lowStockCount;
            set { _lowStockCount = value; OnPropertyChanged(nameof(LowStockCount)); }
        }

        public bool NoPendingShipments => _pendingShipmentsCount == 0;
        public bool NoTodayBills => _todayBillsCount == 0;

        public ObservableCollection<ShipmentModel> RecentPendingShipments { get; } = new();
        public ObservableCollection<BillM> TodayBills { get; } = new();

        public ICommand RefreshCommand { get; }

        public HomeViewModel()
        {
            RefreshCommand = new ViewModelCommand(_ => LoadData());
            LoadData();
        }

        private void LoadData()
        {
            if (_shipmentRepo.GetAllPending(out List<ShipmentModel> shipments).Success)
            {
                PendingShipmentsCount = shipments.Count;
                RecentPendingShipments.Clear();
                foreach (var s in shipments.Take(5))
                    RecentPendingShipments.Add(s);
            }

            if (_billRepo.GetByState(EnumBillState.Pending, out List<BillM> bills).Success)
            {
                var today = bills.Where(b => b.CreationDate.Date == DateTime.Today).ToList();
                TodayBillsCount = today.Count;
                TodayBills.Clear();
                foreach (var b in today.Take(5))
                    TodayBills.Add(b);
            }

            if (_alertRepo.GetCount(out int count).Success)
                LowStockCount = count;
        }
    }
}
