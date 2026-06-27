using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Factura;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Repository.Factura
{
    internal class SupplierBillRepository
    {
        public SupplierBillRepository() { }

        public Result Create(SupplierBill bill, out int id, SqlConnection connection, SqlTransaction transaction)
        {
            id = 0;
            try
            {
                string sql = "INSERT INTO SupplierBills (BillNumber, NitSupplier, CreationDate) OUTPUT INSERTED.Id VALUES (@BillNumber, @NitSupplier, @CreationDate)";
                id = connection.QuerySingle<int>(sql, new { bill.BillNumber, bill.NitSupplier, bill.CreationDate }, transaction);
                return Result.Ok(EnumTypeStates.Created, "Factura creada correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result Update(SupplierBill bill, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string sql = "UPDATE SupplierBills SET BillNumber = @BillNumber, NitSupplier = @NitSupplier, CreationDate = @CreationDate WHERE Id = @Id";
                connection.Execute(sql, new { bill.BillNumber, bill.NitSupplier, bill.CreationDate, bill.Id }, transaction);
                return Result.Ok(EnumTypeStates.Updated, "Factura actualizada correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetAll(out List<SupplierBill> bills)
        {
            bills = new List<SupplierBill>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                bills = connection.Query<SupplierBill>("SELECT * FROM SupplierBills ORDER BY CreationDate DESC").ToList();
                return Result.Ok(EnumTypeStates.Success, "Facturas obtenidas correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetById(int id, out SupplierBill bill)
        {
            bill = null;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                bill = connection.QueryFirstOrDefault<SupplierBill>("SELECT * FROM SupplierBills WHERE Id = @id", new { id });
                return Result.Ok(EnumTypeStates.Success, "Factura obtenida correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetBySupplier(int nitSupplier, out List<SupplierBill> bills)
        {
            bills = new List<SupplierBill>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                bills = connection.Query<SupplierBill>("SELECT * FROM SupplierBills WHERE NitSupplier = @nitSupplier ORDER BY CreationDate DESC", new { nitSupplier }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Facturas del proveedor obtenidas correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetByDateRange(DateTime from, DateTime to, out List<SupplierBill> bills)
        {
            bills = new List<SupplierBill>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                bills = connection.Query<SupplierBill>("SELECT * FROM SupplierBills WHERE CreationDate >= @from AND CreationDate < @to ORDER BY CreationDate DESC", new { from, to }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Facturas por rango de fecha obtenidas correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        public Result GetAllWithDetails(out DataTable result)
        {
            result = new DataTable();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                string sql = @"
                SELECT
                    sb.Id,
                    sb.BillNumber           AS Código,
                    sp.Name                 AS Proveedor,
                    sb.CreationDate         AS Fecha,
                    i.Name                  AS Ítem,
                    st.Name                 AS Bodega,
                    sbd.Quantity            AS Cantidad
                FROM SupplierBills sb
                INNER JOIN Proveedores          sp  ON sb.NitSupplier  = sp.Nit
                INNER JOIN SupplierBillDetails sbd ON sb.Id           = sbd.BillId
                INNER JOIN Items               i   ON sbd.ProductId   = i.Id
                INNER JOIN Stores              st  ON sbd.StoreId     = st.Id
                ORDER BY sb.CreationDate DESC, sb.Id";

                var rows = connection.Query(sql).ToList();

                result.Columns.Add("Id");
                result.Columns.Add("Código");
                result.Columns.Add("Proveedor");
                result.Columns.Add("Fecha");
                result.Columns.Add("Ítem");
                result.Columns.Add("Bodega");
                result.Columns.Add("Cantidad");

                foreach (var r in rows)
                {
                    var row = result.NewRow();
                    row["Id"] = r.Id;
                    row["Código"] = r.Código;
                    row["Proveedor"] = r.Proveedor; 
                    row["Fecha"] = ((DateTime)r.Fecha).ToString("dd/MM/yyyy HH:mm");
                    row["Ítem"] = r.Ítem;
                    row["Bodega"] = r.Bodega;
                    row["Cantidad"] = r.Cantidad;
                    result.Rows.Add(row);
                }

                return Result.Ok(EnumTypeStates.Success, "Facturas con detalles obtenidas");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}
