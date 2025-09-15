using Microsoft.AspNetCore.Mvc;
using ProyectoFacturacion_392025_PII.Domain;
using ProyectoFacturacion_392025_PII.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetServices _service;

        public BudgetsController(IBudgetServices service)
        {
            _service = service;
        }

        private bool IsBudgetValid(Budget value)
        {
            return true;
        }

// -------------------------------------------------- //

        [HttpGet("/Budgets")]
        public IActionResult Get()
        {
            try
            {
                return Ok(_service.GetAllBudgets());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

// -------------------------------------------------- //

        [HttpGet("/BudgetsByID/" + "{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_service.GetBudgetById(id));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error no se encontro la factura con ese ID: "+id });
            }
        }

// -------------------------------------------------- //

        [HttpPost("/BudgetsNew")]
        public IActionResult Post([FromBody] Budget? value)
        {
            try
            {
                if (value == null || !IsBudgetValid(value))
                {
                    return BadRequest(new { message = "Factura incorrecta" });
                }
                if (_service.AddBudget(value))
                {
                    return Ok(new { message = "Factura registrada con exito" });
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "No se pudo guardar la factura, sin error especifico" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = ex.Message });
            }
        }

// -------------------------------------------------- //

        [HttpPut("/BudgetsUpdates")]
        public IActionResult Put([FromBody] Budget? value)
        {
            try
            {
                if (value == null || !IsBudgetValid(value))
                {
                    return BadRequest(new { message = "Factura incorrecta" });
                }
                if (_service.AddBudget(value))
                {
                    return Ok(new { message = "Factura actualizada con exito" });
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "No se pudo guardar la factura, sin error especifico" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = ex.Message });
            }
        }
   
// -------------------------------------------------- //

        [HttpDelete("/BudgetsDelete/" + "{id}")]
        public IActionResult Delete(int id)
        {
            if (_service.GetBudgetById(id) != null)
            {
                try
                {
                    return Ok(_service.DeleteBudget(id));
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error no se encontro la factura a eliminar !!!" });
                }
            }
            else
            {
                throw new Exception("No existe una factura con ese id!");
            }
        }
    }
}
