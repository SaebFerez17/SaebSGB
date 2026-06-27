using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.View.Dialogs;
using System.Collections;

namespace SaebSMG.ViewModel.Inventory
{
    public class StoreViewModel : CrudViewModel<Store>
    {
        private readonly StoreRepository _repository = new();

        protected override Result Search(string txt, bool isDeleted, out IList list)
        {
            Result result = _repository.Search(txt, isDeleted, out List<Store> items);
            list = items;
            return result;
        }

        protected override Result Activate(Store item) => _repository.Activate(item.Id);
        protected override Result Deactivate(Store item) => _repository.Deactivate(item.Id);

        protected override void OnOpenCreate()
        {
            var vm = new AddStoreViewModel();
            var dialog = new AddStoreDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        protected override void OnOpenUpdate(Store item)
        {
            var vm = new AddStoreViewModel();
            vm.LoadFromStore(item);
            var dialog = new AddStoreDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }


    }
}
