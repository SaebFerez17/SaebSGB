using SaebSMG.Model.Persona;
using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.View.Dialogs;
using System.Collections;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace SaebSMG.ViewModel
{
    public class FreighterViewModel : CrudViewModel<Freighter>
    {
        private readonly FreighterRepository _repository = new();

        protected override Result Search(string txt, bool isDeleted, out IList list)
        {
            Result result = _repository.Search(txt, isDeleted, out List<Freighter> items);
            list = items;
            return result;
        }

        protected override Result Activate(Freighter item) => _repository.Activate(item);
        protected override Result Deactivate(Freighter item) => _repository.Deactivate(item);

        protected override void OnOpenCreate()
        {
            var vm = new AddFreighterViewModel();
            var dialog = new AddFreighterDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        protected override void OnOpenUpdate(Freighter item)
        {
            var vm = new AddFreighterViewModel();
            vm.LoadFromPerson(item);
            var dialog = new AddFreighterDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }



    }
}
