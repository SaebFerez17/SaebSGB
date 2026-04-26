using SaebSMG.Modelo.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Factura
{
    public class SupplierBill
    {
        public int Id { get; set; }
        public int BillNumber { get; set; }
        public int NitSupplier { get; set; }
        public DateTime CreationDate { get; set; }

        public SupplierBill(int billNumber,int nitSupplier)
        {
            BillNumber = billNumber;
            NitSupplier = nitSupplier;
            CreationDate = DateTime.Now;
        }
        public SupplierBill() { }


    }
}
