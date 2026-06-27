using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Repository.Factura;
using SaebSMG.Repository.Inventory;
using SaebSMG.Repository.Kardex;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;

namespace SaebSMG.Services
{
    public class SupplierBillService
    {
        private readonly SupplierBillRepository _billRepo = new();
        private readonly SupplierBillDetailRepository _detailRepo = new();
        private readonly ItemMovementsRepository _movementsRepo = new();

        // ── Queries ─────────────────────────────────────────────
        public Result GetAllWithDetails(out DataTable result) =>
            _billRepo.GetAllWithDetails(out result);

        public Result GetById(int id, out SupplierBill bill) =>
            _billRepo.GetById(id, out bill);

        public Result GetDetails(int billId, out List<SupplierBillDetail> details) =>
            _detailRepo.GetByBillId(billId, out details);

        // ── Create ──────────────────────────────────────────────
        public Result CreateWithDetails(SupplierBill bill, List<SupplierBillDetail> details)
        {
            if (bill == null)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid bill");
            if (bill.NitSupplier <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid supplier");
            if (bill.BillNumber <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid bill number");
            if (details == null || details.Count == 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Bill must have at least one item");

            if (bill.CreationDate == default) bill.CreationDate = DateTime.Now;

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var tx = connection.BeginTransaction();
            try
            {
                Result r = _billRepo.Create(bill, out int id, connection, tx);
                if (!r.Success) { tx.Rollback(); return r; }
                bill.Id = id;

                foreach (var detail in details)
                {
                    detail.BillId = bill.Id;

                    Result dr = _detailRepo.Create(detail, connection, tx);
                    if (!dr.Success) { tx.Rollback(); return dr; }

                    var movement = new ItemMovements
                    {
                        ItemId       = detail.ProductId,
                        StoreId      = detail.StoreId,
                        Quantity     = detail.Quantity,
                        MovementType = EnumMovementType.Entrada,
                        MovementDate = bill.CreationDate,
                        Reference    = $"Factura Proveedor {bill.Id}",
                        ReferenceId  = bill.Id
                    };

                    Result mr = _movementsRepo.CreateAndUpdateInventory(movement, connection, tx);
                    if (!mr.Success) { tx.Rollback(); return mr; }
                }

                tx.Commit();
                return Result.Ok(EnumTypeStates.Created, "Supplier bill registered successfully");
            }
            catch (Exception ex) { tx.Rollback(); return Result.Fail(EnumTypeStates.Error, ex.Message); }
        }

        // ── Cancel ──────────────────────────────────────────────
        public Result CancelWithDetails(int billId)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Invalid bill");

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var tx = connection.BeginTransaction();
            try
            {
                Result dr = _detailRepo.GetByBillId(billId, out List<SupplierBillDetail> details, connection, tx);
                if (!dr.Success) { tx.Rollback(); return dr; }

                foreach (var detail in details)
                {
                    var movement = new ItemMovements
                    {
                        ItemId       = detail.ProductId,
                        StoreId      = detail.StoreId,
                        Quantity     = detail.Quantity,
                        MovementType = EnumMovementType.Salida,
                        MovementDate = DateTime.Now,
                        Reference    = $"Cancelación Factura Proveedor {billId}",
                        ReferenceId  = billId
                    };

                    Result mr = _movementsRepo.CreateAndUpdateInventory(movement, connection, tx);
                    if (!mr.Success) { tx.Rollback(); return mr; }
                }

                Result delR = _detailRepo.DeleteByBillId(billId, connection, tx);
                if (!delR.Success) { tx.Rollback(); return delR; }

                tx.Commit();
                return Result.Ok(EnumTypeStates.Success, "Supplier bill cancelled successfully");
            }
            catch (Exception ex) { tx.Rollback(); return Result.Fail(EnumTypeStates.Error, ex.Message); }
        }
    }
}
