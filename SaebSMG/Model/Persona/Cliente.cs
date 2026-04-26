using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Persona
{
    public class Cliente : Person
    {
        public Cliente()
        {
        }
        public Cliente(string cc, string name, string lastName, string? lastName2, string phone, string address) : base(cc, name, lastName, lastName2, phone, address)
        {
        }
    }
}
