using Microsoft.Data.SqlClient;
using ProyectoFacturacion_392025_PII.Data;
using ProyectoFacturacion_392025_PII.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Services
{
    public class BudgetServices : IBudgetServices
    {
        public readonly SqlConnection _connection; // 1.90 Creamos la conexion
        public readonly SqlTransaction _trasaction; // 1.91 Creamos la transaccion
        private readonly UnitOfWork _unitOfWork; // 1.78 Creamos la variable del UnitOfWork

        // Implementar los servicios para manejar la logica de negocio

        public BudgetServices()
        {
            if (_unitOfWork == null)
            {
                _unitOfWork = new UnitOfWork(); // 1.89 Inicializamos el UnitOfWork en el constructor
            }    
        }

        public List<Budget> GetAllBudgets()
        {
            using (var uow = new UnitOfWork())
            {
                return uow.BudgetRepository.GetAll();
            }
        }

        public Budget GetBudgetById(int id)
        {
            using (var uow = new UnitOfWork())
            {
                return uow.BudgetRepository.GetById(id);
            }
        }
        public bool AddBudget(Budget budget)
        {
            using (var uow = new UnitOfWork())
            {
                try
                {
                    var budgetRepository = uow.BudgetRepository;
                    bool result = uow.BudgetRepository.Insert(budget);

                    if (!result) { return false; }

                    uow.SaveChanges();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool UpdateBudget(Budget budget)
        {
            using (var uow = new UnitOfWork())
            {
                try
                {
                    var budgetRepository = uow.BudgetRepository;
                    bool result = uow.BudgetRepository.Update(budget);

                    if (!result) { return false; }

                    uow.SaveChanges();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool DeleteBudget(int id)
        {
            using (var uow = new UnitOfWork())
            {
                try
                {
                    var budgetRepository = uow.BudgetRepository;
                    bool result = uow.BudgetRepository.Delete(id);

                    if (!result) { return false; }

                    uow.SaveChanges();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}
