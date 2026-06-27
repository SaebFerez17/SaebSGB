using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Persona;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Person
{
    internal class ClientRepository
    {
        public ClientRepository() { }

        public Result GetAll(bool? i, out List<Cliente> clients)
        {
            clients = new List<Cliente>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = i == true ? "SELECT * FROM Clientes WHERE IsActive = 1 ORDER BY ID ASC" :
                             i == false ? "SELECT * FROM Clientes WHERE IsActive = 0 ORDER BY ID ASC" :
                                          "SELECT * FROM Clientes ORDER BY ID ASC";
                clients = connection.Query<Cliente>(sql).ToList();
                return Result.Ok(EnumTypeStates.Success, "Clientes obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Search(string text, bool isDeleted, out List<Cliente> clients)
        {
            clients = new List<Cliente>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(!isDeleted, out clients);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = isDeleted
                    ? "SELECT * FROM Clientes WHERE IsActive = 0 AND (Cc LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%')"
                    : "SELECT * FROM Clientes WHERE IsActive = 1 AND (Cc LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%')";
                clients = connection.Query<Cliente>(sql, new { text }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetById(string id, out Cliente client)
        {
            client = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                client = connection.QueryFirstOrDefault<Cliente>("SELECT * FROM Clientes WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Success, "Cliente obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Create(Cliente client)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "INSERT INTO Clientes (Cc,Name,LastName,LastName2,Phone,CreationDate,IsActive,Address) VALUES (@Cc,@Name,@LastName,@LastName2,@Phone,@CreationDate,1,@Address)";
                connection.Execute(sql, new { client.Cc, client.Name, client.LastName, client.LastName2, client.Phone, client.CreationDate, client.Address });
                return Result.Ok(EnumTypeStates.Created, "Cliente creado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Deactivate(Cliente client)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Clientes SET IsActive = 0 WHERE Cc = @Cc", new { client.Cc });
                return Result.Ok(EnumTypeStates.Deactivated, "Cliente desactivado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Activate(Cliente client)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Clientes SET IsActive = 1 WHERE Cc = @Cc", new { client.Cc });
                return Result.Ok(EnumTypeStates.Activated, "Cliente activado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Update(Cliente client)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Clientes SET Name = @Name, LastName = @LastName, LastName2 = @LastName2, Phone = @Phone, Address = @Address WHERE Cc = @Cc";
                connection.Execute(sql, new { client.Cc, client.Name, client.LastName, client.LastName2, client.Phone, client.Address });
                return Result.Ok(EnumTypeStates.Updated, "Cliente actualizado");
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
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Clientes WHERE Cc = @cc) THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { cc });
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result SearchDeleted(string text, out List<Cliente> clients)
        {
            clients = new List<Cliente>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(false, out clients);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT * FROM Clientes WHERE IsActive = 0 AND (Cc LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%')";
                clients = connection.Query<Cliente>(sql, new { text }).ToList();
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