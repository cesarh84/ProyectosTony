using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using polizas_api.Datos;
using polizas_api.DTOs;
using polizas_api.Entidades;
using polizas_api.Interfaces;
using polizas_api.Repositorios;
using polizas_api.Servicios;

namespace polizas_api.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IClientesService repositorioClientes;

        public ClientesController(ApplicationDbContext context, IMapper mapper, IServicioUsuarios servicioUsuarios,
            IClientesService repositorioClientes)
        {
            this.context = context;
            this.mapper = mapper;
            this.servicioUsuarios = servicioUsuarios;
            this.repositorioClientes = repositorioClientes;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IEnumerable<Cliente>> Get()
        {
            return await context.Clientes.ToListAsync();
        }

        [HttpGet]
        [Route("/clientesdto")]
        public async Task<IEnumerable<ClienteDTO>> GetClientesDTO()
        {
            return await repositorioClientes.ObtenerClientesDTO();
        }

        [HttpGet("{id:int}")] //api/clientes/id?incluirPolizas=true|false
        public async Task<ActionResult<Cliente>> Get([FromRoute] int id,[FromQuery] bool incluirPolizas)
        {
            var cliente = await repositorioClientes.ObtenerClientes(id, incluirPolizas);
            if (cliente == null)
            {
                return NotFound();
            }
            return cliente;
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Cliente cliente)
        {
            return await repositorioClientes.AgregarCliente(cliente);
        }

        [HttpPut("{id:int}")] //api/clientes/id
        public async Task<ActionResult> Put(Cliente cliente, int id)
        {
            return await repositorioClientes.ActualizarCliente(cliente, id);
        }

        [HttpDelete("{id:int}")] //api/clientes/id
        public async Task<ActionResult> Delete(int id)
        {
            return await repositorioClientes.EliminarCliente(id);
        }
    }
}
