using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository
{
    internal class BillDetailRepository
    {
        public BillDetailRepository() { }

        public Result GetByBillId(int billId, out List<BillDetail> details)
        {
            details = new List<BillDetail>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                details = connection.Query<BillDetail>(
                    "SELECT * FROM BillDetails WHERE BillId = @billId",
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

        public Result Create(BillDetail detail, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "INSERT INTO BillDetails (BillId, ProductId, Quantity) VALUES (@BillId, @ProductId, @Quantity)";
                connection.Execute(sql, detail, transaction);
                return Result.Ok(EnumTypeStates.Created, "Detalle guardado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Update(BillDetail detail, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "UPDATE BillDetails SET Quantity = @Quantity WHERE Id = @Id";
                connection.Execute(sql, new { detail.Quantity, detail.Id }, transaction);
                return Result.Ok(EnumTypeStates.Updated, "Detalle actualizado correctamente");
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
                string sql = "DELETE FROM BillDetails WHERE Id = @detailId";
                connection.Execute(sql, new { detailId }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Detalle eliminado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByBillId(int billId, out List<BillDetail> details, SqlConnection connection, SqlTransaction transaction)
        {
            details = new List<BillDetail>();
            try
            {
                details = connection.Query<BillDetail>(
                    "SELECT * FROM BillDetails WHERE BillId = @billId",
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
    }
}