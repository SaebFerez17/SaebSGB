using System;
using System.Collections.Generic;

namespace SaebSMG.Modelo.Balance
{
    /// <summary>Resumen de las entregas (envíos entregados) de un día.</summary>
    public class DailyBalance
    {
        public DateTime Date { get; set; }
        public int DeliveriesCount { get; set; }
        public int ClientsCount { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal TotalProducts { get; set; }

        public List<BalanceProductLine> Products { get; set; } = new();
        public List<BalanceDeliveryLine> Deliveries { get; set; } = new();
    }

    /// <summary>Cantidad total entregada de un producto en el día.</summary>
    public class BalanceProductLine
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
    }

    /// <summary>Una entrega (envío entregado) del día.</summary>
    public class BalanceDeliveryLine
    {
        public int BillNumber { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int ItemsCount { get; set; }
    }
}
