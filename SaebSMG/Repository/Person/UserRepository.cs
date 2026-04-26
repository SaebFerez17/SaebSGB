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
                    "SELECT * FROM Users WHERE Username = @username AND Password = @password AND IsActive = 1",
                    new { username = credential.UserName, password = credential.Password });
                return user != null;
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
                return Result.Fail(EnumTypeStates.Error, ex.Message);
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
                return Result.Fail(EnumTypeStates.Error, ex.Message);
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
                return Result.Fail(EnumTypeStates.Error, ex.Message);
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
                    user.Password,
                    user.Role
                });
                return Result.Ok(EnumTypeStates.Created, "Usuario creado correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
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
                return Result.Fail(EnumTypeStates.Error, ex.Message);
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
                return Result.Fail(EnumTypeStates.Error, ex.Message);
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
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
    }
}