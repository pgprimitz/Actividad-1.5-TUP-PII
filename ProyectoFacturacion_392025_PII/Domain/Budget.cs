using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Domain
{
    public class Budget // 1.67 Creamos para las facturas
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Client { get; set; }
        public PayMethod? PayMethod { get; set; } // 1.68A Creamos la clase para el metodo de pago

        public bool Active { get; set; }

        public List<BudgetDetails> details; // 1.70 Creamos la lista de detalles

        public List<BudgetDetails> GetDetails()
        {
            return details; // 1.71 Si la lista es nula, la inicializamos
        }

        public Budget() 
        {
            details = new List<BudgetDetails>(); // 1.72 Inicializamos la lista en el constructor
        }

        public void AddDetail(BudgetDetails detail)
        {
            if (detail != null)
            {
                details.Add(detail); // 1.73 Creamos el metodo para agregar detalles
            }
        }
        public void RemoveDetail(int index)
        {
            details.RemoveAt(index); // 1.74 Creamos el metodo para eliminar detalles
        }

        public override string ToString()
        {
            return Id + " " + Date + " " + Client + " " + PayMethod; // 1.75 lo que devuelve en consola
        }

    }
}
