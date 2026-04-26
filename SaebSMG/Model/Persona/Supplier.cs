using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Persona
{
    internal class Supplier
    {
        public string Address { get; set; }
        public string Name { get; set; }
        public int Nit { get; set; }

        public bool IsActive { get; set; } 

        public Supplier(string address, string name, int nit)
        {
            Address = address;
            Name = name;
            Nit = nit;
            IsActive = true;
        }
        public Supplier(){}
    }
}

