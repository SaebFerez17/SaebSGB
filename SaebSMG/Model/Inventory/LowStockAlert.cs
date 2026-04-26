using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Inventory
{
    public class LowStockAlert
    {
        public int ItemId { get; set; }
        public int StoreId { get; set; }
        public decimal Stock { get; set; }
        public LowStockAlert() { }
    }
}
