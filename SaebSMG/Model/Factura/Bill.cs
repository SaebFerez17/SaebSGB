using SaebSMG.Modelo.Persona;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Factura
{
    public class Bill
    {
        public int Id { get; set; }
        public int BillNumber { get; set; } // numero de la factura real
        public DateTime CreationDate { get; set; }
        public int ClientId { get; set; }
        public string Address { get; set; }
        public EnumBillState State { get; set; }
        public Bill(int id, int billNumber, DateTime creationDate, int clientId, EnumBillState state)
        {
            Id = id;
            BillNumber = billNumber;
            CreationDate = creationDate;
            ClientId = clientId;
            State = state;
        }
        public Bill() { }
    }
}
