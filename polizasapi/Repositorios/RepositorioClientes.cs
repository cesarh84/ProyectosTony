using AutoMapper;
using polizas_api.DTOs;
using polizas_api.Datos;
using Microsoft.EntityFrameworkCore;
using polizas_api.Interfaces;
using polizas_api.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;

namespace polizas_api.Repositorios
{
    public class RepositorioClientes: IClientesService
    {
        private readonly IMapper mapper;
        private readonly ApplicationDbContext context;

        public RepositorioClientes(IMapper mapper, ApplicationDbContext context)
        {
            this.mapper = mapper;
            this.context = context;
        }

        public async Task<IEnumerable<ClienteDTO>> ObtenerClientesDTO()
        {
            return await context.Clientes.Select(c => new ClienteDTO
            {
                Id = c.Id,
                NombreCompleto = mapper.Map<ClienteDTO>(c).NombreCompleto
            }).AsNoTracking().ToListAsync();
        }

        public async Task<Cliente?> ObtenerClientes(int id, bool incluirPolizas)
        {
            if (incluirPolizas == true)
            {
                var cliente = await context.Clientes
                    .Include(x => x.Polizas)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);
                return cliente;
            } else
            {
                var cliente = await context.Clientes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);
                return cliente;
            }
        }

        public async Task<ActionResult> AgregarCliente(Cliente cliente)
        {
            context.Add(cliente);
            await context.SaveChangesAsync();
            return new CreatedResult();
        }

        public async Task<ActionResult> ActualizarCliente(Cliente cliente, int id)
        {
            if (cliente.Id != id)
            {
                return new BadRequestObjectResult("El id del cliente no coincide.");
            }

            var registroEncontrado = await context.Clientes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (registroEncontrado == null)
            {
                return new NotFoundObjectResult("No se encontró el cliente con el id proporcionado.");
            }   

            context.Update(cliente);
            await context.SaveChangesAsync();
            return new OkResult();
        }

        public async Task<ActionResult> EliminarCliente(int id)
        {
            var registrosBorrados = await context.Clientes.Where(x => x.Id == id).ExecuteDeleteAsync();
            if (registrosBorrados == 0)
            {
                return new NotFoundResult();
            }
            return new NoContentResult();
        }

    }
}
