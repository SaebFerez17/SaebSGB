using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Repository.Inventory
{
    internal class LowStockAlertRepository
    {
        public Result Sync(int itemId, int storeId, decimal stock, decimal minStock, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                if (stock < minStock)
                {
                    string sql = @"
                    IF EXISTS (SELECT 1 FROM LowStockAlerts WHERE ItemId = @itemId AND StoreId = @storeId)
                        UPDATE LowStockAlerts SET Stock = @stock WHERE ItemId = @itemId AND StoreId = @storeId
                    ELSE
                        INSERT INTO LowStockAlerts (ItemId, StoreId, Stock) VALUES (@itemId, @storeId, @stock)";
                    connection.Execute(sql, new { itemId, storeId, stock }, transaction);
                }
                else
                {
                    string sql = "DELETE FROM LowStockAlerts WHERE ItemId = @itemId AND StoreId = @storeId";
                    connection.Execute(sql, new { itemId, storeId }, transaction);
                }
                return Result.Ok(EnumTypeStates.Success, "Alerta sincronizada");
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
                    i.Code      AS Código,
                    i.Name      AS Ítem,
                    st.Name     AS Bodega,
                    a.Stock     AS Stock,
                    i.MinStock  AS Mínimo
                FROM LowStockAlerts a
                INNER JOIN Items  i  ON a.ItemId  = i.Id
                INNER JOIN Stores st ON a.StoreId = st.Id
                ORDER BY i.Name";

                var rows = connection.Query(sql).ToList();

                result.Columns.Add("Código");
                result.Columns.Add("Ítem");
                result.Columns.Add("Bodega");
                result.Columns.Add("Stock");
                result.Columns.Add("Mínimo");

                foreach (var r in rows)
                {
                    var row = result.NewRow();
                    row["Código"] = r.Código;
                    row["Ítem"] = r.Ítem;
                    row["Bodega"] = r.Bodega;
                    row["Stock"] = r.Stock;
                    row["Mínimo"] = r.Mínimo;
                    result.Rows.Add(row);
                }

                return Result.Ok(EnumTypeStates.Success, "Alertas obtenidas");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result GetCount(out int count)
        {
            count = 0;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM LowStockAlerts");
                return Result.Ok(EnumTypeStates.Success, "Conteo obtenido");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}
