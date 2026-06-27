using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;

namespace SaebSMG.ViewModel
{
    public class AddClientViewModel : AddPersonViewModel
    {
        private readonly ClientRepository _repository = new();

        public override string Title => IsUpdate ? "Actualizar cliente" : "Nuevo cliente";

        protected override Result Save()
        {
            var client = new Cliente(Cc, Name, LastName, LastName2, Phone, Address);
            return IsUpdate ? _repository.Update(client) : _repository.Create(client);
        }
    }
}
