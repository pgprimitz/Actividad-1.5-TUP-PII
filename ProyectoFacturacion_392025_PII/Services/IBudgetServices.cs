using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoFacturacion_392025_PII.Domain;

namespace ProyectoFacturacion_392025_PII.Services
{
    public interface IBudgetServices
    {
        List<Budget> GetAllBudgets();
        Budget GetBudgetById(int id);
        bool AddBudget(Budget budget); // 1.76 Insertar presupuesto | using ProyectoFacturacion_392025_PII.Domain;
        bool UpdateBudget(Budget budget);
        bool DeleteBudget(int id);
    }
}
