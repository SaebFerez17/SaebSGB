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
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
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
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByBillId(int billId, out List<Shipment> shipments)
        {
            shipments = new List<Shipment>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                shipments = connection.Query<Shipment>(
                    @"SELECT DISTINCT s.* FROM Shipments s
                      INNER JOIN ShipmentDetails sd ON sd.ShipmentId = s.Id
                      WHERE sd.BillId = @billId
                      ORDER BY s.Id DESC",
                    new { billId }
                ).ToList();
                return Result.Ok(EnumTypeStates.Success, "Envíos obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Create(Shipment shipment, out int id, SqlConnection connection, SqlTransaction transaction)
        {
            id = 0;
            try
            {
                string sql = @"INSERT INTO Shipments (FreighterId, TotalWeight, CreationDate, IsDelivered)
               VALUES (@FreighterId, @TotalWeight, @CreationDate, 0);
               SELECT CAST(SCOPE_IDENTITY() as int);";

                id = connection.ExecuteScalar<int>(sql, new
                {
                    shipment.FreighterId,
                    shipment.TotalWeight,
                    CreationDate = DateTime.Now
                }, transaction);

                return Result.Ok(EnumTypeStates.Created, "Envío creado correctamente");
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
                string sql = @"SELECT CAST(
                    CASE WHEN EXISTS (SELECT 1 FROM Shipments WHERE Id = @id)
                    THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { id });
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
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
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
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
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}