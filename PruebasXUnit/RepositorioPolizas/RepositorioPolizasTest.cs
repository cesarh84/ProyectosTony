using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using polizas_api.Entidades;
using polizas_api.Repositorios;
using polizas_api.Servicios;
using PruebasXUnit.Utilidades;
using Xunit;

namespace PruebasXUnit
{
    public class RepositorioPolizasTest
    {
        private const string UsuarioActualId = "usuario-actual";
        private const string OtroUsuarioId = "otro-usuario";

        private static RepositorioPolizas CrearRepositorio(
            polizas_api.Datos.ApplicationDbContext context,
            IdentityUser? usuario)
        {
            var mockServicioUsuarios = new Mock<IServicioUsuarios>();
            mockServicioUsuarios
                .Setup(servicio => servicio.ObtenerUsuario())
                .ReturnsAsync(usuario);

            return new RepositorioPolizas(
                Mock.Of<IMapper>(),
                context,
                mockServicioUsuarios.Object);
        }

        private static IdentityUser CrearUsuario(string id)
        {
            return new IdentityUser
            {
                Id = id,
                UserName = $"{id}@example.com",
                NormalizedUserName = $"{id.ToUpperInvariant()}@EXAMPLE.COM",
                Email = $"{id}@example.com",
                NormalizedEmail = $"{id.ToUpperInvariant()}@EXAMPLE.COM",
                SecurityStamp = Guid.NewGuid().ToString()
            };
        }

        private static Cliente CrearCliente(int id = 1)
        {
            return new Cliente
            {
                Id = id,
                Nombre = "Juan",
                Apellido = "Perez",
                Email = $"juan{id}@example.com",
                Telefono = "1234567890"
            };
        }

        private static Poliza CrearPoliza(
            int clienteId = 1,
            string usuarioId = UsuarioActualId,
            string nombre = "Poliza de prueba",
            int id = 0)
        {
            return new Poliza
            {
                Id = id,
                PolizaNombre = nombre,
                ClienteId = clienteId,
                UsuarioId = usuarioId
            };
        }

        private static async Task PrepararUsuariosYClienteAsync(
            polizas_api.Datos.ApplicationDbContext context,
            params IdentityUser[] usuarios)
        {
            context.Users.AddRange(usuarios);
            context.Clientes.Add(CrearCliente());
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task ObtenerPolizas_PerteneceAlUsuario_DevuelvePolizaConCliente()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);

            await PrepararUsuariosYClienteAsync(context, usuario);

            var poliza = CrearPoliza(nombre: "Poliza de hogar", usuarioId: usuario.Id);
            context.Polizas.Add(poliza);
            await context.SaveChangesAsync();
            var polizaId = poliza.Id;

            context.ChangeTracker.Clear();
            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.ObtenerPolizas(polizaId);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(polizaId, resultado.Id);
            Assert.Equal("Poliza de hogar", resultado.NombrePoliza);
            Assert.Equal(1, resultado.ClienteId);
            Assert.Equal(usuario.Id, resultado.UsuarioId);

            var cliente = Assert.Single(resultado.Clientes);
            Assert.Equal(1, cliente.Id);
            Assert.Equal("Juan", cliente.Nombre);
            Assert.Equal("Perez", cliente.Apellido);
            Assert.Equal("juan1@example.com", cliente.Email);
        }

        [Fact]
        public async Task ObtenerPolizas_PolizaInexistente_DevuelveNull()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            await PrepararUsuariosYClienteAsync(context, usuario);

            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.ObtenerPolizas(999);

            // Assert
            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObtenerPolizas_PerteneceAOtroUsuario_DevuelveNull()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuarioActual = CrearUsuario(UsuarioActualId);
            var otroUsuario = CrearUsuario(OtroUsuarioId);
            await PrepararUsuariosYClienteAsync(context, usuarioActual, otroUsuario);

            var polizaAjena = CrearPoliza(usuarioId: otroUsuario.Id);
            context.Polizas.Add(polizaAjena);
            await context.SaveChangesAsync();
            var polizaId = polizaAjena.Id;

            context.ChangeTracker.Clear();
            var repositorio = CrearRepositorio(context, usuarioActual);

            // Act
            var resultado = await repositorio.ObtenerPolizas(polizaId);

            // Assert
            Assert.Null(resultado);
        }

        [Fact]
        public async Task AgregarPoliza_ConDatosValidos_PersistePolizaYAsignaUsuario()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            await PrepararUsuariosYClienteAsync(context, usuario);

            var poliza = new Poliza
            {
                PolizaNombre = "Poliza nueva",
                ClienteId = 1
            };

            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.AgregarPoliza(poliza);

            // Assert
            Assert.IsType<CreatedResult>(resultado);

            context.ChangeTracker.Clear();
            var polizaGuardada = await context.Polizas
                .AsNoTracking()
                .SingleAsync(p => p.Id == poliza.Id);

            Assert.Equal("Poliza nueva", polizaGuardada.PolizaNombre);
            Assert.Equal(1, polizaGuardada.ClienteId);
            Assert.Equal(usuario.Id, polizaGuardada.UsuarioId);
        }

        [Fact]
        public async Task AgregarPoliza_ClienteInexistente_DevuelveBadRequest()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var poliza = new Poliza
            {
                PolizaNombre = "Poliza sin cliente",
                ClienteId = 999
            };
            var repositorio = CrearRepositorio(context, CrearUsuario(UsuarioActualId));

            // Act
            var resultado = await repositorio.AgregarPoliza(poliza);

            // Assert
            Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.Equal(0, await context.Polizas.CountAsync());
        }

        [Fact]
        public async Task AgregarPoliza_NombreVacio_DevuelveBadRequest()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            context.Clientes.Add(CrearCliente());
            await context.SaveChangesAsync();

            var poliza = new Poliza
            {
                PolizaNombre = string.Empty,
                ClienteId = 1
            };
            var repositorio = CrearRepositorio(context, CrearUsuario(UsuarioActualId));

            // Act
            var resultado = await repositorio.AgregarPoliza(poliza);

            // Assert
            Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.Equal(0, await context.Polizas.CountAsync());
        }

        [Fact]
        public async Task AgregarPoliza_UsuarioNoEncontrado_DevuelveNotFound()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            context.Clientes.Add(CrearCliente());
            await context.SaveChangesAsync();

            var poliza = new Poliza
            {
                PolizaNombre = "Poliza sin usuario",
                ClienteId = 1
            };
            var repositorio = CrearRepositorio(context, usuario: null);

            // Act
            var resultado = await repositorio.AgregarPoliza(poliza);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
            Assert.Equal("Usuario no encontrado", notFound.Value);
            Assert.Equal(0, await context.Polizas.CountAsync());
        }

        [Fact]
        public async Task ActualizarPoliza_DatosValidosYPropietario_ActualizaRegistro()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            await PrepararUsuariosYClienteAsync(context, usuario);

            var polizaOriginal = CrearPoliza(nombre: "Poliza original", usuarioId: usuario.Id, id: 1);
            context.Polizas.Add(polizaOriginal);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var polizaActualizada = CrearPoliza(
                nombre: "Poliza actualizada",
                usuarioId: OtroUsuarioId,
                id: 1);
            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.ActualizarPoliza(polizaActualizada, id: 1);

            // Assert
            Assert.IsType<OkResult>(resultado);

            var polizaGuardada = await context.Polizas
                .AsNoTracking()
                .SingleAsync(p => p.Id == 1);

            Assert.Equal("Poliza actualizada", polizaGuardada.PolizaNombre);
            Assert.Equal(usuario.Id, polizaGuardada.UsuarioId);
        }

        [Fact]
        public async Task ActualizarPoliza_IdNoCoincide_DevuelveBadRequest()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var repositorio = CrearRepositorio(db.Context, CrearUsuario(UsuarioActualId));
            var poliza = CrearPoliza(id: 2);

            // Act
            var resultado = await repositorio.ActualizarPoliza(poliza, id: 1);

            // Assert
            Assert.IsType<BadRequestObjectResult>(resultado);
        }

        [Fact]
        public async Task ActualizarPoliza_ClienteInexistente_DevuelveBadRequest()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            context.Users.Add(usuario);
            context.Clientes.Add(CrearCliente());
            await context.SaveChangesAsync();

            var poliza = CrearPoliza(clienteId: 999, usuarioId: usuario.Id, id: 1);
            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.ActualizarPoliza(poliza, id: 1);

            // Assert
            Assert.IsType<BadRequestObjectResult>(resultado);
        }

        [Fact]
        public async Task ActualizarPoliza_PolizaInexistente_DevuelveNotFound()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            await PrepararUsuariosYClienteAsync(context, usuario);

            var repositorio = CrearRepositorio(context, usuario);
            var poliza = CrearPoliza(id: 999, usuarioId: usuario.Id);

            // Act
            var resultado = await repositorio.ActualizarPoliza(poliza, id: 999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(resultado);
        }

        [Fact]
        public async Task ActualizarPoliza_PerteneceAOtroUsuario_DevuelveForbidYNoModificaRegistro()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuarioActual = CrearUsuario(UsuarioActualId);
            var otroUsuario = CrearUsuario(OtroUsuarioId);
            await PrepararUsuariosYClienteAsync(context, usuarioActual, otroUsuario);

            context.Polizas.Add(CrearPoliza(
                nombre: "Poliza de otro usuario",
                usuarioId: otroUsuario.Id,
                id: 1));
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var repositorio = CrearRepositorio(context, usuarioActual);
            var intentoDeActualizacion = CrearPoliza(
                nombre: "Intento de modificación",
                usuarioId: usuarioActual.Id,
                id: 1);

            // Act
            var resultado = await repositorio.ActualizarPoliza(intentoDeActualizacion, id: 1);

            // Assert
            Assert.IsType<ForbidResult>(resultado);

            var registroOriginal = await context.Polizas
                .AsNoTracking()
                .SingleAsync(p => p.Id == 1);

            Assert.Equal("Poliza de otro usuario", registroOriginal.PolizaNombre);
            Assert.Equal(otroUsuario.Id, registroOriginal.UsuarioId);
        }

        [Fact]
        public async Task EliminarPoliza_PerteneceAlUsuario_EliminaRegistro()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            await PrepararUsuariosYClienteAsync(context, usuario);

            var poliza = CrearPoliza(usuarioId: usuario.Id);
            context.Polizas.Add(poliza);
            await context.SaveChangesAsync();
            var polizaId = poliza.Id;
            context.ChangeTracker.Clear();

            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.EliminarPoliza(polizaId);

            // Assert
            Assert.IsType<NoContentResult>(resultado);
            Assert.False(await context.Polizas.AnyAsync(p => p.Id == polizaId));
        }

        [Fact]
        public async Task EliminarPoliza_PolizaInexistente_DevuelveNotFound()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuario = CrearUsuario(UsuarioActualId);
            await PrepararUsuariosYClienteAsync(context, usuario);

            var repositorio = CrearRepositorio(context, usuario);

            // Act
            var resultado = await repositorio.EliminarPoliza(999);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
            Assert.Equal("No se encontró la poliza con el id proporcionado.", notFound.Value);
        }

        [Fact]
        public async Task EliminarPoliza_PerteneceAOtroUsuario_DevuelveNotFoundYConservaRegistro()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var usuarioActual = CrearUsuario(UsuarioActualId);
            var otroUsuario = CrearUsuario(OtroUsuarioId);
            await PrepararUsuariosYClienteAsync(context, usuarioActual, otroUsuario);

            var polizaAjena = CrearPoliza(usuarioId: otroUsuario.Id);
            context.Polizas.Add(polizaAjena);
            await context.SaveChangesAsync();
            var polizaId = polizaAjena.Id;
            context.ChangeTracker.Clear();

            var repositorio = CrearRepositorio(context, usuarioActual);

            // Act
            var resultado = await repositorio.EliminarPoliza(polizaId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(resultado);

            var registroConservado = await context.Polizas
                .AsNoTracking()
                .SingleOrDefaultAsync(p => p.Id == polizaId);

            Assert.NotNull(registroConservado);
            Assert.Equal(otroUsuario.Id, registroConservado.UsuarioId);
        }
    }
}
