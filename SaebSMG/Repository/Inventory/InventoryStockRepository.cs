using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Inventory
{
    internal class InventoryStockRepository
    {
        public InventoryStockRepository() { }

        public Result GetAll(out List<InventoryStock> rows)
        {
            rows = new List<InventoryStock>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                rows = connection.Query<InventoryStock>("SELECT ItemId,StoreId,Stock FROM InventoryStock ORDER BY ItemId ASC").ToList();
                return Result.Ok(EnumTypeStates.Success, "Inventario obtenido correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByStore(int storeId, out List<InventoryStock> rows)
        {
            rows = new List<InventoryStock>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                rows = connection.Query<InventoryStock>(
                    "SELECT ItemId,StoreId,Stock FROM InventoryStock WHERE StoreId = @storeId ORDER BY ItemId ASC",
                    new { storeId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Inventario por bodega obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByItem(int itemId, out List<InventoryStock> rows)
        {
            rows = new List<InventoryStock>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                rows = connection.Query<InventoryStock>(
                    "SELECT ItemId,StoreId,Stock FROM InventoryStock WHERE ItemId = @itemId ORDER BY StoreId ASC",
                    new { itemId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Inventario por item obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetRow(int itemId, int storeId, out InventoryStock row)
        {
            row = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                row = connection.QueryFirstOrDefault<InventoryStock>(
                    "SELECT ItemId,StoreId,Stock FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId",
                    new { itemId, storeId }
                );
                return Result.Ok(EnumTypeStates.Success, "Fila obtenida");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result ExistsRow(int itemId, int storeId, out bool exists)
        {
            exists = false;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId) THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { itemId, storeId });
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result EnsureRow(int itemId, int storeId, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "IF NOT EXISTS (SELECT 1 FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId) INSERT INTO InventoryStock (ItemId,StoreId,Stock) VALUES (@itemId,@storeId,0)";
                connection.Execute(sql, new { itemId, storeId }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Fila asegurada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetStock(int itemId, int storeId, out decimal stock)
        {
            stock = 0;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT Stock FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId";
                stock = connection.ExecuteScalar<decimal>(sql, new { itemId, storeId });
                return Result.Ok(EnumTypeStates.Success, "Stock obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result AddStock(int itemId, int storeId, decimal qty, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                connection.Execute(
                    "UPDATE InventoryStock SET Stock = Stock + @qty WHERE ItemId = @itemId AND StoreId = @storeId",
                    new { itemId, storeId, qty }, transaction);

                decimal newStock = connection.ExecuteScalar<decimal>(
                    "SELECT Stock FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId",
                    new { itemId, storeId }, transaction);

                decimal minStock = connection.ExecuteScalar<decimal>(
                    "SELECT MinStock FROM Items WHERE Id = @itemId",
                    new { itemId }, transaction);

                return new LowStockAlertRepository().Sync(itemId, storeId, newStock, minStock, connection, transaction);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result RemoveStock(int itemId, int storeId, decimal qty, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                connection.Execute(
                    "UPDATE InventoryStock SET Stock = Stock - @qty WHERE ItemId = @itemId AND StoreId = @storeId",
                    new { itemId, storeId, qty }, transaction);

                decimal newStock = connection.ExecuteScalar<decimal>(
                    "SELECT Stock FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId",
                    new { itemId, storeId }, transaction);

                decimal minStock = connection.ExecuteScalar<decimal>(
                    "SELECT MinStock FROM Items WHERE Id = @itemId",
                    new { itemId }, transaction);

                return new LowStockAlertRepository().Sync(itemId, storeId, newStock, minStock, connection, transaction);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result CanRemove(int itemId, int storeId, decimal qty, out bool canRemove, SqlConnection connection, SqlTransaction transaction)
        {
            canRemove = false;
            try
            {
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM InventoryStock WHERE ItemId = @itemId AND StoreId = @storeId AND Stock >= @qty) THEN 1 ELSE 0 END AS bit)";
                canRemove = connection.ExecuteScalar<bool>(sql, new { itemId, storeId, qty }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}