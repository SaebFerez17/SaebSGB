using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;

namespace SaebSMG.Controlador.Inventory
{
    internal class ItemController
    {
        private ItemRepository itemRepository;

        public ItemController()
        {
            itemRepository = new ItemRepository();
        }

        public Result GetAllItems(bool? i, out List<Item> items)
        {
            return itemRepository.GetAll(i, out items);
        }

        public Result SearchItems(string text, bool isDeletedView, out List<Item> items)
        {
            return isDeletedView
                ? itemRepository.SearchDeleted(text, out items)
                : itemRepository.Search(text, out items);
        }

        public Result CreateItem(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");
            if (!ValidateData(item))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            Result existResult = itemRepository.Exist(item.Code, out bool exists);
            if (!existResult.Success) return existResult;
            if (exists)
                return Result.Fail(EnumTypeStates.AlreadyExists, "Ya existe un ítem registrado con ese código");

            return itemRepository.Create(item);
        }

        public Result UpdateItem(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");
            if (!ValidateData(item))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            return itemRepository.Update(item);
        }

        public Result ActivateItem(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");

            return itemRepository.Activate(item);
        }

        public Result DeactivateItem(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");

            return itemRepository.Deactivate(item);
        }

        protected bool ValidateData(Item item)
        {
            return !string.IsNullOrWhiteSpace(item.Name);
        }

        public Result SearchItemsWithStock(string text, bool isDeleted, out DataTable result)
        {
            return itemRepository.SearchWithStock(text, isDeleted, out result);
        }
    }
}