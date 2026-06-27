using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;

namespace SaebSMG.Repository.Kardex
{
    internal class ItemMovementsRepository
    {
        public ItemMovementsRepository() { }

        public Result GetAll(out List<ItemMovements> movements)
        {
            movements = new List<ItemMovements>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                movements = connection.Query<ItemMovements>(
                    "SELECT ItemId,StoreId,Quantity,MovementType,MovementDate,Reference,ReferenceId FROM ItemMovements ORDER BY MovementDate DESC"
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Movimientos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByStore(int storeId, out List<ItemMovements> movements)
        {
            movements = new List<ItemMovements>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                movements = connection.Query<ItemMovements>(
                    "SELECT ItemId,StoreId,Quantity,MovementType,MovementDate,Reference,ReferenceId FROM ItemMovements WHERE StoreId = @storeId ORDER BY MovementDate DESC",
                    new { storeId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Movimientos por bodega obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByItem(int itemId, out List<ItemMovements> movements)
        {
            movements = new List<ItemMovements>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                movements = connection.Query<ItemMovements>(
                    "SELECT ItemId,StoreId,Quantity,MovementType,MovementDate,Reference,ReferenceId FROM ItemMovements WHERE ItemId = @itemId ORDER BY MovementDate DESC",
                    new { itemId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Movimientos por item obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByItemAndStore(int itemId, int storeId, out List<ItemMovements> movements)
        {
            movements = new List<ItemMovements>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                movements = connection.Query<ItemMovements>(
                    "SELECT ItemId,StoreId,Quantity,MovementType,MovementDate,Reference,ReferenceId FROM ItemMovements WHERE ItemId = @itemId AND StoreId = @storeId ORDER BY MovementDate DESC",
                    new { itemId, storeId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Movimientos por item y bodega obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByDateRange(int storeId, DateTime from, DateTime to, out List<ItemMovements> movements)
        {
            movements = new List<ItemMovements>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT ItemId,StoreId,Quantity,MovementType,MovementDate,Reference,ReferenceId FROM ItemMovements WHERE StoreId = @storeId AND MovementDate >= @from AND MovementDate < @to ORDER BY MovementDate DESC";
                movements = connection.Query<ItemMovements>(sql, new { storeId, from, to }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Movimientos por rango de fecha obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Create(ItemMovements movement)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "INSERT INTO ItemMovements (ItemId,StoreId,Quantity,MovementType,MovementDate,Reference) VALUES (@ItemId,@StoreId,@Quantity,@MovementType,@MovementDate,@Reference)";
                connection.Execute(sql, new { movement.ItemId, movement.StoreId, movement.Quantity, movement.MovementType, movement.MovementDate, movement.Reference });
                return Result.Ok(EnumTypeStates.Created, "Movimiento creado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result CreateAndUpdateInventory(ItemMovements movement, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                InventoryStockRepository inventoryRepo = new InventoryStockRepository();

                Result ensureResult = inventoryRepo.EnsureRow(movement.ItemId, movement.StoreId, connection, transaction);
                if (!ensureResult.Success) return ensureResult;

                string insertSql = "INSERT INTO ItemMovements (ItemId,StoreId,Quantity,MovementType,MovementDate,Reference,ReferenceId) VALUES (@ItemId,@StoreId,@Quantity,@MovementType,@MovementDate,@Reference,@ReferenceId)";
                connection.Execute(insertSql, new { movement.ItemId, movement.StoreId, movement.Quantity, movement.MovementType, movement.MovementDate, movement.Reference, movement.ReferenceId }, transaction);

                Result stockResult = movement.MovementType == EnumMovementType.Entrada
                    ? inventoryRepo.AddStock(movement.ItemId, movement.StoreId, movement.Quantity, connection, transaction)
                    : inventoryRepo.RemoveStock(movement.ItemId, movement.StoreId, movement.Quantity, connection, transaction);

                return stockResult;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result GetAllWithDetails(out DataTable result)
        {
            result = new DataTable();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                string sql = @"
            SELECT 
                m.Id,
                i.Code        AS Código,
                i.Name        AS Ítem,
                st.Name       AS Bodega,
                m.Quantity    AS Cantidad,
                m.MovementType,
                m.MovementDate AS Fecha,
                m.Reference   AS Referencia,
                m.ReferenceId
            FROM ItemMovements m
            INNER JOIN Items  i  ON m.ItemId  = i.Id
            INNER JOIN Stores st ON m.StoreId = st.Id
            ORDER BY m.MovementDate DESC";

                var rows = connection.Query(sql).ToList();

                result.Columns.Add("Id");
                result.Columns.Add("Código");
                result.Columns.Add("Ítem");
                result.Columns.Add("Bodega");
                result.Columns.Add("Cantidad");
                result.Columns.Add("Tipo");
                result.Columns.Add("Fecha");
                result.Columns.Add("Referencia");
                result.Columns.Add("ReferenceId");

                foreach (var r in rows)
                {
                    var row = result.NewRow();
                    row["Id"] = r.Id;
                    row["Código"] = r.Código;
                    row["Ítem"] = r.Ítem;
                    row["Bodega"] = r.Bodega;
                    row["Cantidad"] = r.Cantidad;
                    row["Tipo"] = ((EnumMovementType)(int)r.MovementType).ToString();
                    row["Fecha"] = ((DateTime)r.Fecha).ToString("dd/MM/yyyy HH:mm");
                    row["Referencia"] = r.Referencia;
                    row["ReferenceId"] = r.ReferenceId;
                    result.Rows.Add(row);
                }

                return Result.Ok(EnumTypeStates.Success, "Movimientos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetAllWithDetailsFiltered(string search, DateTime? from, DateTime? to, out DataTable result)
        {
            result = new DataTable();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                string sql = @"
            SELECT 
                m.Id,
                i.Code        AS Código,
                i.Name        AS Ítem,
                st.Name       AS Bodega,
                m.Quantity    AS Cantidad,
                m.MovementType,
                m.MovementDate AS Fecha,
                m.Reference   AS Referencia,
                m.ReferenceId
            FROM ItemMovements m
            INNER JOIN Items  i  ON m.ItemId  = i.Id
            INNER JOIN Stores st ON m.StoreId = st.Id
            WHERE 1=1
                AND (@from   IS NULL OR m.MovementDate >= @from)
                AND (@to     IS NULL OR m.MovementDate <= @to)
                AND (@search IS NULL OR @search = ''
                    OR i.Name      LIKE '%' + @search + '%'
                    OR i.Code      LIKE '%' + @search + '%'
                    OR m.Reference LIKE '%' + @search + '%')
            ORDER BY m.MovementDate DESC";

                var rows = connection.Query(sql, new { from, to, search }).ToList();

                result.Columns.Add("Id");
                result.Columns.Add("Código");
                result.Columns.Add("Ítem");
                result.Columns.Add("Bodega");
                result.Columns.Add("Cantidad");
                result.Columns.Add("Tipo");
                result.Columns.Add("Fecha");
                result.Columns.Add("Referencia");
                result.Columns.Add("ReferenceId");

                foreach (var r in rows)
                {
                    var row = result.NewRow();
                    row["Id"] = r.Id;
                    row["Código"] = r.Código;
                    row["Ítem"] = r.Ítem;
                    row["Bodega"] = r.Bodega;
                    row["Cantidad"] = r.Cantidad;
                    row["Tipo"] = ((EnumMovementType)(int)r.MovementType).ToString();
                    row["Fecha"] = ((DateTime)r.Fecha).ToString("dd/MM/yyyy HH:mm");
                    row["Referencia"] = r.Referencia;
                    row["ReferenceId"] = r.ReferenceId;
                    result.Rows.Add(row);
                }

                return Result.Ok(EnumTypeStates.Success, "Movimientos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}