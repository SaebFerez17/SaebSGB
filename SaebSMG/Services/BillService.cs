using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Repository;
using SaebSMG.Repository.Factura;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Services
{
    public class BillService
    {
        private readonly BillRepository _billRepository = new();
        private readonly BillDetailRepository _detailRepository = new();

        // ── Queries ─────────────────────────────────────────────
        public Result GetByState(EnumBillState state, out List<BillM> bills) =>
            _billRepository.GetByState(state, out bills);

        public Result GetById(int id, out BillM bill) =>
            _billRepository.GetById(id, out bill);

        public Result GetByClient(int clientId, out List<BillM> bills) =>
            _billRepository.GetByClient(clientId, out bills);

        public Result GetDetails(int billId, out List<BillDetail> details) =>
            _detailRepository.GetByBillId(billId, out details);

        // ── Create ──────────────────────────────────────────────
        public Result CreateWithDetails(BillM bill, List<BillDetail> details)
        {
            if (!ValidateData(bill, out string error))
                return Result.Fail(EnumTypeStates.InvalidData, error);

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var tx = connection.BeginTransaction();
            try
            {
                Result r = _billRepository.Create(bill, out int id, connection, tx);
                if (!r.Success) { tx.Rollback(); return r; }
                bill.Id = id;

                foreach (var detail in details)
                {
                    detail.BillId = bill.Id;
                    Result dr = _detailRepository.Create(detail, connection, tx);
                    if (!dr.Success) { tx.Rollback(); return dr; }
                }

                tx.Commit();
                return Result.Ok(EnumTypeStates.Created, "Factura creada correctamente");
            }
            catch (Exception ex) { tx.Rollback(); return Result.Fail(EnumTypeStates.Error, ex.Message); }
        }

        // ── Update ──────────────────────────────────────────────
        public Result UpdateWithDetails(BillM bill, List<BillDetail> newDetails)
        {
            if (!ValidateData(bill, out string error))
                return Result.Fail(EnumTypeStates.InvalidData, error);

            using SqlConnection connection = ConnectionDB.GetConnection();
            connection.Open();
            using var tx = connection.BeginTransaction();
            try
            {
                Result r = _billRepository.Update(bill, connection, tx);
                if (!r.Success) { tx.Rollback(); return r; }

                Result oldR = _detailRepository.GetByBillId(bill.Id, out List<BillDetail> oldDetails, connection, tx);
                if (!oldR.Success) { tx.Rollback(); return oldR; }

                foreach (var old in oldDetails)
                {
                    if (!newDetails.Any(n => n.ProductId == old.ProductId))
                    {
                        Result dr = _detailRepository.Delete(old.Id, connection, tx);
                        if (!dr.Success) { tx.Rollback(); return dr; }
                    }
                }

                foreach (var newDetail in newDetails)
                {
                    newDetail.BillId = bill.Id;
                    var old = oldDetails.FirstOrDefault(o => o.ProductId == newDetail.ProductId);

                    if (old == null)
                    {
                        Result dr = _detailRepository.Create(newDetail, connection, tx);
                        if (!dr.Success) { tx.Rollback(); return dr; }
                    }
                    else if (newDetail.Quantity != old.Quantity)
                    {
                        newDetail.Id = old.Id;
                        Result dr = _detailRepository.Update(newDetail, connection, tx);
                        if (!dr.Success) { tx.Rollback(); return dr; }
                    }
                }

                tx.Commit();
                return Result.Ok(EnumTypeStates.Updated, "Factura actualizada correctamente");
            }
            catch (Exception ex) { tx.Rollback(); return Result.Fail(EnumTypeStates.Error, ex.Message); }
        }

        // ── State changes ────────────────────────────────────────
        public Result MarkAsPending(int billId) =>
            ChangeState(billId, EnumBillState.Pending);

        public Result MarkAsFrozen(int billId) =>
            ChangeState(billId, EnumBillState.Frozen);

        public Result MarkAsDelivered(int billId) =>
            ChangeState(billId, EnumBillState.Delivered);

        public Result Cancel(int billId)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            return _billRepository.UpdateState(billId, EnumBillState.Canceled);
        }

        // ── Private ──────────────────────────────────────────────
        private Result ChangeState(int billId, EnumBillState state)
        {
            if (billId <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Factura inválida");
            Result r = _billRepository.Exists(billId, out bool exists);
            if (!r.Success) return r;
            if (!exists) return Result.Fail(EnumTypeStates.NotFound, "La factura no existe");
            return _billRepository.UpdateState(billId, state);
        }

        private bool ValidateData(BillM bill, out string error)
        {
            error = string.Empty;
            if (bill == null) { error = "Factura inválida"; return false; }
            if (bill.BillNumber <= 0) { error = "Número de factura inválido"; return false; }
            if (bill.ClientId <= 0) { error = "Cliente inválido"; return false; }
            if (bill.CreationDate == default) bill.CreationDate = DateTime.Now;
            return true;
        }
        public Result UpdatePlaceAndPosition(int billId, string place, int? position) =>
        _billRepository.UpdatePlaceAndPosition(billId, place, position);

        public Result SaveTurnOrder(List<int> turnBillIds)
        {
            for (int i = 0; i < turnBillIds.Count; i++)
            {
                Result r = _billRepository.UpdatePlaceAndPosition(turnBillIds[i], "Priority", i);
                if (!r.Success) return r;
            }
            return Result.Ok(EnumTypeStates.Updated, "Orden guardado");
        }

        public Result MoveToList(int billId, int? position = null) =>
            _billRepository.UpdatePlaceAndPosition(billId, "List", position);
        public Result UpdateBlock(int billId, bool isBlock) =>
            _billRepository.UpdateBlock(billId, isBlock);
    }
}
