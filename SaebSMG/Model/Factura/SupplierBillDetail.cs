using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Factura
{
    public class SupplierBillDetail
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public int ProductId { get; set; }
        public int StoreId { get; set; }
        public decimal Quantity { get; set; }

        public SupplierBillDetail() { }

        public SupplierBillDetail(int billId, int productId, int storeId, decimal quantity)
        {
            BillId = billId;
            ProductId = productId;
            StoreId = storeId;
            Quantity = quantity;
        }
    }
}
