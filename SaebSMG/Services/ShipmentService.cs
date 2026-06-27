using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Entregas;
using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository;
using SaebSMG.Repository.Entregas;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Kardex;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;
using System.Linq;

namespace SaebSMG.Services
{
    public class ShipmentService
    {
        private readonly ShipmentRepository _shipmentRepo = new();
        private readonly ShipmentDetailRepository _detailRepo = new();
        private readonly BillRepository _billRepo = new();
        private readonly BillDetailRepository _billDetailRepo = new();
        private readonly ItemMovementsRepository _movementsRepo = new();
        private readonly ItemRepository _itemRepo = new();

        public Result GetAll(out List<Shipment> shipments) =>
            _shipmentRepo.GetAll(out shipments);

        public Result GetAllPending(out List<Shipment> shipments) =>
            _shipmentRepo.GetAllPending(out shipments);

        public Result GetById(int id, out Shipment shipment)
        {
            shipment = null;
            if (id <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid ID");
            return _shipmentRepo.GetById(id, out shipment);
        }

        public Result GetByBillId(int billId, out List<Shipment> shipments)
        {
            shipments = new List<Shipment>();
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid bill ID");
            return _shipmentRepo.GetByBillId(billId, out shipments);
        }

        public Result GetDetails(int shipmentId, out List<ShipmentDetail> details) =>
            _detailRepo.GetByShipmentId(shipmentId, out details);

        public Result GetPendingWithDetails(out DataTable result)
        {
            result = new DataTable();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = @"
                    SELECT
                        s.Id,
                        f.Name AS 'Freighter',
                        s.TotalWeight AS 'Weight',
                        s.CreationDate AS 'Created',
                        (SELECT COUNT(DISTINCT sd.BillId) FROM ShipmentDetails sd
                            WHERE sd.ShipmentId = s.Id) AS 'Bills',
                        (SELECT STRING_AGG(x.Name, ', ')
                            FROM (SELECT DISTINCT c.Name
                                  FROM ShipmentDetails sd
                                  INNER JOIN Bills b ON sd.BillId = b.Id
                                  INNER JOIN Clientes c ON b.ClientId = c.Id
                                  WHERE sd.ShipmentId = s.Id) x) AS 'Clients'
                    FROM Shipments s
                    INNER JOIN Freighters f ON s.FreighterId = f.Id
                    WHERE s.IsDelivered = 0
                    ORDER BY s.CreationDate DESC";

                using var adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(result);
                return Result.Ok(EnumTypeStates.Success, "Pending shipments retrieved");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result GetHistoryWithDetails(out DataTable result, DateTime? fromDate = null, DateTime? toDate = null, string search = "")
        {
            result = new DataTable();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = @"
                    SELECT
                        s.Id,
                        f.Name AS 'Freighter',
                        s.TotalWeight AS 'Weight',
                        s.CreationDate AS 'Created',
                        s.DeliveryDate AS 'Delivered',
                        (SELECT COUNT(DISTINCT sd.BillId) FROM ShipmentDetails sd
                            WHERE sd.ShipmentId = s.Id) AS 'Bills',
                        (SELECT STRING_AGG(x.Name, ', ')
                            FROM (SELECT DISTINCT c.Name
                                  FROM ShipmentDetails sd
                                  INNER JOIN Bills b ON sd.BillId = b.Id
                                  INNER JOIN Clientes c ON b.ClientId = c.Id
                                  WHERE sd.ShipmentId = s.Id) x) AS 'Clients'
                    FROM Shipments s
                    INNER JOIN Freighters f ON s.FreighterId = f.Id
                    WHERE s.IsDelivered = 1";

                if (fromDate.HasValue)
                    sql += " AND s.DeliveryDate >= @fromDate";
                if (toDate.HasValue)
                    sql += " AND s.DeliveryDate <= @toDate";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += @" AND (f.Name LIKE @search
                              OR EXISTS (SELECT 1 FROM ShipmentDetails sd
                                         INNER JOIN Bills b ON sd.BillId = b.Id
                                         INNER JOIN Clientes c ON b.ClientId = c.Id
                                         WHERE sd.ShipmentId = s.Id
                                           AND (c.Name LIKE @search OR CAST(b.BillNumber AS VARCHAR) LIKE @search)))";

                sql += " ORDER BY s.DeliveryDate DESC";

                using var cmd = new SqlCommand(sql, connection);
                if (fromDate.HasValue) cmd.Parameters.AddWithValue("@fromDate", fromDate.Value);
                if (toDate.HasValue) cmd.Parameters.AddWithValue("@toDate", toDate.Value);
                if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@search", $"%{search}%");

                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(result);
                return Result.Ok(EnumTypeStates.Success, "Shipment history retrieved");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        /// <summary>
        /// Registra un envío con líneas de una o varias facturas. Cada línea descuenta
        /// inventario (movimiento Salida) referenciando su propia factura en el Kardex.
        /// </summary>
        public Result CreateWithDetails(Shipment shipment, List<ShipmentDetail> details)
        {
            if (shipment == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid shipment");
            if (details == null || !details.Any())
                return Result.Fail(EnumTypeStates.InvalidData, "Shipment has no items");
            if (shipment.FreighterId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Debes seleccionar un fletero");
            if (details.Any(d => d.BillId <= 0))
                return Result.Fail(EnumTypeStates.InvalidData, "Hay líneas sin factura asociada");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                _itemRepo.GetAll(null, out List<Item> items);
                shipment.TotalWeight = details.Sum(d =>
                {
                    var item = items.FirstOrDefault(i => i.Id == d.ItemId);
                    return item != null ? item.Weight * d.Quantity : 0;
                });

                Result createResult = _shipmentRepo.Create(shipment, out int id, connection, transaction);
                if (!createResult.Success) { transaction.Rollback(); return createResult; }
                shipment.Id = id;

                // Caché BillId -> BillNumber para la referencia del movimiento (Kardex).
                var billNumbers = new Dictionary<int, int>();

                foreach (var detail in details)
                {
                    detail.ShipmentId = shipment.Id;

                    Result detailResult = _detailRepo.Create(detail, connection, transaction);
                    if (!detailResult.Success) { transaction.Rollback(); return detailResult; }

                    if (!billNumbers.TryGetValue(detail.BillId, out int billNumber))
                    {
                        _billRepo.GetById(detail.BillId, out BillM bill);
                        billNumber = bill?.BillNumber ?? 0;
                        billNumbers[detail.BillId] = billNumber;
                    }

                    var movement = new ItemMovements
                    {
                        ItemId = detail.ItemId,
                        StoreId = detail.StoreId,
                        Quantity = detail.Quantity,
                        MovementType = EnumMovementType.Salida,
                        MovementDate = DateTime.Now,
                        Reference = $"Envío Factura {billNumber}",
                        ReferenceId = billNumber
                    };

                    Result movResult = _movementsRepo.CreateAndUpdateInventory(movement, connection, transaction);
                    if (!movResult.Success) { transaction.Rollback(); return movResult; }
                }

                // Nota: las facturas NO se marcan como entregadas al despachar. Eso ocurre
                // solo cuando todos sus envíos han sido entregados (ver MarkAsDelivered).
                transaction.Commit();
                return Result.Ok(EnumTypeStates.Success, "Envío registrado correctamente.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }


        public Result MarkAsDelivered(int shipmentId)
        {
            if (shipmentId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid ID");

            Result r = _shipmentRepo.MarkAsDelivered(shipmentId);
            if (!r.Success) return r;

            // Cada factura incluida en el envío puede haber quedado totalmente entregada;
            // se revisa una por una para sacarla de la vista de facturas si corresponde.
            if (_detailRepo.GetByShipmentId(shipmentId, out List<ShipmentDetail> details).Success)
            {
                foreach (int billId in details.Select(d => d.BillId).Distinct())
                    TryMarkBillFullyDelivered(billId);
            }

            return r;
        }

        /// <summary>
        /// Marca la factura como entregada únicamente si toda su mercancía fue
        /// despachada y todos sus envíos están entregados (ninguno en proceso).
        /// </summary>
        private void TryMarkBillFullyDelivered(int billId)
        {
            _shipmentRepo.GetByBillId(billId, out List<Shipment> shipments);
            if (!shipments.Any() || shipments.Any(s => !s.IsDelivered)) return;

            _billDetailRepo.GetByBillId(billId, out List<BillDetail> billDetails);
            _detailRepo.GetTotalDispatchedByBill(billId, out Dictionary<int, decimal> totals);

            bool fullyDispatched = billDetails.All(d =>
                totals.TryGetValue(d.ProductId, out decimal dispatched) && dispatched >= d.Quantity);

            if (fullyDispatched)
                _billRepo.UpdateState(billId, EnumBillState.Delivered);
        }
    }
}
