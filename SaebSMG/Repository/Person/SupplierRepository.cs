using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Persona;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Repository.Person
{
    internal class SupplierRepository
    {
        public SupplierRepository() { }

        public Result Create(Supplier supplier)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "INSERT INTO Proveedores (Name, Address, Nit) VALUES (@Name, @Address, @Nit)";
                connection.Execute(sql, new { supplier.Name, supplier.Nit, supplier.Address });
                return Result.Ok(EnumTypeStates.Created, "Proveedor creado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetAll(out List<Supplier> suppliers)
        {
            suppliers = new List<Supplier>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                suppliers = connection.Query<Supplier>("SELECT * FROM Proveedores WHERE IsActive = 1 ORDER BY Nit ASC").ToList();
                return Result.Ok(EnumTypeStates.Success, "Proveedores obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByNit(int nit, out Supplier supplier)
        {
            supplier = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                supplier = connection.QueryFirstOrDefault<Supplier>("SELECT * FROM Proveedores WHERE Nit = @nit", new { nit });
                return Result.Ok(EnumTypeStates.Success, "Proveedor obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Deactivate(int nit)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Proveedores SET IsActive = 0 WHERE Nit = @nit", new { nit });
                return Result.Ok(EnumTypeStates.Success, "Proveedor desactivado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Activate(int nit)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                connection.Execute("UPDATE Proveedores SET IsActive = 1 WHERE Nit = @nit", new { nit });
                return Result.Ok(EnumTypeStates.Success, "Proveedor activado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Search(string txt, bool isDeletedView, out List<Supplier> suppliers)
        {
            suppliers = new List<Supplier>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT * FROM Proveedores WHERE (Name LIKE @txt OR Address LIKE @txt OR CAST(Nit AS NVARCHAR) LIKE @txt) AND IsActive = @isActive ORDER BY Nit ASC";
                suppliers = connection.Query<Supplier>(sql, new { txt = $"%{txt}%", isActive = !isDeletedView }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda realizada correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Update(Supplier supplier)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Proveedores SET Name = @Name, Address = @Address WHERE Nit = @Nit";
                connection.Execute(sql, new { supplier.Name, supplier.Address, supplier.Nit });
                return Result.Ok(EnumTypeStates.Success, "Proveedor actualizado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}