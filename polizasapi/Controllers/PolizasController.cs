using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using polizas_api.Datos;
using polizas_api.DTOs;
using polizas_api.Entidades;
using polizas_api.Interfaces;
using polizas_api.Servicios;

namespace polizas_api.Controllers
{
    [ApiController]
    [Route("api/polizas")]
    [Authorize]
    public class PolizasController: ControllerBase  
    {
        private readonly ApplicationDbContext context;
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IPolizasService repositorioPolizas;

        public PolizasController(ApplicationDbContext context, IServicioUsuarios servicioUsuarios,
            IPolizasService repositorioPolizas)
        {
            this.context = context;
            this.servicioUsuarios = servicioUsuarios;
            this.repositorioPolizas = repositorioPolizas;
        }

        [HttpGet]
        public async Task<IEnumerable<Poliza>> Get()
        {
            return await context.Polizas.ToListAsync();
        }

        [HttpGet("{id:int}")] //api/polizas/id
        public async Task<ActionResult<PolizasDTO>> Get(int id)
        {
            var poliza = await repositorioPolizas.ObtenerPolizas(id);   
            if (poliza == null)
            {
                return NotFound();
            }
            return poliza;
        }

        [HttpPost]
        public async Task<ActionResult> Post(Poliza poliza)
        {
            return await repositorioPolizas.AgregarPoliza(poliza);
        }

        [HttpPut("{id:int}")] //api/polizas/id
        public async Task<ActionResult> Put(Poliza poliza, int id)
        {
            return await repositorioPolizas.ActualizarPoliza(poliza, id);   
        }

        [HttpDelete("{id:int}")] //api/polizas/id
        public async Task<ActionResult> Delete(int id)
        {
            return await repositorioPolizas.EliminarPoliza(id);
        }
    }
}
