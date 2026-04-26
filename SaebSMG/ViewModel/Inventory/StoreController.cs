using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Controlador.Inventory
{
    internal class StoreController
    {
        private StoreRepository storeRepository;

        public StoreController()
        {
            storeRepository = new StoreRepository();
        }

        public Result GetAllStores(bool? isActive, out List<Store> stores)
        {
            return storeRepository.GetAll(isActive, out stores);
        }

        public Result Search(string txt, bool isDeleted, out List<Store> stores)
        {
            return storeRepository.Search(txt, isDeleted, out stores);
        }

        public Result GetStoreById(int id, out Store store)
        {
            return storeRepository.GetById(id, out store);
        }

        public Result CreateStore(Store store)
        {
            if (store == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Bodega inválida");
            if (!ValidateData(store))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            return storeRepository.Create(store);
        }

        public Result UpdateStore(Store store)
        {
            if (store == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Bodega inválida");
            if (!ValidateData(store))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            Result existResult = storeRepository.Exists(store.Id, out bool exists);
            if (!existResult.Success) return existResult;
            if (!exists)
                return Result.Fail(EnumTypeStates.NotFound, "La bodega no existe");

            return storeRepository.Update(store);
        }

        public Result ActivateStore(Store store)
        {
            if (store == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Bodega inválida");

            Result existResult = storeRepository.Exists(store.Id, out bool exists);
            if (!existResult.Success) return existResult;
            if (!exists)
                return Result.Fail(EnumTypeStates.NotFound, "La bodega no existe");

            return storeRepository.Activate(store.Id);
        }

        public Result DeactivateStore(Store store)
        {
            if (store == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Bodega inválida");

            Result existResult = storeRepository.Exists(store.Id, out bool exists);
            if (!existResult.Success) return existResult;
            if (!exists)
                return Result.Fail(EnumTypeStates.NotFound, "La bodega no existe");

            return storeRepository.Deactivate(store.Id);
        }

        protected bool ValidateData(Store store)
        {
            return !string.IsNullOrWhiteSpace(store.Name);
        }
    }
}