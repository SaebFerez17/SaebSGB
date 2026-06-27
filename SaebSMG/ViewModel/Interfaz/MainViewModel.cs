using FontAwesome.Sharp;
using SaebSMG.Model.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.View;
using SaebSMG.Repository.Inventory;
using SaebSMG.ViewModel.Balance;
using SaebSMG.ViewModel.Bill;
using SaebSMG.ViewModel.Client;
using SaebSMG.ViewModel.Inventory;
using SaebSMG.ViewModel.Kardex;
using SaebSMG.ViewModel.Shipment;
using SaebSMG.ViewModel.SupplierBill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Principal;
using System.Windows;
using System.Windows.Input;
using SaebSMG.View.Dialogs;



namespace SaebSMG.ViewModel
{
    public class MainViewModel: ViewModelBase
    {
        //Fields
        private UserAccount _currentUserAccount;
        private ViewModelBase _currentViewModel;
        private IUserReposirty userRepository;
        private readonly LowStockAlertRepository _alertRepo = new();
        private string _caption;
        private IconChar _icon;
        private int _alertCount;
        private bool _isUserMenuOpen;
        private bool _isLowStockSelected;

        //Properties
        public UserAccount CurrentUserAccount
        {
            get => _currentUserAccount;
            set
            {
                _currentUserAccount = value;
                OnPropertyChanged(nameof(CurrentUserAccount));
            }
        }
        public ViewModelBase CurrentViewModel
        {
            get
            {
                return _currentViewModel;
            }
            set 
            { 
                _currentViewModel = value; 
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }
        public string Caption { get => _caption; set { _caption = value; OnPropertyChanged(nameof(Caption)); } }
        public IconChar Icon { get => _icon; set { _icon = value; OnPropertyChanged(nameof(Icon)); } }
        public int AlertCount
        {
            get => _alertCount;
            set { _alertCount = value; OnPropertyChanged(nameof(AlertCount)); OnPropertyChanged(nameof(HasAlerts)); }
        }
        public bool HasAlerts => _alertCount > 0;

        public bool CanAccessBills  => Thread.CurrentPrincipal?.IsInRole("Admin") == true;
        public bool CanAccessTablas => Thread.CurrentPrincipal?.IsInRole("Admin") == true;
        public bool CanAccessUsers  => Thread.CurrentPrincipal?.IsInRole("Admin") == true;

        public bool IsUserMenuOpen
        {
            get => _isUserMenuOpen;
            set { _isUserMenuOpen = value; OnPropertyChanged(nameof(IsUserMenuOpen)); }
        }

        // Marca el RadioButton oculto del menú para deseleccionar las opciones visibles
        // cuando se muestran las alertas de stock bajo.
        public bool IsLowStockSelected
        {
            get => _isLowStockSelected;
            set { _isLowStockSelected = value; OnPropertyChanged(nameof(IsLowStockSelected)); }
        }

        //Commandos

        public ICommand ShowHomeViewCommand { get; }
        public ICommand ShowCustomerViewCommand { get; }
        public ICommand ShowClientViewCommand { get; }
        public ICommand ShowTablaViewCommand { get; }
        public ICommand ShowKardexViewCommand { get; }
        public ICommand ShowBillViewCommand { get; }
        public ICommand ShowSupplierBillViewCommand { get; }
        public ICommand ShowShipmentViewCommand { get; }
        public ICommand ShowItemViewCommand { get; }
        public ICommand ShowUserViewCommand { get; }
        public ICommand ShowBalanceViewCommand { get; }
        public ICommand ShowClientBalanceCommand { get; }
        public ICommand ShowLowStockAlertsCommand { get; }
        public ICommand ToggleUserMenuCommand { get; }
        public ICommand OpenProfileCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            userRepository = new UserRepository();

            //Iniciar comandos
            ShowHomeViewCommand = new ViewModelCommand(ExecuteShowHomeViewCommand);
            ShowCustomerViewCommand = new ViewModelCommand(ExecuteCustomerViewCommand);

            ShowClientViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new ClientViewModel();
                Caption = "Clientes";
                Icon = IconChar.UserGroup;
            });

            ShowTablaViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new TablaViewModel();
                Caption = "Tablas";
                Icon = IconChar.Table;
            });

            ShowKardexViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new KardexViewModel();
                Caption = "Kardex";
                Icon = IconChar.TableList;
            });

            ShowBillViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new BillViewModel();
                Caption = "Facturas";
                Icon = IconChar.File;
            });

            ShowSupplierBillViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new SupplierBillViewModel();
                Caption = "Ingresos";
                Icon = IconChar.Truck;
            });

            ShowShipmentViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new ShipmentViewModel();
                Caption = "Envíos";
                Icon = IconChar.TruckFast;
            });

            ShowItemViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new ItemViewModel();
                Caption = "Inventario";
                Icon = IconChar.BoxesStacked;
            });

            ShowUserViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new UserViewModel();
                Caption = "Usuarios";
                Icon = IconChar.Users;
            });

            ShowBalanceViewCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new BalanceViewModel();
                Caption = "Balance del día";
                Icon = IconChar.ScaleBalanced;
            });

            ShowClientBalanceCommand = new ViewModelCommand(_ => {
                CurrentViewModel = new ClientBalanceViewModel();
                Caption = "Clientes";
                Icon = IconChar.UserGroup;
            });

            ToggleUserMenuCommand = new ViewModelCommand(_ => IsUserMenuOpen = !IsUserMenuOpen);
            OpenProfileCommand    = new ViewModelCommand(_ => ExecuteOpenProfile());
            LogoutCommand         = new ViewModelCommand(_ => ExecuteLogout());

            ShowLowStockAlertsCommand = new ViewModelCommand(_ => {
                var vm = new LowStockAlertViewModel();
                vm.OnCountChanged = count => AlertCount = count;
                CurrentViewModel = vm;
                Caption = "Alertas de stock";
                Icon = IconChar.ExclamationTriangle;
                // Deselecciona la opción activa del menú principal.
                IsLowStockSelected = true;
            });

            ExecuteShowHomeViewCommand(null);
            LoadAlertCount();

            if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(new System.Windows.DependencyObject()))
            {
                LoadCurrentUserData();
            }
            else
            {
                CurrentUserAccount = new UserAccount
                {
                    Username = "",
                    DisplayName = "Sesion no iniciada",
                    Role = "",
                    ProfilePicture = null
                };
            }
        }

        public void LoadAlertCount()
        {
            _alertRepo.GetCount(out int count);
            AlertCount = count;
        }

        private void ExecuteCustomerViewCommand(object? obj)
        {
            CurrentViewModel = new HomeViewModel();
            Caption = "Clientes";
            Icon = IconChar.UserGroup;
        }

        private void ExecuteShowHomeViewCommand(object? obj)
        {
            CurrentViewModel = new HomeViewModel();
            Caption = "Inicio";
            Icon = IconChar.Home;
        }



        private void ExecuteOpenProfile()
        {
            IsUserMenuOpen = false;
            var vm = new ProfileViewModel();
            var dialog = new ProfileDialog(vm) { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadCurrentUserData();
        }

        private void ExecuteLogout()
        {
            IsUserMenuOpen = false;
            MessageBoxResult confirm = MessageBox.Show(
                "¿Deseas cerrar sesión?", "Cerrar sesión",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            Thread.CurrentPrincipal = new GenericPrincipal(
                new GenericIdentity(string.Empty), Array.Empty<string>());

            if (Application.Current is App app)
                app.ShowLogin();

            Application.Current.Windows.OfType<MainView>().FirstOrDefault()?.Close();
        }

        private void LoadCurrentUserData()
        {
            Result result = userRepository.GetByUsername(
                Thread.CurrentPrincipal.Identity.Name, out User user);

            if (result.Success && user != null)
            {
                CurrentUserAccount = new UserAccount
                {
                    Username = user.Username,
                    DisplayName = user.FullName,
                    Role = user.Role,
                    ProfilePicture = null
                };
            }

            else
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }
    }
}
