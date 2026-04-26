using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Inventory
{
    internal class Item
    {
        public int Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public decimal Weight { get; set; }
        public decimal MinStock { get; set; }
        public EnumPresentation Presentation { get; set; }
        public string DisplayByCode => $"{Code} - {Name}";
        public string DisplayByName => $"{Name} - {Code}";
        public Item(int id, int code, string name, bool isActive, decimal weight)
        {
            Id = id;
            Code = code;
            Name = name;
            IsActive = isActive;
            Weight = weight;
        }
        public Item()
        {
        }
    }
}
