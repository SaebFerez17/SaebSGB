using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Inventory
{
    internal class StoreRepository
    {
        public StoreRepository() { }

        public Result GetAll(bool? i, out List<Store> stores)
        {
            stores = new List<Store>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = i == true ? "SELECT * FROM Stores WHERE IsActive = 1 ORDER BY Id ASC" :
                             i == false ? "SELECT * FROM Stores WHERE IsActive = 0 ORDER BY Id ASC" :
                                          "SELECT * FROM Stores ORDER BY Id ASC";
                stores = connection.Query<Store>(sql).ToList();
                return Result.Ok(EnumTypeStates.Success, "Bodegas obtenidas correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Search(string txt, bool isDeleted, out List<Store> stores)
        {
            stores = new List<Store>();
            try
            {
                if (txt == "")
                    return GetAll(!isDeleted, out stores);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = isDeleted
                    ? "SELECT * FROM Stores WHERE IsActive = 0 AND (Name LIKE '%' + @txt) ORDER BY Id ASC"
                    : "SELECT * FROM Stores WHERE IsActive = 1 AND (Name LIKE '%' + @txt) ORDER BY Id ASC";
                stores = connection.Query<Store>(sql, new { txt }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetById(int id, out Store store)
        {
            store = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                store = connection.QueryFirstOrDefault<Store>("SELECT * FROM Stores WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Success, "Bodega obtenida");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Create(Store store)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "INSERT INTO Stores (Name, Location, IsActive) VALUES (@Name, @Location, 1)";
                connection.Execute(sql, new { store.Name, store.Location });
                return Result.Ok(EnumTypeStates.Created, "Bodega creada correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Update(Store store)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Stores SET Name = @Name, Location = @Location WHERE Id = @Id";
                connection.Execute(sql, new { store.Id, store.Name, store.Location });
                return Result.Ok(EnumTypeStates.Updated, "Bodega actualizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Deactivate(int id)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Stores SET IsActive = 0 WHERE Id = @id";
                connection.Execute(sql, new { id });
                return Result.Ok(EnumTypeStates.Deactivated, "Bodega desactivada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Activate(int id)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Stores SET IsActive = 1 WHERE Id = @id";
                connection.Execute(sql, new { id });
                return Result.Ok(EnumTypeStates.Activated, "Bodega activada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Exists(int id, out bool exists)
        {
            exists = false;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Stores WHERE Id = @id) THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { id });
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