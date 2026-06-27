using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;
using System.Linq;

namespace SaebSMG.Services
{
    public class ItemService
    {
        private readonly ItemRepository _itemRepo = new();

        // ── Queries ─────────────────────────────────────────────
        public Result GetAll(bool? isActive, out List<Item> items) =>
            _itemRepo.GetAll(isActive, out items);

        public Result SearchWithStock(string text, bool isDeleted, out DataTable result) =>
            _itemRepo.SearchWithStock(text, isDeleted, out result);

        // ── Create ──────────────────────────────────────────────
        public Result Create(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");
            if (!ValidateData(item))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            Result existResult = _itemRepo.Exist(item.Code, out bool exists);
            if (!existResult.Success) return existResult;
            if (exists)
                return Result.Fail(EnumTypeStates.AlreadyExists, "Ya existe un ítem con ese código");

            return _itemRepo.Create(item);
        }

        // ── Update ──────────────────────────────────────────────
        public Result Update(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");
            if (!ValidateData(item))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            return _itemRepo.Update(item);
        }

        // ── Activate / Deactivate ────────────────────────────────
        public Result Activate(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");
            return _itemRepo.Activate(item);
        }

        public Result Deactivate(Item item)
        {
            if (item == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Ítem inválido");
            return _itemRepo.Deactivate(item);
        }

        // ── Validation ──────────────────────────────────────────
        private bool ValidateData(Item item)
        {
            return !string.IsNullOrWhiteSpace(item.Name) && item.Code > 0;
        }
    }
}
