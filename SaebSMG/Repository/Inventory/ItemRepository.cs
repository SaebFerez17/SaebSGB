using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Inventory;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System.Data;

namespace SaebSMG.Repository.Inventory
{
    internal class ItemRepository
    {
        public ItemRepository() { }

        public Result GetAll(bool? i, out List<Item> items)
        {
            items = new List<Item>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = i == true ? "SELECT * FROM Items WHERE IsActive = 1 ORDER BY Id ASC" :
                             i == false ? "SELECT * FROM Items WHERE IsActive = 0 ORDER BY Id ASC" :
                                          "SELECT * FROM Items ORDER BY Id ASC";
                items = connection.Query<Item>(sql).ToList();
                return Result.Ok(EnumTypeStates.Success, "Items obtenidos correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result Search(string text, out List<Item> items)
        {
            items = new List<Item>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(true, out items);

                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT * FROM Items WHERE IsActive = 1 AND (Code LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%') ORDER BY Id ASC";
                items = connection.Query<Item>(sql, new { text }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result Create(Item item)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "INSERT INTO Items (Code, Name, IsActive, Weight, Presentation, MinStock) " +
                             "VALUES (@Code, @Name, 1, @Weight, @Presentation, @MinStock)";
                connection.Execute(sql, new { item.Code, item.Name, item.Weight, item.Presentation, item.MinStock });
                return Result.Ok(EnumTypeStates.Created, "Item creado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result Update(Item item)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Items SET Name = @Name, Weight = @Weight, Presentation = @Presentation, MinStock = @MinStock " +
                             "WHERE Code = @Code";
                connection.Execute(sql, new { item.Code, item.Name, item.Weight, item.Presentation, item.MinStock });
                return Result.Ok(EnumTypeStates.Updated, "Item actualizado correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result Deactivate(Item item)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Items SET IsActive = 0 WHERE Id = @Id";
                connection.Execute(sql, new { item.Id });
                return Result.Ok(EnumTypeStates.Deactivated, "Item desactivado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result Activate(Item item)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "UPDATE Items SET IsActive = 1 WHERE Id = @Id";
                connection.Execute(sql, new { item.Id });
                return Result.Ok(EnumTypeStates.Activated, "Item activado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result Exist(int code, out bool exists)
        {
            exists = false;
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Items WHERE Code = @code) THEN 1 ELSE 0 END AS bit)";
                exists = connection.ExecuteScalar<bool>(sql, new { code });
                return Result.Ok(EnumTypeStates.Success, "Verificación realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result SearchDeleted(string text, out List<Item> items)
        {
            items = new List<Item>();
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return GetAll(false, out items);
                using SqlConnection connection = ConnectionDB.GetConnection();
                string sql = "SELECT * FROM Items WHERE IsActive = 0 AND (Code LIKE '%' + @text + '%' OR Name LIKE '%' + @text + '%') ORDER BY Id ASC";
                items = connection.Query<Item>(sql, new { text }).ToList();
                return Result.Ok(EnumTypeStates.Success, "Búsqueda de eliminados realizada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
        public Result SearchWithStock(string text, bool isDeleted, out DataTable result)
        {
            result = new DataTable();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                string sql = @"
                SELECT 
                    i.Code, i.Name, i.Weight, i.Presentation, i.MinStock,
                    st.Name AS StoreName, s.Stock
                FROM Items i
                LEFT JOIN InventoryStock s  ON i.Id = s.ItemId
                LEFT JOIN Stores st         ON s.StoreId = st.Id
                WHERE i.IsActive = @isActive
                  AND (@text = '' OR i.Code LIKE '%' + @text + '%' OR i.Name LIKE '%' + @text + '%')
                ORDER BY i.Id, st.Name";

                var rows = connection.Query(sql, new { isActive = !isDeleted, text = text ?? "" }).ToList();

                result.Columns.Add("Código");
                result.Columns.Add("Nombre");
                result.Columns.Add("Peso / kg");
                result.Columns.Add("Presentación");
                result.Columns.Add("Total");
                result.Columns.Add("MinStock");

                var storeNames = rows
                    .Select(r => (string)r.StoreName)
                    .Where(n => n != null)
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();

                foreach (var name in storeNames)
                    result.Columns.Add(name);

                foreach (var g in rows.GroupBy(r => r.Code))
                {
                    var first = g.First();
                    var row = result.NewRow();
                    row["Código"] = first.Code;
                    row["Nombre"] = first.Name;
                    row["Peso / kg"] = first.Weight;
                    row["Presentación"] = ((EnumPresentation)(int)first.Presentation).ToString();
                    row["MinStock"] = (decimal)first.MinStock;

                    var stocks = g.Where(x => x.StoreName != null).ToList();
                    row["Total"] = stocks.Sum(s => (decimal)s.Stock);

                    foreach (var name in storeNames)
                        row[name] = g.FirstOrDefault(x => x.StoreName == name)?.Stock ?? 0m;
                    result.Rows.Add(row);
                }

                return Result.Ok(EnumTypeStates.Success, "Items con stock obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}