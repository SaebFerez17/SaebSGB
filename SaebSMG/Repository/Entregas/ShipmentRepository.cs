using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Entregas;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Entregas
{
    internal class ShipmentRepository
    {
        public ShipmentRepository() { }

        public Result GetAll(out List<Shipment> shipments)
        {
            shipments = new List<Shipment>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                shipments = connection.Query<Shipment>(
                    "SELECT * FROM Shipments ORDER BY Id DESC"
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Envíos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result GetById(int id, out Shipment shipment)
        {
            shipment = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                shipment = connection.QueryFirstOrDefault<Shipment>(
                    "SELECT * FROM Shipments WHERE Id = @id",
                    new { id });
                return Result.Ok(EnumTypeStates.Success, "Envío obtenido");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result GetByBillId(int billId, out List<Shipment> shipments)
        {
            shipments = new List<Shipment>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                shipments = connection.Query<Shipment>(
                    "SELECT * FROM Shipments WHERE BillId = @billId ORDER BY Id DESC",
                    new { billId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Envíos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result Create(Shipment shipment, out int id, SqlConnection connection, SqlTransaction transaction)
        {
            id = 0;
            try
            {
                string sql = @"INSERT INTO Shipments (FreighterId, BillId, TotalWeight, CreationDate, IsDelivered)
               VALUES (@FreighterId, @BillId, @TotalWeight, @CreationDate, 0);
               SELECT CAST(SCOPE_IDENTITY() as int);";

                id = connection.ExecuteScalar<int>(sql, new
                {
                    shipment.FreighterId,
                    shipment.BillId,
                    shipment.TotalWeight,
                    CreationDate = DateTime.Now
                }, transaction);

                return Result.Ok(EnumTypeStates.Created, "Envío creado correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result Exists(int id, out bool exists)
        {
            exists = false;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = @"SELECT CAST(
                    CASE WHEN EXISTS (SELECT 1 FROM Shipments WHERE Id = @id)
                    THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { id });
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
        public Result GetAllPending(out List<Shipment> shipments)
        {
            shipments = new List<Shipment>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                shipments = connection.Query<Shipment>(
                    "SELECT * FROM Shipments WHERE IsDelivered = 0 ORDER BY CreationDate DESC"
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Envíos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result MarkAsDelivered(int shipmentId)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Shipments SET IsDelivered = 1, DeliveryDate = @DeliveryDate WHERE Id = @shipmentId";
                connection.Execute(sql, new { DeliveryDate = DateTime.Now, shipmentId });
                return Result.Ok(EnumTypeStates.Success, "Envío marcado como entregado");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
    }
}