using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Repository.Kardex;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;


namespace SaebSMG.Controlador.Kardex
{
    internal class MovementsController
    {
        ItemMovementsRepository itemMovementsRepository;

        public MovementsController()
        {
            itemMovementsRepository = new ItemMovementsRepository();
        }

        public Result GetAll(out List<ItemMovements> movements)
        {
            Result result = itemMovementsRepository.GetAll(out movements);
            if (result.Success)
                return Result.Ok(EnumTypeStates.Success, result.Message);
            return Result.Fail(EnumTypeStates.Error,"Error al pedir todos los movimientos");
        }
        public Result CreateExit(int itemId, int storeId, decimal quantity, string reference, int referenceId, SqlConnection connection, SqlTransaction transaction)
        {
            if (itemId <= 0 || storeId <= 0 || quantity == 0 || string.IsNullOrEmpty(reference))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos inválidos");
            ItemMovements movement = new ItemMovements(itemId, storeId, quantity, EnumMovementType.Salida, DateTime.Now, reference, referenceId);
            return itemMovementsRepository.CreateAndUpdateInventory(movement, connection, transaction);
        }

        public Result CreateEntry(int itemId, int storeId, decimal quantity, string reference, int referenceId, SqlConnection connection, SqlTransaction transaction)
        {
            if (itemId <= 0 || storeId <= 0 || quantity == 0 || string.IsNullOrEmpty(reference))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos inválidos");
            ItemMovements movement = new ItemMovements(itemId, storeId, quantity, EnumMovementType.Entrada, DateTime.Now, reference, referenceId);
            return itemMovementsRepository.CreateAndUpdateInventory(movement, connection, transaction);
        }
        public Result GetAllWithDetails(out DataTable result)
        {
            return itemMovementsRepository.GetAllWithDetails(out result);
        }
    }
}