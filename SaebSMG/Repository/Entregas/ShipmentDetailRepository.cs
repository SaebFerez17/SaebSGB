using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Entregas;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Entregas
{
    internal class ShipmentDetailRepository
    {
        public ShipmentDetailRepository() { }

        public Result GetByShipmentId(int shipmentId, out List<ShipmentDetail> details)
        {
            details = new List<ShipmentDetail>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                details = connection.Query<ShipmentDetail>(
                    "SELECT * FROM ShipmentDetails WHERE ShipmentId = @shipmentId",
                    new { shipmentId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Detalles obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByShipmentId(int shipmentId, out List<ShipmentDetail> details, SqlConnection connection, SqlTransaction transaction)
        {
            details = new List<ShipmentDetail>();
            try
            {
                details = connection.Query<ShipmentDetail>(
                    "SELECT * FROM ShipmentDetails WHERE ShipmentId = @shipmentId",
                    new { shipmentId },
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

        public Result Create(ShipmentDetail detail, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = @"INSERT INTO ShipmentDetails (ShipmentId, ItemId, StoreId, Quantity, BillId)
                       VALUES (@ShipmentId, @ItemId, @StoreId, @Quantity, @BillId)";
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
                string sql = "DELETE FROM ShipmentDetails WHERE Id = @detailId";
                connection.Execute(sql, new { detailId }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Detalle eliminado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result GetTotalDispatchedByBill(int billId, out Dictionary<int, decimal> totals, SqlConnection connection, SqlTransaction transaction)
        {
            totals = new Dictionary<int, decimal>();
            try
            {
                string sql = @"SELECT sd.ItemId, SUM(sd.Quantity) as Total
                       FROM ShipmentDetails sd
                       WHERE sd.BillId = @billId
                       GROUP BY sd.ItemId";

                var result = connection.Query<(int ItemId, decimal Total)>(sql, new { billId }, transaction);
                totals = result.ToDictionary(x => x.ItemId, x => x.Total);
                return Result.Ok(EnumTypeStates.Success, "Totales obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result GetTotalDispatchedByBill(int billId, out Dictionary<int, decimal> totals)
        {
            totals = new Dictionary<int, decimal>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = @"SELECT sd.ItemId, SUM(sd.Quantity) as Total
                       FROM ShipmentDetails sd
                       WHERE sd.BillId = @billId
                       GROUP BY sd.ItemId";
                var result = connection.Query<(int ItemId, decimal Total)>(sql, new { billId });
                totals = result.ToDictionary(x => x.ItemId, x => x.Total);
                return Result.Ok(EnumTypeStates.Success, "Totales obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}