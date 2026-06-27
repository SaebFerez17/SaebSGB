using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.View.Dialogs;
using System.Collections;

namespace SaebSMG.ViewModel
{
    public class SupplierViewModel : CrudViewModel<Supplier>
    {
        private readonly SupplierRepository _repository = new();

        protected override Result Search(string txt, bool isDeleted, out IList list)
        {
            Result result = _repository.Search(txt, isDeleted, out List<Supplier> items);
            list = items;
            return result;
        }

        protected override Result Activate(Supplier item) => _repository.Activate(item.Nit);
        protected override Result Deactivate(Supplier item) => _repository.Deactivate(item.Nit);

        protected override void OnOpenCreate()
        {
            var vm = new AddSupplierViewModel();
            var dialog = new AddSupplierDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        protected override void OnOpenUpdate(Supplier item)
        {
            var vm = new AddSupplierViewModel();
            vm.LoadFromSupplier(item);
            var dialog = new AddSupplierDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }
    }
}
