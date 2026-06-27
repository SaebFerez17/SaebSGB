using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.View.Client;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Client
{
    /// <summary>
    /// Apartado "Clientes": tabla con todos los clientes activos. Cada fila tiene un botón
    /// que abre una ventana flotante con los materiales pendientes por entregarle y el
    /// historial completo de sus facturas.
    /// </summary>
    public class ClientBalanceViewModel : ViewModelBase
    {
        private readonly ClientRepository _clientRepo = new();
        private string _searchText = string.Empty;

        public ObservableCollection<Cliente> Clients { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); Load(); }
        }

        public string ResultSummary => $"{Clients.Count} cliente(s)";

        public ICommand OpenBalanceCommand { get; }
        public ICommand ClearSearchCommand { get; }

        public ClientBalanceViewModel()
        {
            OpenBalanceCommand = new ViewModelCommand(obj => OpenBalance(obj as Cliente), obj => obj is Cliente);
            ClearSearchCommand = new ViewModelCommand(_ => SearchText = string.Empty);
            Load();
        }

        private void Load()
        {
            Result result = _clientRepo.Search(SearchText, false, out List<Cliente> clients);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Clients.Clear();
            foreach (var c in clients) Clients.Add(c);
            OnPropertyChanged(nameof(ResultSummary));
        }

        private void OpenBalance(Cliente? client)
        {
            if (client == null) return;
            var vm = new ClientBalanceDialogViewModel(client);
            var dialog = new ClientBalanceDialog(vm) { Owner = Application.Current.MainWindow };
            dialog.ShowDialog();
        }
    }
}
