using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;

namespace SaebSMG.ViewModel
{
    public class AddFreighterViewModel : AddPersonViewModel
    {
        private readonly FreighterRepository _repository = new();
        private DateTime _entryDate = DateTime.Today;

        public DateTime EntryDate
        {
            get => _entryDate;
            set { _entryDate = value; OnPropertyChanged(nameof(EntryDate)); }
        }

        public override string Title => IsUpdate ? "Actualizar transportista" : "Nuevo transportista";

        public override void LoadFromPerson(Person person)
        {
            base.LoadFromPerson(person);
            if (person is Freighter f)
                EntryDate = f.EntryDate;
        }

        protected override Result Save()
        {
            var freighter = new Freighter(Cc, Name, LastName, LastName2, Phone, Address, EntryDate);
            return IsUpdate ? _repository.Update(freighter) : _repository.Create(freighter);
        }
    }
}
