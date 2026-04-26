using SaebSMG.Modelo.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Model.Persona
{
    internal class User:Person
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

    }
}
