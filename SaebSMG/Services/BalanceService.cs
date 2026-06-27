using Dapper;
using Microsoft.Data.SqlClient;
using SaebSMG.Modelo.Balance;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Linq;

namespace SaebSMG.Services
{
    /// <summary>
    /// Genera el balance del día sobre los envíos efectivamente entregados
    /// (IsDelivered = 1), usando su fecha de entrega real (DeliveryDate).
    /// </summary>
    public class BalanceService
    {
        public Result GetDailyBalance(DateTime day, out DailyBalance balance)
        {
            balance = new DailyBalance { Date = day.Date };
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                // Entregas del día (cada envío entregado = una entrega)
                var deliveries = connection.Query<BalanceDeliveryLine>(@"
                    SELECT  b.BillNumber AS BillNumber,
                            LTRIM(RTRIM(c.Name + ' ' + ISNULL(c.LastName, ''))) AS ClientName,
                            s.TotalWeight AS Weight,
                            (SELECT COUNT(*) FROM ShipmentDetails sd WHERE sd.ShipmentId = s.Id) AS ItemsCount
                    FROM Shipments s
                    INNER JOIN Bills b    ON s.BillId = b.Id
                    INNER JOIN Clientes c ON b.ClientId = c.Id
                    WHERE s.IsDelivered = 1
                      AND CAST(s.DeliveryDate AS date) = @day
                    ORDER BY s.DeliveryDate",
                    new { day = day.Date }).ToList();

                // Cantidad entregada por producto en el día
                var products = connection.Query<BalanceProductLine>(@"
                    SELECT  i.Code AS Code,
                            i.Name AS Name,
                            SUM(sd.Quantity) AS Quantity
                    FROM Shipments s
                    INNER JOIN ShipmentDetails sd ON sd.ShipmentId = s.Id
                    INNER JOIN Items i            ON sd.ItemId = i.Id
                    WHERE s.IsDelivered = 1
                      AND CAST(s.DeliveryDate AS date) = @day
                    GROUP BY i.Code, i.Name
                    ORDER BY i.Name",
                    new { day = day.Date }).ToList();

                // Clientes distintos atendidos
                int clients = connection.ExecuteScalar<int>(@"
                    SELECT COUNT(DISTINCT b.ClientId)
                    FROM Shipments s
                    INNER JOIN Bills b ON s.BillId = b.Id
                    WHERE s.IsDelivered = 1
                      AND CAST(s.DeliveryDate AS date) = @day",
                    new { day = day.Date });

                balance.Deliveries     = deliveries;
                balance.Products       = products;
                balance.DeliveriesCount = deliveries.Count;
                balance.ClientsCount    = clients;
                balance.TotalWeight     = deliveries.Sum(d => d.Weight);
                balance.TotalProducts   = products.Sum(p => p.Quantity);

                return Result.Ok(EnumTypeStates.Success, "Balance del día generado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        /// <summary>
        /// "Movimiento de factura": facturas con actividad en el día (creadas ese día
        /// o con envíos hechos ese día), cada una con sus eventos del día.
        /// </summary>
        public Result GetDayBillActivity(DateTime day, out List<BillActivityCard> cards)
        {
            cards = new List<BillActivityCard>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                var bills = connection.Query(@"
                    SELECT DISTINCT b.Id, b.BillNumber, b.CreationDate,
                           LTRIM(RTRIM(c.Name + ' ' + ISNULL(c.LastName, ''))) AS ClientName
                    FROM Bills b
                    INNER JOIN Clientes c ON b.ClientId = c.Id
                    WHERE CAST(b.CreationDate AS date) = @day
                       OR EXISTS (SELECT 1 FROM Shipments s
                                  INNER JOIN ShipmentDetails sd ON sd.ShipmentId = s.Id
                                  WHERE sd.BillId = b.Id AND CAST(s.CreationDate AS date) = @day)
                    ORDER BY b.CreationDate DESC",
                    new { day = day.Date }).ToList();

                foreach (var b in bills)
                {
                    int billId = (int)b.Id;
                    DateTime created = (DateTime)b.CreationDate;

                    var card = new BillActivityCard
                    {
                        BillId = billId,
                        BillNumber = (int)b.BillNumber,
                        ClientName = (string)b.ClientName,
                        BillDate = created
                    };

                    if (created.Date == day.Date)
                    {
                        card.Events.Add(new BillActivityEvent
                        {
                            Title = "Factura creada",
                            Time = created,
                            IsShipment = false
                        });
                    }

                    var shipments = connection.Query(@"
                        SELECT s.Id, s.CreationDate, s.TotalWeight, s.IsDelivered,
                               (SELECT COUNT(*) FROM ShipmentDetails sd
                                    WHERE sd.ShipmentId = s.Id AND sd.BillId = @billId) AS ItemsCount
                        FROM Shipments s
                        WHERE EXISTS (SELECT 1 FROM ShipmentDetails sd
                                      WHERE sd.ShipmentId = s.Id AND sd.BillId = @billId)
                          AND CAST(s.CreationDate AS date) = @day
                        ORDER BY s.CreationDate",
                        new { billId, day = day.Date }).ToList();

                    foreach (var s in shipments)
                    {
                        int items = (int)s.ItemsCount;
                        decimal weight = (decimal)s.TotalWeight;
                        bool delivered = (bool)s.IsDelivered;

                        card.Events.Add(new BillActivityEvent
                        {
                            Title = $"Envío realizado #{(int)s.Id}",
                            Detail = $"{items} ítem(s) · {weight:0.00} kg · {(delivered ? "Entregado" : "En proceso")}",
                            Time = (DateTime)s.CreationDate,
                            IsShipment = true,
                            ShipmentId = (int)s.Id
                        });
                    }

                    card.Events = card.Events.OrderBy(e => e.Time).ToList();

                    // Entregada completamente: existen envíos, ninguno pendiente de entrega
                    // y no queda mercancía sin despachar.
                    card.IsFullyDelivered = connection.ExecuteScalar<bool>(@"
                        SELECT CAST(CASE WHEN
                            EXISTS (SELECT 1 FROM ShipmentDetails WHERE BillId = @billId)
                            AND NOT EXISTS (SELECT 1 FROM Shipments s
                                            INNER JOIN ShipmentDetails sd ON sd.ShipmentId = s.Id
                                            WHERE sd.BillId = @billId AND s.IsDelivered = 0)
                            AND NOT EXISTS (
                                SELECT 1 FROM BillDetails bd
                                LEFT JOIN (
                                    SELECT sd.ItemId, SUM(sd.Quantity) AS Total
                                    FROM ShipmentDetails sd
                                    WHERE sd.BillId = @billId
                                    GROUP BY sd.ItemId
                                ) disp ON disp.ItemId = bd.ProductId
                                WHERE bd.BillId = @billId AND ISNULL(disp.Total, 0) < bd.Quantity
                            )
                        THEN 1 ELSE 0 END AS bit)",
                        new { billId });

                    cards.Add(card);
                }

                return Result.Ok(EnumTypeStates.Success, "Actividad de facturas obtenida");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }

        /// <summary>"Movimientos de mercancía": Kardex (ItemMovements) del día.</summary>
        public Result GetDayMovements(DateTime day, out List<BalanceMovementLine> movements)
        {
            movements = new List<BalanceMovementLine>();
            try
            {
                using SqlConnection connection = ConnectionDB.GetConnection();

                var rows = connection.Query(@"
                    SELECT i.Code AS Code, i.Name AS ItemName, st.Name AS Store,
                           m.Quantity AS Quantity, m.MovementType AS MovementType,
                           m.MovementDate AS Date, m.Reference AS Reference
                    FROM ItemMovements m
                    INNER JOIN Items  i  ON m.ItemId  = i.Id
                    INNER JOIN Stores st ON m.StoreId = st.Id
                    WHERE CAST(m.MovementDate AS date) = @day
                    ORDER BY m.MovementDate DESC",
                    new { day = day.Date }).ToList();

                foreach (var r in rows)
                {
                    movements.Add(new BalanceMovementLine
                    {
                        Code = (int)r.Code,
                        ItemName = (string)r.ItemName,
                        Store = (string)r.Store,
                        Quantity = (decimal)r.Quantity,
                        TypeLabel = ((EnumMovementType)(int)r.MovementType).ToString(),
                        Date = (DateTime)r.Date,
                        Reference = (string)(r.Reference ?? string.Empty)
                    });
                }

                return Result.Ok(EnumTypeStates.Success, "Movimientos del día obtenidos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Result.Fail(EnumTypeStates.DbError, "Error de base de datos.");
            }
        }
    }
}
