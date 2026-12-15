using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using polizas_api.Datos;
using polizas_api.DTOs;
using polizas_api.Entidades;
using polizas_api.Interfaces;
using polizas_api.Servicios;

namespace polizas_api.Repositorios
{
    public class RepositorioPolizas: IPolizasService
    {
        private readonly IMapper mapper;
        private readonly ApplicationDbContext context;
        private readonly IServicioUsuarios servicioUsuarios;
        public RepositorioPolizas(IMapper mapper, ApplicationDbContext context, IServicioUsuarios servicioUsuarios)
        {
            this.mapper = mapper;
            this.context = context;
            this.servicioUsuarios = servicioUsuarios;
        }

        public async Task<PolizasDTO?> ObtenerPolizas(int id)
        {

            var usuario = await servicioUsuarios.ObtenerUsuario();

            return await context.Polizas
                .Include(x => x.Cliente)
                .Select(p => new PolizasDTO
                {
                    Id = p.Id,
                    NombrePoliza = p.PolizaNombre,
                    ClienteId = p.ClienteId,
                    Clientes = new List<ClienteCompletoDTO>
                    {
                        new ClienteCompletoDTO
                        {
                            Id = p.Cliente.Id,
                            Nombre = p.Cliente.Nombre,
                            Apellido = p.Cliente.Apellido,
                            Email = p.Cliente.Email,
                            Telefono = p.Cliente.Telefono
                        }
                    },
                    UsuarioId = p.UsuarioId
                })
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuario!.Id);
        }

        public async Task<ActionResult> AgregarPoliza(Poliza poliza)
        {
            var existeCliente = await context.Clientes.AnyAsync(x => x.Id == poliza.ClienteId);
            if (!existeCliente)
            {
                return new BadRequestObjectResult($"El cliente de la poliza id {poliza.Id} no existe");
            }

            if (poliza.PolizaNombre == null || poliza.PolizaNombre == "")
            {
                return new BadRequestObjectResult("El nombre de la poliza es requerido");
            }

            var usuario = await servicioUsuarios.ObtenerUsuario();

            if (usuario == null)
            {
                return new NotFoundObjectResult("Usuario no encontrado");
            }

            poliza.UsuarioId = usuario.Id;
            context.Add(poliza);
            await context.SaveChangesAsync();
            return new CreatedResult();
        }

        public async Task<ActionResult> ActualizarPoliza(Poliza poliza, int id)
        {
            if (poliza.Id != id)
            {
                return new BadRequestObjectResult("Los ids deben de coincidir.");
            }

            var existeCliente = await context.Clientes.AnyAsync(x => x.Id == poliza.ClienteId);
            if (!existeCliente)
            {
                return new BadRequestObjectResult($"El cliente de la poliza id {poliza.Id} no existe");
            }

            var polizaBusqueda = await context.Polizas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (polizaBusqueda == null)
            {
                return new NotFoundObjectResult("No se encontró la poliza con el id proporcionado.");
            }

            var usuario = await servicioUsuarios.ObtenerUsuario();
            
            if (polizaBusqueda!.UsuarioId != usuario!.Id)
            {
                return new ForbidResult();
            }
            else
            {
                poliza.UsuarioId = usuario.Id;
            }

            context.Update(poliza);
            await context.SaveChangesAsync();
            return new OkResult();
        }

        public async Task<ActionResult> EliminarPoliza(int id)
        {
            var usuario = await servicioUsuarios.ObtenerUsuario();
            var registrosBorrados = await context.Polizas.Where(x => x.Id == id && x.UsuarioId == usuario!.Id).ExecuteDeleteAsync();
            if (registrosBorrados == 0)
            {
                return new NotFoundObjectResult("No se encontró la poliza con el id proporcionado.");
            }
            return new NoContentResult();
        }

    }
}
