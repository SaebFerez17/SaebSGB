using SaebSMG.Model.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.View.Dialogs;
using System.Collections;
using System.Collections.Generic;

namespace SaebSMG.ViewModel
{
    public class UserViewModel : CrudViewModel<User>
    {
        private readonly UserRepository _repository = new();

        protected override Result Search(string txt, bool isDeleted, out IList list)
        {
            Result result = _repository.Search(txt, isDeleted, out List<User> users);
            list = users;
            return result;
        }

        protected override Result Activate(User item) => _repository.Activate(item.Id);
        protected override Result Deactivate(User item) => _repository.Remove(item.Id);

        protected override void OnOpenCreate()
        {
            var vm = new AddUserViewModel();
            var dialog = new AddUserDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }

        protected override void OnOpenUpdate(User item)
        {
            var vm = new AddUserViewModel();
            vm.LoadFromUser(item);
            var dialog = new AddUserDialog(vm) { Owner = System.Windows.Application.Current.MainWindow };
            if (dialog.ShowDialog() == true) LoadData();
        }
    }
}
