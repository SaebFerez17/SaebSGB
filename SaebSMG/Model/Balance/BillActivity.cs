using System;
using System.Collections.Generic;

namespace SaebSMG.Modelo.Balance
{
    /// <summary>
    /// Tarjeta grande de "Movimiento de factura": una factura con la actividad
    /// (creación y envíos) ocurrida en el día seleccionado.
    /// </summary>
    public class BillActivityCard
    {
        public int BillId { get; set; }
        public int BillNumber { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime BillDate { get; set; }

        /// <summary>Si toda la mercancía fue despachada y todos los envíos entregados.</summary>
        public bool IsFullyDelivered { get; set; }

        public List<BillActivityEvent> Events { get; set; } = new();

        public string Title => $"Factura #{BillNumber}";
        public string DateLabel => BillDate.ToString("dd/MM/yyyy");
        public string DeliveryStatusLabel => IsFullyDelivered
            ? "Entregada completamente"
            : "Pendiente por entregar";
    }

    /// <summary>Un evento dentro de la tarjeta: "Factura creada" o "Envío realizado".</summary>
    public class BillActivityEvent
    {
        public string Title { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public bool IsShipment { get; set; }
        public int ShipmentId { get; set; }

        public string TimeLabel => Time.ToString("HH:mm");
    }

    /// <summary>Una línea del Kardex (ItemMovements) del día.</summary>
    public class BalanceMovementLine
    {
        public int Code { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string TypeLabel { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Reference { get; set; } = string.Empty;

        public string TimeLabel => Date.ToString("HH:mm");
    }
}
