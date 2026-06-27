using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Persona;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Person
{
    internal class FreighterRepository
    {
        public FreighterRepository() { }

        public Result GetAll(bool? i, out List<Freighter> freighters)
        {
            freighters = new List<Freighter>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = i == true ? "SELECT * FROM Freighters WHERE IsActive = 1 ORDER BY ID ASC" :
                             i == false ? "SELECT * FROM Freighters WHERE IsActive = 0 ORDER BY ID ASC" :
                                          "SELECT * FROM Freighters ORDER BY ID ASC";
                freighters = connection.Query<Freighter>(sql).ToList();
                return Result.Ok(EnumTypeStates.Success, "Fletadores obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Search(string text, bool isDeleted, out List<Freighter> freighters)
        {
            freighters = new List<Freighter>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(!isDeleted, out freighters);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = isDeleted
                    ? "SELECT * FROM Freighters WHERE IsActive = 0 AND (Cc LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%')"
                    : "SELECT * FROM Freighters WHERE IsActive = 1 AND (Cc LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%')";
                freighters = connection.Query<Freighter>(sql, new { text }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetById(string id, out Freighter freighter)
        {
            freighter = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                freighter = connection.QueryFirstOrDefault<Freighter>("SELECT * FROM Freighters WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Success, "Fletador obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Create(Freighter freighter)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "INSERT INTO Freighters (Cc,Name,LastName,LastName2,Phone,CreationDate,IsActive,Address,EntryDate) VALUES (@Cc,@Name,@LastName,@LastName2,@Phone,@CreationDate,1,@Address,@EntryDate)";
                connection.Execute(sql, new { freighter.Cc, freighter.Name, freighter.LastName, freighter.LastName2, freighter.Phone, freighter.CreationDate, freighter.Address, freighter.EntryDate });
                return Result.Ok(EnumTypeStates.Created, "Fletador creado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Deactivate(Freighter freighter)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Freighters SET IsActive = 0 WHERE Cc = @Cc", new { freighter.Cc });
                return Result.Ok(EnumTypeStates.Deactivated, "Fletador desactivado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Activate(Freighter freighter)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Freighters SET IsActive = 1 WHERE Cc = @Cc", new { freighter.Cc });
                return Result.Ok(EnumTypeStates.Activated, "Fletador activado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Update(Freighter freighter)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Freighters SET Name = @Name, LastName = @LastName, LastName2 = @LastName2, Phone = @Phone, Address = @Address, EntryDate = @EntryDate WHERE Cc = @Cc";
                connection.Execute(sql, new { freighter.Cc, freighter.Name, freighter.LastName, freighter.LastName2, freighter.Phone, freighter.Address, freighter.EntryDate });
                return Result.Ok(EnumTypeStates.Updated, "Fletador actualizado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Exist(string cc, out bool exists)
        {
            exists = false;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Freighters WHERE Cc = @cc) THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { cc });
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result SearchDeleted(string text, out List<Freighter> freighters)
        {
            freighters = new List<Freighter>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(false, out freighters);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT * FROM Freighters WHERE IsActive = 0 AND (Cc LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%')";
                freighters = connection.Query<Freighter>(sql, new { text }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda de eliminados realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}