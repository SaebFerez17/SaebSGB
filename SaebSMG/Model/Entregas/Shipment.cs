using SaebSMG.Modelo.Factura;
using SaebSMG.Modelo.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SaebSMG.Modelo.Entregas
{
    public class Shipment
    {
        public int Id { get; set; }
        public int FreighterId { get; set; }
        // Obsoleto: los envíos nuevos son multi-factura (ver ShipmentDetail.BillId).
        // Se conserva nullable por compatibilidad con envíos antiguos.
        public int? BillId { get; set; }
        public decimal TotalWeight { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public bool IsDelivered { get; set; }
        public Shipment() { }
    }

}
