using SaebSMG.Model.Persona;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.View.Dialogs;
using System.Collections;
using System.Windows;

namespace SaebSMG.ViewModel
{
    public class ClientViewModel : CrudViewModel<Cliente>
    {
        private readonly ClientRepository _repository = new();

        protected string TypeObject => "cliente";

        protected override Result Search(string txt, bool isDeleted, out IList list)
        {
            Result result = _repository.Search(txt, isDeleted, out List<Cliente> clients);
            list = clients;
            return result;
        }

        protected override Result Activate(Cliente item) => _repository.Activate(item);
        protected override Result Deactivate(Cliente item) => _repository.Deactivate(item);

        protected override void OnOpenCreate()
        {
            var vm = new AddClientViewModel();
            var dialog = new AddPersonDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        protected override void OnOpenUpdate(Cliente item)
        {
            var vm = new AddClientViewModel();
            vm.LoadFromPerson(item);
            var dialog = new AddPersonDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }
    }
}
