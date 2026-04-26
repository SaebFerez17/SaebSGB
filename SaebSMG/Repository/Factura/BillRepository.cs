using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Persona;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;

namespace SaebSMG.Repository.Factura
{
    internal class BillRepository
    {
        public BillRepository() { }

        public Result GetAll(bool delivered, out List<Bill> bills)
        {
            bills = new List<Bill>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                if (delivered == null)
                {
                    bills = connection.Query<Bill>(
                        "SELECT * FROM Bills ORDER BY Id DESC"
                    ).ToList();

                    return Result.Ok(EnumTypeStates.Success, "Facturas obtenidas correctamente");
                }

                bills = connection.Query<Bill>(
                    "SELECT * FROM Bills WHERE State = @state ORDER BY Id DESC",
                    new { state = delivered == true ? (int)EnumBillState.Delivered : (int)EnumBillState.Pending }
                ).ToList();

                return Result.Ok(EnumTypeStates.Success, "Facturas filtradas correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result GetById(int id, out Bill bill)
        {
            bill = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                bill = connection.QueryFirstOrDefault<Bill>(
                    "SELECT * FROM Bills WHERE Id = @id",
                    new { id });

                return Result.Ok(EnumTypeStates.Success, "Factura obtenida");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result Create(Bill bill, out int id, SqlConnection connection, SqlTransaction transaction)
        {
            id = 0;
            try
            {
                string sql = @"INSERT INTO Bills (BillNumber, CreationDate, ClientId, State, Address)
                               VALUES (@BillNumber, @CreationDate, @ClientId, @State, @Address); 
                               SELECT CAST(SCOPE_IDENTITY() as int);";

                id = connection.ExecuteScalar<int>(sql, new
                {
                    bill.BillNumber,
                    bill.CreationDate,
                    bill.ClientId,
                    State = (int)bill.State,
                    bill.Address
                }, transaction);

                return Result.Ok(EnumTypeStates.Success, "Factura creada correctamente");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result Update(Bill bill, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = @"UPDATE Bills SET BillNumber = @BillNumber,
                               CreationDate = @CreationDate,
                               ClientId = @ClientId,
                               State = @State,
                               Address = @Address
                               WHERE Id = @Id";

                connection.Execute(sql, new
                {
                    bill.Id,
                    bill.BillNumber,
                    bill.CreationDate,
                    bill.ClientId,
                    State = (int)bill.State,
                    bill.Address
                }, transaction);

                return Result.Ok(EnumTypeStates.Success, "Factura actualizada");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result UpdateState(int billId, EnumBillState state)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Bills SET State = @state WHERE Id = @billId";

                connection.Execute(sql, new
                {
                    state = (int)state,
                    billId
                });

                return Result.Ok(EnumTypeStates.Success, "Estado actualizado");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result GetByState(EnumBillState state, out List<Bill> bills)
        {
            bills = new List<Bill>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                string sql = "SELECT * FROM Bills WHERE State = @state ORDER BY Id DESC";

                bills = connection.Query<Bill>(sql, new
                {
                    state = (int)state
                }).ToList();

                return Result.Ok(EnumTypeStates.Success, "Facturas filtradas");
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
                    CASE WHEN EXISTS (SELECT 1 FROM Bills WHERE Id = @id)
                    THEN 1 ELSE 0 END AS bit)";

                exists = connection.ExecuteScalar<bool>(sql, new { id });

                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }

        public Result UpdateState(int billId, EnumBillState state, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "UPDATE Bills SET State = @state WHERE Id = @billId";
                connection.Execute(sql, new { state = (int)state, billId }, transaction);
                return Result.Ok(EnumTypeStates.Success, "Estado actualizado");
            }
            catch (Exception ex)
            {
                return Result.Fail(EnumTypeStates.Error, ex.Message);
            }
        }
    }
}