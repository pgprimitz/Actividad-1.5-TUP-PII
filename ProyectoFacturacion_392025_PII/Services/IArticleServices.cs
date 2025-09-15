using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoFacturacion_392025_PII.Domain;

namespace ProyectoFacturacion_392025_PII.Services
{
    public interface IArticleServices
    {
        List<Article> GetAll(); // 1.23 using ProyectoFacturacion_392025_PII.Domain;
        Article GetById(int id);
        bool Save(Article article); // 1.24 bool porque devuelve si se guardo o no (Update y Insert es lo mismo)
        bool Delete(int id); // 1.25 Delete por id
    }
}
