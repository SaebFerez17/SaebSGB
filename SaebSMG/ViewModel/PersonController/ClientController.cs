using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Controlador.PersonController
{
    internal class ClientController
    {
        private ClientRepository Repository;

        public ClientController()
        {
            Repository = new ClientRepository();
        }

        public Result Create(Cliente client)
        {
            if (client == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Cliente inválido");
            if (!ValidateData(client))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            Result existResult = Repository.Exist(client.Cc, out bool exists);
            if (!existResult.Success) return existResult;
            if (exists)
                return Result.Fail(EnumTypeStates.AlreadyExists, "Ya existe un cliente registrado con esa cédula");

            return Repository.Create(client);
        }

        public Result Update(Cliente client)
        {
            if (client == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Cliente inválido");
            if (!ValidateData(client))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            return Repository.Update(client);
        }

        public Result Activate(Cliente client)
        {
            if (client == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Cliente inválido");

            return Repository.Activate(client);
        }

        public Result Deactivate(Cliente client)
        {
            if (client == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Cliente inválido");

            return Repository.Deactivate(client);
        }

        public Result Search(string txt, bool isDeletedView, out List<Cliente> clients)
        {
            return Repository.Search(txt, isDeletedView, out clients);
        }

        protected bool ValidateData(Cliente client)
        {
            return !string.IsNullOrWhiteSpace(client.Name) &&
                   !string.IsNullOrWhiteSpace(client.LastName) &&
                   !string.IsNullOrWhiteSpace(client.Cc) && client.Cc.All(char.IsDigit) &&
                   !string.IsNullOrWhiteSpace(client.Phone) && client.Phone.All(char.IsDigit);
        }
    }
}