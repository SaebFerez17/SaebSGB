using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Tools.Enums
{
    public enum EnumBillState
    {
        Canceled = 0,
        Pending = 1,
        Delivered = 2,
        Frozen = 3
    }

    public static class EnumBillStateExtensions
    {
        /// <summary>Nombre del estado en español para mostrar en la interfaz.</summary>
        public static string ToSpanish(this EnumBillState state) => state switch
        {
            EnumBillState.Pending   => "Pendiente",
            EnumBillState.Delivered => "Entregada",
            EnumBillState.Canceled  => "Cancelada",
            EnumBillState.Frozen    => "Congelada",
            _ => state.ToString()
        };
    }
}
