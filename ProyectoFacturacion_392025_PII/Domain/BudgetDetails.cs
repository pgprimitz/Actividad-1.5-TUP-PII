using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Domain
{
    public class BudgetDetails
    {
        public int Id { get; set; }
        public Article? Article { get; set; } // Creamos la clase para el articulo
        public int Quantity { get; set; }
        public Budget? Budget { get; set; } // Creamos para las facturas
    }
}
