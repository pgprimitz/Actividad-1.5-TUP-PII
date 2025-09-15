using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using ProyectoFacturacion_392025_PII.Domain;
using ProyectoFacturacion_392025_PII.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {

        private readonly IArticleServices _service;

        public ArticlesController(IArticleServices service)
        {
            _service = service;
        }

        private bool IsArticleValid(Article value)
        {
            return true;
        }

// -------------------------------------------------- //

        [HttpGet("/Articles")]
        public IActionResult Get()
        {
            try
            {
                return Ok(_service.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

// -------------------------------------------------- //

        [HttpGet("/ArticlesByID/"+"{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_service.GetById(id));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error no se encontro el articulo !!!" });
            }
        }

// -------------------------------------------------- //

        [HttpPost("/ArticlesNew")]
        public IActionResult Post([FromBody] Article? value)
        {
            try
            {
                if (value == null || !IsArticleValid(value))
                {
                    return BadRequest(new { message = "Articulo incorrecto"} );
                }
                if (_service.Save(value))
                {
                    return Ok(new { message = "Articulo registrado con exito" });
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "No se pudo guardar el articulo, sin error especifico" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new 
                { menssage = ex.Message,
                  detalle = ex.InnerException?.Message
                });
            }
        }

// -------------------------------------------------- //

        [HttpPut("/ArticlesUpdate")]
        public IActionResult Put(int id, [FromBody] Article? value)
        {
            if (_service.GetById(id) != null)
            {
                try
                {
                    if (value == null || !IsArticleValid(value))
                    {
                        return BadRequest(new { message = "Articulo incorrecto"} );
                    }
                    if (_service.Save(value))
                    {
                        return Ok(new { message = "Articulo actualizado con exito" });
                    }
                    else
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "No se pudo actualizar el articulo" });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = ex.Message });
                }
            }
            else
            {
                throw new Exception("No existe un articulo con ese id! Debes hacer un POST");
            }
        }

// -------------------------------------------------- //

        [HttpDelete("/ArticlesDelete/"+"{id}")]
        public IActionResult Delete(int id)
        {
            if (_service.GetById(id) != null)
            {
                try
                {
                    return Ok(_service.Delete(id));
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error no se encontro el articulo a eliminar !!!" });
                }
            }
            else
            {
                throw new Exception("No existe un articulo con ese id!");
            }
        }
    }
}
