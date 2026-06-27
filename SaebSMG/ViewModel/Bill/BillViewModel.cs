using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Person;
using SaebSMG.Services;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using SaebSMG.View.Bill;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.ViewModel.Bill
{
    public class BillViewModel : ViewModelBase
    {
        private readonly BillService _service = new();
        private readonly ClientRepository _clientRepository = new();

        // ── Fields ──────────────────────────────────────────────
        private ObservableCollection<BillCardViewModel> _bills = new();
        private ObservableCollection<BillCardViewModel> _turnBills = new();
        private string _searchText = string.Empty;
        private EnumBillState _currentState = EnumBillState.Pending;
        private List<BillCardViewModel> _allBills = new();
        private bool _isHistoryMode = false;
        private BillHistoryViewModel? _history;

        // ── Properties ──────────────────────────────────────────
        public ObservableCollection<BillCardViewModel> Bills
        {
            get => _bills;
            set { _bills = value; OnPropertyChanged(nameof(Bills)); }
        }
        public ObservableCollection<BillCardViewModel> TurnBills
        {
            get => _turnBills;
            set { _turnBills = value; OnPropertyChanged(nameof(TurnBills)); }
        }
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); ApplyFilter(); }
        }
        public EnumBillState CurrentState
        {
            get => _currentState;
            set { _currentState = value; OnPropertyChanged(nameof(CurrentState)); LoadData(); }
        }

        public bool IsHistoryMode
        {
            get => _isHistoryMode;
            set { _isHistoryMode = value; OnPropertyChanged(nameof(IsHistoryMode)); OnPropertyChanged(nameof(IsPendingMode)); }
        }
        public bool IsPendingMode => !_isHistoryMode;

        public BillHistoryViewModel? History
        {
            get => _history;
            private set { _history = value; OnPropertyChanged(nameof(History)); }
        }

        // ── Commands ────────────────────────────────────────────
        public ICommand CreateBillCommand { get; }
        public ICommand SortByDateCommand { get; }
        public ICommand ShowPendingCommand { get; }
        public ICommand ShowHistoryCommand { get; }
        public ICommand MoveToTurnCommand { get; }
        public ICommand ReorderTurnCommand { get; }
        public ICommand ReorderListCommand { get; }

        // ── Constructor ─────────────────────────────────────────
        public BillViewModel()
        {
            CreateBillCommand = new ViewModelCommand(_ =>
            {
                var vm = new AddBillViewModel();
                var dialog = new AddBillDialog(vm) { Owner = Application.Current.MainWindow };
                if (dialog.ShowDialog() == true) LoadData();
            });
            SortByDateCommand = new ViewModelCommand(_ => SortByDate());
            ShowPendingCommand = new ViewModelCommand(_ =>
            {
                IsHistoryMode = false;
                CurrentState = EnumBillState.Pending;
            });
            ShowHistoryCommand = new ViewModelCommand(_ =>
            {
                if (History == null) History = new BillHistoryViewModel();
                else History.Load();
                IsHistoryMode = true;
            });
            MoveToTurnCommand = new ViewModelCommand(obj => MoveToTurn(obj as BillCardViewModel),
                                                     obj => obj is BillCardViewModel c && !c.IsInTurn && !c.IsLocked);
            ReorderTurnCommand = new ViewModelCommand(obj => ReorderTurn(obj));
            ReorderListCommand = new ViewModelCommand(obj => ReorderList(obj));

            LoadData();
        }

        // ── Load ────────────────────────────────────────────────
        public void LoadData()
        {
            var inTurn = TurnBills.ToList();

            Result result = _service.GetByState(CurrentState, out List<SaebSMG.Modelo.Factura.BillM> bills);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var allCards = bills.Select(b =>
            {
                _clientRepository.GetById($"{b.ClientId}", out Cliente client);
                string name = client != null ? $"{client.Name} {client.LastName}" : "Cliente desconocido";

                var existing = inTurn.FirstOrDefault(t => t.Bill.Id == b.Id);
                if (existing != null)
                {
                    existing.IsLocked = b.IsBlock; 
                    return existing;
                }

                var card = new BillCardViewModel(b, name, _service);
                card.OpenRequested += c =>
                {
                    var vm = new OpenBillViewModel(c.Bill);
                    var dialog = new OpenBillDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
                    if (dialog.ShowDialog() == true) LoadData();
                };
                card.Changed += _ => LoadData();
                card.RemoveRequested += c => RemoveFromTurn(c);
                return card;
            }).ToList();

            foreach (var card in allCards)
                card.LoadShipmentStatus();

            var priority = allCards
                .Where(c => c.Bill.Place == "Priority")
                .OrderBy(c => c.Bill.Position ?? int.MaxValue)
                .ToList();

            var list = allCards
                .Where(c => c.Bill.Place != "Priority")
                .OrderBy(c => c.Bill.Position ?? int.MaxValue)
                .ToList();

            if (!TurnBills.Any() && priority.Any())
            {
                foreach (var card in priority)
                    card.IsInTurn = true;
                TurnBills = new ObservableCollection<BillCardViewModel>(priority);
            }

            _allBills = list;
            AssignMissingPositions();
            ApplyFilter();
        }

        // ── Filter ───────────────────────────────────────────────
        private void ApplyFilter()
        {
            var source = string.IsNullOrWhiteSpace(SearchText)
                ? _allBills
                : _allBills.Where(c =>
                    c.Bill.BillNumber.ToString().Contains(SearchText) ||
                    c.ClientName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();

            source = source.Where(c => !c.IsInTurn).ToList();

            int total = source.Count;

            // Separar bloqueadas válidas (Pos <= total-1) y las que van al final
            var lockedValid = source
                .Where(c => c.IsLocked && (c.Bill.Position ?? int.MaxValue) < total)
                .ToList();
            var lockedAtEnd = source
                .Where(c => c.IsLocked && (c.Bill.Position ?? int.MaxValue) >= total)
                .OrderBy(c => c.Bill.Position ?? int.MaxValue)
                .ToList();
            var unlocked = source
                .Where(c => !c.IsLocked)
                .ToList();

            // Construir array del tamaño total
            var result = new BillCardViewModel?[total];

            // 1. Colocar bloqueadas válidas en su posición exacta
            foreach (var card in lockedValid)
            {
                int pos = card.Bill.Position!.Value;
                result[pos] = card;
            }

            // 2. Llenar huecos con no bloqueadas (en orden de su Position)
            int unlockedIdx = 0;
            for (int i = 0; i < total; i++)
            {
                if (result[i] == null && unlockedIdx < unlocked.Count)
                    result[i] = unlocked[unlockedIdx++];
            }

            // 3. Agregar bloqueadas que van al final
            var finalList = result.Where(c => c != null).Cast<BillCardViewModel>().ToList();
            finalList.AddRange(lockedAtEnd);

            Bills = new ObservableCollection<BillCardViewModel>(finalList);
        }

        private void SortByDate()
        {
            var locked = Bills
                .Where(c => c.IsLocked && (c.Bill.Position ?? int.MaxValue) < Bills.Count)
                .ToList();

            var lockedAtEnd = Bills
                .Where(c => c.IsLocked && (c.Bill.Position ?? int.MaxValue) >= Bills.Count)
                .OrderBy(c => c.Bill.Position ?? int.MaxValue)
                .ToList();

            var unlocked = Bills
                .Where(c => !c.IsLocked)
                .OrderByDescending(c => c.Bill.CreationDate)
                .ToList();

            var result = new BillCardViewModel?[Bills.Count];

            foreach (var card in locked)
            {
                int pos = card.Bill.Position!.Value;
                result[pos] = card;
            }

            int idx = 0;
            for (int i = 0; i < result.Length && idx < unlocked.Count; i++)
            {
                if (result[i] == null)
                    result[i] = unlocked[idx++];
            }

            var finalList = result.Where(c => c != null).Cast<BillCardViewModel>().ToList();
            finalList.AddRange(lockedAtEnd);

            Bills = new ObservableCollection<BillCardViewModel>(finalList);
        }

        // ── Turno ────────────────────────────────────────────────
        private void MoveToTurn(BillCardViewModel? card)
        {
            if (card == null || card.IsLocked || card.IsInTurn) return;
            card.Bill.Place = "Priority";
            card.IsInTurn = true;
            TurnBills.Add(card);
            _allBills.Remove(card);
            ApplyFilter();
            SaveTurnOrder();
        }

        private void RemoveFromTurn(BillCardViewModel card)
        {
            if (!card.IsInTurn) return;

            card.IsInTurn = false;
            TurnBills.Remove(card);

            int listPos = _allBills.Count;
            _service.MoveToList(card.Bill.Id, listPos);
            card.Bill.Place = "List";
            card.Bill.Position = listPos;

            _allBills.Add(card);
            ApplyFilter();
            SaveTurnOrder();
        }

        private void ReorderTurn(object? param)
        {
            if (param is not (BillCardViewModel dragged, BillCardViewModel target)) return;
            int fromIndex = TurnBills.IndexOf(dragged);
            int toIndex = TurnBills.IndexOf(target);
            if (fromIndex < 0 || toIndex < 0 || fromIndex == toIndex) return;
            TurnBills.Move(fromIndex, toIndex);
            SaveTurnOrder();
        }

        // ── Lista ────────────────────────────────────────────────
        private void ReorderList(object? param)
        {
            if (param is not (BillCardViewModel dragged, BillCardViewModel target)) return;
            if (dragged.IsLocked || target.IsLocked) return;

            // Trabajar solo con las no bloqueadas de Bills
            var unlocked = Bills.Where(c => !c.IsLocked).ToList();
            int fromIndex = unlocked.IndexOf(dragged);
            int toIndex = unlocked.IndexOf(target);
            if (fromIndex < 0 || toIndex < 0 || fromIndex == toIndex) return;

            unlocked.RemoveAt(fromIndex);
            unlocked.Insert(toIndex, dragged);

            // Recalcular posiciones de no bloqueadas
            // Los huecos son las posiciones de las bloqueadas válidas
            var lockedPositions = Bills
                .Where(c => c.IsLocked && (c.Bill.Position ?? int.MaxValue) < Bills.Count)
                .Select(c => c.Bill.Position!.Value)
                .ToHashSet();

            int unlockedIdx = 0;
            for (int i = 0; i < Bills.Count && unlockedIdx < unlocked.Count; i++)
            {
                if (!lockedPositions.Contains(i))
                {
                    unlocked[unlockedIdx].Bill.Position = i;
                    _service.MoveToList(unlocked[unlockedIdx].Bill.Id, i);
                    unlocked[unlockedIdx].Bill.Place = "List";
                    unlockedIdx++;
                }
            }

            // Sincronizar _allBills
            _allBills = _allBills
                .OrderBy(c => c.Bill.Position ?? int.MaxValue)
                .ToList();

            ApplyFilter();
        }

        // ── Persistencia ─────────────────────────────────────────
        private void SaveTurnOrder()
        {
            var ids = TurnBills.Select(c => c.Bill.Id).ToList();
            _service.SaveTurnOrder(ids);

            for (int i = 0; i < TurnBills.Count; i++)
            {
                TurnBills[i].Bill.Place = "Priority";
                TurnBills[i].Bill.Position = i;
            }
        }

        private void AssignMissingPositions()
        {
            var listWithoutPosition = _allBills
                .Where(c => c.Bill.Position == null)
                .ToList();

            for (int i = 0; i < listWithoutPosition.Count; i++)
            {
                int newPos = _allBills.IndexOf(listWithoutPosition[i]);
                _service.MoveToList(listWithoutPosition[i].Bill.Id, newPos);
                listWithoutPosition[i].Bill.Position = newPos;
                listWithoutPosition[i].Bill.Place = "List";
            }
        }
    }
}
