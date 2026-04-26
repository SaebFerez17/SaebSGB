using Microsoft.Data.SqlClient;
using SaebSMG.Controlador.Kardex;
using SaebSMG.Modelo.Entregas;
using SaebSMG.Modelo.Factura;
using SaebSMG.Repository;
using SaebSMG.Repository.Entregas;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Kardex;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Controlador.Factura
{
    internal class BillController
    {
        private BillRepository BillRepository;
        private BillDetailRepository BillDetailRepository;
        private MovementsController MovementsController;
        private ShipmentRepository ShipmentRepository;
        public BillController()
        {
            BillRepository = new BillRepository();
            BillDetailRepository = new BillDetailRepository();
            MovementsController = new MovementsController();
            ShipmentRepository = new ShipmentRepository();
        }

        public Result GetAll(bool? delivered, out List<Bill> bills)
        {
            bills = new List<Bill>();
            return BillRepository.GetAll(delivered == null ? false : delivered.Value, out bills);
        }

        public Result GetByType(EnumBillState state, out List<Bill> bills)
        {
            return BillRepository.GetByState(state, out bills);
        }

        public Result GetById(int id, out Bill bill)
        {
            bill = null;
            if (id <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "ID inválido");

            return BillRepository.GetById(id, out bill);
        }

        public Result CreateWithDetails(Bill bill, List<BillDetail> details)
        {
            if (bill == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            if (!ValidateData(bill))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                Result createResult = BillRepository.Create(bill, out int id, connection, transaction);
                if (!createResult.Success)
                {
                    transaction.Rollback();
                    return createResult;
                }
                bill.Id = id;

                foreach (BillDetail detail in details)
                {
                    detail.BillId = bill.Id;

                    Result detailResult = BillDetailRepository.Create(detail, connection, transaction);
                    if (!detailResult.Success)
                    {
                        transaction.Rollback();
                        return detailResult;
                    }
                }

                transaction.Commit();
                return Result.Ok(EnumTypeStates.Success, "Factura creada correctamente");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result UpdateWithDetails(Bill bill, List<BillDetail> newDetails)
        {
            if (bill == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            if (!ValidateData(bill))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                Result updateResult = BillRepository.Update(bill, connection, transaction);
                if (!updateResult.Success)
                {
                    transaction.Rollback();
                    return updateResult;
                }

                Result oldDetailsResult = BillDetailRepository.GetByBillId(bill.Id, out List<BillDetail> oldDetails, connection, transaction);
                if (!oldDetailsResult.Success)
                {
                    transaction.Rollback();
                    return oldDetailsResult;
                }

                // Detalles eliminados — solo borra, sin kardex
                foreach (BillDetail old in oldDetails)
                {
                    bool stillExists = newDetails.Any(n => n.ProductId == old.ProductId);
                    if (!stillExists)
                    {
                        Result deleteResult = BillDetailRepository.Delete(old.Id, connection, transaction);
                        if (!deleteResult.Success)
                        {
                            transaction.Rollback();
                            return deleteResult;
                        }
                    }
                }

                foreach (BillDetail newDetail in newDetails)
                {
                    newDetail.BillId = bill.Id;
                    BillDetail old = oldDetails.FirstOrDefault(o => o.ProductId == newDetail.ProductId);

                    if (old == null)
                    {
                        Result createResult = BillDetailRepository.Create(newDetail, connection, transaction);
                        if (!createResult.Success)
                        {
                            transaction.Rollback();
                            return createResult;
                        }
                    }
                    else if (newDetail.Quantity != old.Quantity)
                    {
                        newDetail.Id = old.Id;
                        Result updateDetailResult = BillDetailRepository.Update(newDetail, connection, transaction);
                        if (!updateDetailResult.Success)
                        {
                            transaction.Rollback();
                            return updateDetailResult;
                        }
                    }
                }

                transaction.Commit();
                return Result.Ok(EnumTypeStates.Success, "Factura actualizada correctamente");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
        public Result MarkAsDelivered(int billId)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            Result existsResult = BillRepository.Exists(billId, out bool exists);
            if (!existsResult.Success) return existsResult;
            if (!exists)
                return Result.Fail(EnumTypeStates.NotFound, "La factura no existe");
            return BillRepository.UpdateState(billId, EnumBillState.Delivered);
        }
        public Result MarkAsPending(int billId)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            Result existsResult = BillRepository.Exists(billId, out bool exists);
            if (!existsResult.Success) return existsResult;
            if (!exists)
                return Result.Fail(EnumTypeStates.NotFound, "La factura no existe");
            return BillRepository.UpdateState(billId, EnumBillState.Pending);
        }
        public Result GetBillDetails(int billId, out List<BillDetail> details)
        {
            return BillDetailRepository.GetByBillId(billId, out details);
        }
        protected bool ValidateData(Bill bill)
        {
            if (bill.BillNumber <= 0) return false;
            if (bill.ClientId <= 0) return false;
            if (bill.CreationDate == default) bill.CreationDate = DateTime.Now;
            return true;
        }

        public Result MarkAsFrozen(int billId)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            Result existsResult = BillRepository.Exists(billId, out bool exists);
            if (!existsResult.Success) return existsResult;
            if (!exists)
                return Result.Fail(EnumTypeStates.NotFound, "La factura no existe");
            return BillRepository.UpdateState(billId, EnumBillState.Frozen);
        }

        public Result CancelWithDetails(int billId, int billNumber)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                Result shipmentsResult = ShipmentRepository.GetByBillId(billId, out List<Shipment> shipments);
                if (!shipmentsResult.Success)
                {
                    transaction.Rollback();
                    return shipmentsResult;
                }
                if (shipments.Any())
                {
                    transaction.Rollback();
                    return Result.Fail(EnumTypeStates.InvalidData, "No se puede cancelar una factura con envíos registrados");
                }

                Result cancelResult = BillRepository.UpdateState(billId, EnumBillState.Canceled, connection, transaction);
                if (!cancelResult.Success)
                {
                    transaction.Rollback();
                    return cancelResult;
                }

                transaction.Commit();
                return Result.Ok(EnumTypeStates.Success, "Factura cancelada correctamente");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
    }
}