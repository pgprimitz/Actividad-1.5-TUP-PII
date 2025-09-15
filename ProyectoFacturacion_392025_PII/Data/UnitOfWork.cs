using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Data
{
    public class UnitOfWork : IDisposable // 1.79 UnitOfWork patron de diseño y añadimos el IDisposable 
    {
        private readonly SqlConnection _connection; // 1.80 Creamos la conexion
        private SqlTransaction _transaction; // 1.81 Creamos la transaccion
        private IBudgetRepository _budgetRepository; // 1.82 Creamos la variable del repositorio

        public UnitOfWork()
        {
            _connection = new SqlConnection(Properties.Resources.ConnectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction(); // 1.83 Iniciamos la transaccion
        }

        public IBudgetRepository BudgetRepository // 1.84 Propiedad para acceder al repositorio
        {
            get
            {
                if (_budgetRepository == null)
                {
                    _budgetRepository = new BudgetRepository(_connection, _transaction); // 1.85 Inicializamos el repositorio pasamos la cadena de conexion y transaccion
                }
                return _budgetRepository;
            }
        }

        public void SaveChanges()
        {
            try
            {
                _transaction.Commit(); // 1.86 Si todo va bien, confirmamos la transaccion
            }
            catch (Exception ex)
            {
                _transaction.Rollback(); // 1.87 Si hay un error, deshacemos la transaccion
                throw new Exception("Error al guardar cambios en la bd", ex);
            }
        }

        public void Dispose() // 1.88 Implementamos el Dispose para liberar recursos
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
            }
            if (_connection != null)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }
    }
}
