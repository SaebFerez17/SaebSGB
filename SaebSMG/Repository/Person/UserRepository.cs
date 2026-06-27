using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Model.Persona;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Net;

namespace SaebSMG.Repository.Person
{
    internal class UserRepository : IUserReposirty
    {
        public UserRepository() { }

        public bool AutenticateUser(NetworkCredential credential)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                var user = connection.QueryFirstOrDefault<User>(
                    "SELECT * FROM Users WHERE Username = @username AND IsActive = 1",
                    new { username = credential.UserName });

                if (user == null) return false;

                if (PasswordHasher.Verify(credential.Password, user.Password))
                    return true;

                // Migración automática: contraseña en texto plano (legado)
                if (!PasswordHasher.IsHashed(user.Password) && user.Password == credential.Password)
                {
                    UpdatePassword(user.Id, PasswordHasher.Hash(credential.Password));
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public Result GetAll(out List<User> users)
        {
            users = new List<User>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                users = connection.Query<User>("SELECT * FROM Users ORDER BY Id ASC").ToList();
                return Result.Ok(EnumTypeStates.Success, "Usuarios obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetAll(bool? active, out List<User> users)
        {
            users = new List<User>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = active == true ? "SELECT * FROM Users WHERE IsActive = 1 ORDER BY Id ASC" :
                             active == false ? "SELECT * FROM Users WHERE IsActive = 0 ORDER BY Id ASC" :
                                               "SELECT * FROM Users ORDER BY Id ASC";
                users = connection.Query<User>(sql).ToList();
                return Result.Ok(EnumTypeStates.Success, "Usuarios obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Search(string text, bool isDeleted, out List<User> users)
        {
            users = new List<User>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(!isDeleted, out users);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = isDeleted
                    ? "SELECT * FROM Users WHERE IsActive = 0 AND (Username LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%' OR Cc LIKE '%' + @text + '%')"
                    : "SELECT * FROM Users WHERE IsActive = 1 AND (Username LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%' OR LastName LIKE '%' + @text + '%' OR Cc LIKE '%' + @text + '%')";
                users = connection.Query<User>(sql, new { text }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda realizada");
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
                connection.Execute("UPDATE Users SET IsActive = 1 WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Activated, "Usuario activado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetById(int id, out User user)
        {
            user = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                user = connection.QueryFirstOrDefault<User>(
                    "SELECT * FROM Users WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Success, "Usuario obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByUsername(string username, out User user)
        {
            user = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                user = connection.QueryFirstOrDefault<User>(
                    "SELECT * FROM Users WHERE Username = @username AND IsActive = 1", new { username });
                return Result.Ok(EnumTypeStates.Success, "Usuario obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Add(User user)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = @"INSERT INTO Users 
                                (Cc, Name, LastName, LastName2, Phone, Address, CreationDate, IsActive, Username, Password, Role)
                               VALUES 
                                (@Cc, @Name, @LastName, @LastName2, @Phone, @Address, @CreationDate, 1, @Username, @Password, @Role)";
                connection.Execute(sql, new
                {
                    user.Cc,
                    user.Name,
                    user.LastName,
                    user.LastName2,
                    user.Phone,
                    user.Address,
                    user.CreationDate,
                    user.Username,
                    Password = PasswordHasher.Hash(user.Password),
                    user.Role
                });
                return Result.Ok(EnumTypeStates.Created, "Usuario creado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Edit(User user)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = @"UPDATE Users SET
                                Name = @Name, LastName = @LastName, LastName2 = @LastName2,
                                Phone = @Phone, Address = @Address,
                                Username = @Username, Role = @Role
                               WHERE Id = @Id";
                connection.Execute(sql, new
                {
                    user.Id,
                    user.Name,
                    user.LastName,
                    user.LastName2,
                    user.Phone,
                    user.Address,
                    user.Username,
                    user.Role
                });
                return Result.Ok(EnumTypeStates.Updated, "Usuario actualizado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Remove(int id)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Users SET IsActive = 0 WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Deactivated, "Usuario eliminado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result UpdatePassword(int userId, string hashedPassword)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute(
                    "UPDATE Users SET Password = @hashedPassword WHERE Id = @userId",
                    new { userId, hashedPassword });
                return Result.Ok(EnumTypeStates.Updated, "Contraseña actualizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Exist(string username, out bool exists)
        {
            exists = false;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Users WHERE Username = @username) THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { username });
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