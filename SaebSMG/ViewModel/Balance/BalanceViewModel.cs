using SaebSMG.Modelo.Balance;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.View.Shipment;
using SaebSMG.ViewModel.Shipment;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Balance
{
    public class BalanceViewModel : ViewModelBase
    {
        private static readonly CultureInfo Es = new("es-ES");

        private readonly BalanceService _service = new();

        private DateTime _selectedDate = DateTime.Today;
        private bool _showBillMovements = true;

        // ── Properties ──────────────────────────────────────────
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(nameof(SelectedDate)); OnPropertyChanged(nameof(DateLabel)); Load(); }
        }

        public ObservableCollection<BillActivityCard> BillActivities { get; } = new();
        public ObservableCollection<BalanceMovementLine> Movements { get; } = new();

        /// <summary>Pestaña activa: true = "Movimiento de factura", false = "Movimientos de mercancía".</summary>
        public bool ShowBillMovements
        {
            get => _showBillMovements;
            set { _showBillMovements = value; OnPropertyChanged(nameof(ShowBillMovements)); OnPropertyChanged(nameof(ShowMerchandise)); }
        }
        public bool ShowMerchandise => !_showBillMovements;

        public bool HasBillActivities => BillActivities.Count > 0;
        public bool NoBillActivities  => BillActivities.Count == 0;
        public bool HasMovements      => Movements.Count > 0;
        public bool NoMovements       => Movements.Count == 0;

        public string DateLabel
        {
            get
            {
                string s = SelectedDate.ToString("dddd dd 'de' MMMM, yyyy", Es);
                return s.Length > 0 ? char.ToUpper(s[0]) + s.Substring(1) : s;
            }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand TodayCommand              { get; }
        public ICommand RefreshCommand            { get; }
        public ICommand ShowBillMovementsCommand  { get; }
        public ICommand ShowMerchandiseCommand    { get; }
        public ICommand OpenShipmentCommand       { get; }

        // ── Constructor ─────────────────────────────────────────
        public BalanceViewModel()
        {
            TodayCommand             = new ViewModelCommand(_ => SelectedDate = DateTime.Today);
            RefreshCommand           = new ViewModelCommand(_ => Load());
            ShowBillMovementsCommand = new ViewModelCommand(_ => ShowBillMovements = true);
            ShowMerchandiseCommand   = new ViewModelCommand(_ => ShowBillMovements = false);
            OpenShipmentCommand      = new ViewModelCommand(OpenShipment);
            Load();
        }

        // ── Load ────────────────────────────────────────────────
        private void Load()
        {
            Result activityResult = _service.GetDayBillActivity(SelectedDate, out var cards);
            if (!activityResult.Success)
            {
                ShowErrorDeferred(activityResult.Message);
                return;
            }

            BillActivities.Clear();
            foreach (var c in cards) BillActivities.Add(c);

            Result movementsResult = _service.GetDayMovements(SelectedDate, out var movements);
            if (!movementsResult.Success)
            {
                ShowErrorDeferred(movementsResult.Message);
                return;
            }

            Movements.Clear();
            foreach (var m in movements) Movements.Add(m);

            OnPropertyChanged(nameof(HasBillActivities));
            OnPropertyChanged(nameof(NoBillActivities));
            OnPropertyChanged(nameof(HasMovements));
            OnPropertyChanged(nameof(NoMovements));
        }

        // ── Open shipment ───────────────────────────────────────
        private void OpenShipment(object? param)
        {
            if (param == null) return;
            int shipmentId = Convert.ToInt32(param);
            if (shipmentId <= 0) return;

            var vm = new ShipmentDetailViewModel(shipmentId);
            var dialog = new ShipmentDetailDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) Load();
        }

        // Difiere el error para no llamar a MessageBox.Show() durante la navegación
        // (dispatcher suspendido), lo que lanzaría una InvalidOperationException.
        private static void ShowErrorDeferred(string message)
        {
            Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error)));
        }
    }
}
