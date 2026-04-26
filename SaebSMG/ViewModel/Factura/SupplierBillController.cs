using Microsoft.Data.SqlClient;
using SaebSMG.Controlador.Kardex;
using SaebSMG.Modelo.Factura;
using SaebSMG.Repository.Factura;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;

namespace SaebSMG.Controlador.Factura
{
    internal class SupplierBillController
    {
        private SupplierBillRepository billRepository;
        private SupplierBillDetailRepository detailRepository;
        private MovementsController movementsController;

        public SupplierBillController()
        {
            billRepository = new SupplierBillRepository();
            detailRepository = new SupplierBillDetailRepository();
            movementsController = new MovementsController();
        }

        public Result GetAll(out List<SupplierBill> bills)
        {
            return billRepository.GetAll(out bills);
        }

        public Result GetById(int id, out SupplierBill bill)
        {
            bill = null;
            if (id <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "ID inválido");
            return billRepository.GetById(id, out bill);
        }

        public Result GetBySupplier(int nitSupplier, out List<SupplierBill> bills)
        {
            bills = new List<SupplierBill>();
            if (nitSupplier <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "NIT inválido");
            return billRepository.GetBySupplier(nitSupplier, out bills);
        }

        public Result GetByDateRange(DateTime from, DateTime to, out List<SupplierBill> bills)
        {
            return billRepository.GetByDateRange(from, to, out bills);
        }

        public Result GetDetails(int billId, out List<SupplierBillDetail> details)
        {
            return detailRepository.GetByBillId(billId, out details);
        }

        public Result CreateWithDetails(SupplierBill bill, List<SupplierBillDetail> details)
        {
            if (bill == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            if (!ValidateData(bill))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos erróneos");
            if (details == null || details.Count == 0)
                return Result.Fail(EnumTypeStates.InvalidData, "La factura debe tener al menos un detalle");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                Result createResult = billRepository.Create(bill, out int id, connection, transaction);
                if (!createResult.Success)
                {
                    transaction.Rollback();
                    return createResult;
                }
                bill.Id = id;

                foreach (SupplierBillDetail detail in details)
                {
                    detail.BillId = bill.Id;

                    Result detailResult = detailRepository.Create(detail, connection, transaction);
                    if (!detailResult.Success)
                    {
                        transaction.Rollback();
                        return detailResult;
                    }

                    Result movementResult = movementsController.CreateEntry(detail.ProductId, detail.StoreId, detail.Quantity, $"Factura Proveedor {bill.Id}", bill.Id, connection, transaction);
                    if (!movementResult.Success)
                    {
                        transaction.Rollback();
                        return movementResult;
                    }
                }

                transaction.Commit();
                return Result.Ok(EnumTypeStates.Created, "Factura de proveedor creada correctamente");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result CancelWithDetails(int billId)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                Result detailsResult = detailRepository.GetByBillId(billId, out List<SupplierBillDetail> details, connection, transaction);
                if (!detailsResult.Success)
                {
                    transaction.Rollback();
                    return detailsResult;
                }

                foreach (SupplierBillDetail detail in details)
                {
                    Result movResult = movementsController.CreateExit(detail.ProductId, detail.StoreId, detail.Quantity, $"Cancelación Factura Proveedor {billId}", billId, connection, transaction);
                    if (!movResult.Success)
                    {
                        transaction.Rollback();
                        return movResult;
                    }
                }

                Result deleteResult = detailRepository.DeleteByBillId(billId, connection, transaction);
                if (!deleteResult.Success)
                {
                    transaction.Rollback();
                    return deleteResult;
                }

                transaction.Commit();
                return Result.Ok(EnumTypeStates.Success, "Factura de proveedor cancelada correctamente");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        private bool ValidateData(SupplierBill bill)
        {
            if (bill.NitSupplier <= 0) return false;
            if (bill.BillNumber <= 0) return false;
            if (bill.CreationDate == default) bill.CreationDate = DateTime.Now;
            return true;
        }
        public Result GetAllWithDetails(out DataTable result)
        {
            return billRepository.GetAllWithDetails(out result);
        }
    }
}