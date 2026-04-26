using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Persona
{
    public class Freighter : Person
    {
        public DateTime EntryDate { get; set; }
        public string FullName => $"{Name} {LastName} {LastName2}".Trim();
        public Freighter() { }
        public Freighter(string cc, string name, string lastName, string? lastName2, string phone, string direction, DateTime entryDate) : base(cc, name, lastName, lastName2, phone, direction)
        {
            EntryDate = entryDate;
        }
    }
}
