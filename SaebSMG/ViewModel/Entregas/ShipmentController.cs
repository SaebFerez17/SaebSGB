using Microsoft.Data.SqlClient;
using SaebSMG.Controlador.Kardex;
using SaebSMG.Modelo.Entregas;
using SaebSMG.Modelo.Factura;
using SaebSMG.Repository;
using SaebSMG.Repository.Entregas;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Inventory;

namespace SaebSMG.Controlador.Entregas
{
    internal class ShipmentController
    {
        private ShipmentRepository ShipmentRepository;
        private ShipmentDetailRepository ShipmentDetailRepository;
        private BillDetailRepository BillDetailRepository;
        private BillRepository BillRepository;
        private MovementsController MovementsController;
        private ItemRepository ItemRepository;

        public ShipmentController()
        {
            ShipmentRepository = new ShipmentRepository();
            ShipmentDetailRepository = new ShipmentDetailRepository();
            BillDetailRepository = new BillDetailRepository();
            BillRepository = new BillRepository();
            MovementsController = new MovementsController();
            ItemRepository = new ItemRepository();
        }
        public Result GetAll(out List<Shipment> shipments)
        {
            return ShipmentRepository.GetAll(out shipments);
        }
        public Result GetById(int id, out Shipment shipment)
        {
            shipment = null;
            if (id <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "ID inválido");
            return ShipmentRepository.GetById(id, out shipment);
        }
        public Result GetByBillId(int billId, out List<Shipment> shipments)
        {
            shipments = new List<Shipment>();
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "ID de factura inválido");
            return ShipmentRepository.GetByBillId(billId, out shipments);
        }
        public Result GetDetails(int shipmentId, out List<ShipmentDetail> details)
        {
            return ShipmentDetailRepository.GetByShipmentId(shipmentId, out details);
        }

        public Result CreateWithDetails(Shipment shipment, List<ShipmentDetail> details, int billNumber)
        {
            if (shipment == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Envío inválido");
            if (details == null || !details.Any())
                return Result.Fail(EnumTypeStates.InvalidData, "El envío no tiene ítems");
            if (!ValidateData(shipment))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                ItemRepository.GetAll(true, out List<Item> items);
                shipment.TotalWeight = details.Sum(d =>
                {
                    var item = items.FirstOrDefault(i => i.Id == d.ItemId);
                    return item != null ? item.Weight * d.Quantity : 0;
                });

                Result createResult = ShipmentRepository.Create(shipment, out int id, connection, transaction);
                if (!createResult.Success)
                {
                    transaction.Rollback();
                    return createResult;
                }
                shipment.Id = id;

                foreach (ShipmentDetail detail in details)
                {
                    detail.ShipmentId = shipment.Id;

                    Result detailResult = ShipmentDetailRepository.Create(detail, connection, transaction);
                    if (!detailResult.Success)
                    {
                        transaction.Rollback();
                        return detailResult;
                    }

                    Result movResult = MovementsController.CreateExit(
                        detail.ItemId,
                        detail.StoreId,
                        detail.Quantity,
                        $"Envío Factura {billNumber}",
                        billNumber,
                        connection,
                        transaction
                    );
                    if (!movResult.Success)
                    {
                        transaction.Rollback();
                        return movResult;
                    }
                }
                Result billDetailsResult = BillDetailRepository.GetByBillId(shipment.BillId, out List<BillDetail> billDetails, connection, transaction);
                if (!billDetailsResult.Success)
                {
                    transaction.Rollback();
                    return billDetailsResult;
                }

                Result totalsResult = ShipmentDetailRepository.GetTotalDispatchedByBill(shipment.BillId, out Dictionary<int, decimal> totals, connection, transaction);
                if (!totalsResult.Success)
                {
                    transaction.Rollback();
                    return totalsResult;
                }

                bool fullyDelivered = billDetails.All(d =>
                    totals.TryGetValue(d.ProductId, out decimal dispatched) && dispatched >= d.Quantity
                );

                if (fullyDelivered)
                {
                    Result deliveredResult = BillRepository.UpdateState(shipment.BillId, EnumBillState.Delivered, connection, transaction);
                    if (!deliveredResult.Success)
                    {
                        transaction.Rollback();
                        return deliveredResult;
                    }
                }

                transaction.Commit();
                return Result.Ok(EnumTypeStates.Success, fullyDelivered
                    ? "Envío registrado. Factura marcada como entregada."
                    : "Envío registrado correctamente.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
        private bool ValidateData(Shipment shipment)
        {
            if (shipment.BillId <= 0) return false;
            if (shipment.FreighterId <= 0) return false;
            return true;
        }
        public Result GetAllPending(out List<Shipment> shipments)
        {
            return ShipmentRepository.GetAllPending(out shipments);
        }
        public Result MarkAsDelivered(int shipmentId)
        {
            if (shipmentId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "ID inválido");
            return ShipmentRepository.MarkAsDelivered(shipmentId);
        }
    }
}