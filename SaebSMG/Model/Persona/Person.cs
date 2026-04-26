using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Modelo.Persona
{
    public class Person
    {
        public int Id { get; set; }
        public string Cc { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string? LastName2 { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreationDate { get; set; }
        public bool IsActive { get; set; }
        public string FullName => $"{Name} {LastName} {LastName2}".TrimEnd();
        public Person() 
        {
        }
        public Person(string cc, string name, string lastName, string? lastName2, string phone, string address) 
        {
            Cc = cc;
            Name = name;
            LastName = lastName;
            LastName2 = lastName2;
            Phone = phone;
            Address = address;
            CreationDate = DateTime.Now;
            IsActive = true;
        }
    }
}
