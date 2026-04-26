using SaebSMG.Modelo.Persona;
using SaebSMG.Repository.Person;
using SaebSMG.Tools;
using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Controlador.PersonController
{
    internal class SupplierController
    {
        SupplierRepository supplierRepository;
        public SupplierController()
        {
            supplierRepository = new SupplierRepository();
        }

        public Result Create(string name, string address, int nit)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(address) || nit <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "Datos inválidos");
            Supplier supplier = new Supplier { Name = name, Address = address, Nit = nit };
            return supplierRepository.Create(supplier);
        }

        public Result GetAll(out List<Supplier> suppliers)
        {
            return supplierRepository.GetAll(out suppliers);
        }

        public Result GetByNit(int nit, out Supplier supplier)
        {
            if (nit <= 0)
            {
                supplier = null;
                return Result.Fail(EnumTypeStates.InvalidData, "NIT inválido");
            }
            return supplierRepository.GetByNit(nit, out supplier);
        }

        public Result Desactivate(Supplier supplier)
        {
            if (supplier == null || supplier.Nit <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "NIT inválido");
            return supplierRepository.Deactivate(supplier.Nit);
        }
        public Result Activate(Supplier supplier)
        {
            if (supplier == null || supplier.Nit <= 0)
                return Result.Fail(EnumTypeStates.InvalidData, "NIT inválido");
            return supplierRepository.Activate(supplier.Nit);
        }

        public Result Search(string txt, bool isDeletedView, out List<Supplier> suppliers)
        {
            return supplierRepository.Search(txt, isDeletedView, out suppliers);
        }

        public Result Update(int nit, string name, string address)
        {
            if (nit <= 0 || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(address))
                return Result.Fail(EnumTypeStates.InvalidData, "Datos inválidos");
            Supplier supplier = new Supplier { Nit = nit, Name = name, Address = address };
            return supplierRepository.Update(supplier);
        }
    }
}
