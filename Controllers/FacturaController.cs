using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GESFactura.Services;
using GESFactura.DTOs;

namespace GESFactura.Controllers
{
    [ApiKey]
    [Route("api/[controller]")]
    [ApiController]
    
    public class FacturaController : ControllerBase
    {
        private readonly FacturaService _service;
        public FacturaController(FacturaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("listarFacturas")]
        [ApiKey]
        public async Task<ActionResult> ListarFacturas()
        {
            var facturas = await _service.ListaFacturas();
            if (facturas == null)
                return NotFound();
            return Ok(facturas);
        }

        
        [HttpGet]
        [Route("obtenerFacturasCompradorPorRut/{rutcomprador}")]
        [ApiKey]
        public async Task<ActionResult> ObtenerFacturasCompradorPorRut(string rutcomprador)
        {
            var facturas = await _service.ObtenerFacturasCompradorPorRut(rutcomprador);
            if (facturas == null)
                return NotFound();
            return Ok(facturas);
        }
        
        [HttpGet]
        [Route("obtenerCompradorTieneMasCompras")]
        [ApiKey]
        public async Task<ActionResult> ObtenerCompradorTieneMasCompras()
        {
            var comprador = await _service.ObtenerCompradorTieneMasCompras();
            if (comprador == null)
                return NotFound();
            return Ok(comprador);
        }
        
        [HttpGet]
        [Route("listarCompradores")]
        [ApiKey]
        public async Task<ActionResult> ListarCompradores()
        {
            var facturas = await _service.ListaCompradores();
            if (facturas == null)
                return NotFound();
            return Ok(facturas);
        }

        
        [HttpGet]
        [Route("listarFacturasAgrupadasComuna")]
        [ApiKey]
        public async Task<ActionResult> ListarFacturasAgrupadasComuna()
        {
            var facturas = await _service.ListaFacturasPorComuna();
            if (facturas == null)
                return NotFound();
            return Ok(facturas);
        }

        [HttpPost]
        [Route("buscarFacturasPorComuna")]
        [ApiKey]
        public async Task<ActionResult> BuscarFacturaPorComuna(FacturaPorComunaDTO factura)
        {
            if (factura == null)
                return BadRequest("Parámetros inválidos");

            var facturas = await _service.BuscarFacturaPorComuna(factura.NumeroDocumento.ToString(), factura.ComunaComprador.ToString());
            if (facturas == null)
                return NotFound();
            return Ok(facturas);
        }
    }
}
