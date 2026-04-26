using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Controlador.PersonController
{
    internal class FreighterController
    {
        private FreighterRepository Repository;

        public FreighterController()
        {
            Repository = new FreighterRepository();
        }

        public Result Create(Freighter freighter)
        {
            if (freighter == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Transportista inválido");
            if (!ValidateData(freighter))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            Result existResult = Repository.Exist(freighter.Cc, out bool exists);
            if (!existResult.Success) return existResult;
            if (exists)
                return Result.Fail(EnumTypeStates.AlreadyExists, "Ya existe un transportista registrado con esa cédula");

            return Repository.Create(freighter);
        }

        public Result Update(Freighter freighter)
        {
            if (freighter == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Transportista inválido");
            if (!ValidateData(freighter))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            return Repository.Update(freighter);
        }

        public Result Activate(Freighter freighter)
        {
            if (freighter == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Transportista inválido");

            return Repository.Activate(freighter);
        }

        public Result Deactivate(Freighter freighter)
        {
            if (freighter == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Transportista inválido");

            return Repository.Deactivate(freighter);
        }

        public Result Search(string txt, bool isDeletedView, out List<Freighter> freighters)
        {
            return Repository.Search(txt, isDeletedView, out freighters);
        }

        protected bool ValidateData(Freighter freighter)
        {
            return !string.IsNullOrWhiteSpace(freighter.Name) &&
                   !string.IsNullOrWhiteSpace(freighter.LastName) &&
                   !string.IsNullOrWhiteSpace(freighter.Cc) && freighter.Cc.All(char.IsDigit) &&
                   !string.IsNullOrWhiteSpace(freighter.Phone) && freighter.Phone.All(char.IsDigit);
        }
    }
}