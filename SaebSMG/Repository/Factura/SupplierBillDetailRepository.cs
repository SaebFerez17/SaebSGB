using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Repository.Factura
{
    internal class SupplierBillDetailRepository
    {
        public SupplierBillDetailRepository() { }

        public Result GetByBillId(int billId, out List<SupplierBillDetail> details)
        {
            details = new List<SupplierBillDetail>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                details = connection.Query<SupplierBillDetail>(
                    "SELECT * FROM SupplierBillDetails WHERE BillId = @billId",
                    new { billId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Detalles obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByBillId(int billId, out List<SupplierBillDetail> details, SqlConnection connection, SqlTransaction transaction)
        {
            details = new List<SupplierBillDetail>();
            try
            {
                details = connection.Query<SupplierBillDetail>(
                    "SELECT * FROM SupplierBillDetails WHERE BillId = @billId",
                    new { billId },
                    transaction
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Detalles obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Create(SupplierBillDetail detail, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "INSERT INTO SupplierBillDetails (BillId, ProductId, StoreId, Quantity) VALUES (@BillId, @ProductId, @StoreId, @Quantity)";
                connection.Execute(sql, detail, transaction);
                return Result.Ok(EnumTypeStates.Created, "Detalle guardado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Delete(int detailId, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "DELETE FROM SupplierBillDetails WHERE Id = @detailId";
                connection.Execute(sql, new { detailId }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Detalle eliminado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result DeleteByBillId(int billId, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "DELETE FROM SupplierBillDetails WHERE BillId = @billId";
                connection.Execute(sql, new { billId }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Detalles eliminados correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}
