using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using polizas_api.Controllers;
using polizas_api.Datos;
using polizas_api.Entidades;
using polizas_api.Interfaces;
using polizas_api.Repositorios;
using polizas_api.Utilidades;
using PruebasXUnit.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace PruebasXUnit
{

    public class RepositorioClientesTest
    {

        private static RepositorioClientes CrearRepositorio(
            ApplicationDbContext context)
        {
            return new RepositorioClientes(Mock.Of<IMapper>(), context);
        }

        private static IMapper CrearMapper()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AutoMapperProfiles>();
            });

            configuration.AssertConfigurationIsValid();
            return configuration.CreateMapper();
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

        private static Cliente CrearClienteConPoliza(int clienteId = 1)
        {
            var cliente = CrearCliente(clienteId);
            cliente.Polizas.Add(new Poliza
            {
                Id = 1,
                PolizaNombre = "Poliza 1",
                ClienteId = clienteId
            });

            return cliente;
        }

        [Fact]
        public async Task ObtenerClientes_ConPolizasIncluidas_DevuelveClienteConPolizas()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;

            context.Clientes.Add(CrearClienteConPoliza());
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var repositorio = CrearRepositorio(context);

            // Act
            var resultado = await repositorio.ObtenerClientes(1, incluirPolizas: true);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(1, resultado.Id);
            Assert.Equal("Juan", resultado.Nombre);
            Assert.Single(resultado.Polizas);
            Assert.Equal("Poliza 1", resultado.Polizas[0].PolizaNombre);
        }

        [Fact]
        public async Task ObtenerClientes_SinIncluirPolizas_NoCargaLaRelacion()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;

            context.Clientes.Add(CrearClienteConPoliza());
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var repositorio = CrearRepositorio(context);

            // Act
            var resultado = await repositorio.ObtenerClientes(1, incluirPolizas: false);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(1, resultado.Id);
            Assert.False(
                context.Entry(resultado)
                    .Collection(cliente => cliente.Polizas)
                    .IsLoaded);
        }

        [Fact]
        public async Task ObtenerClientes_ClienteInexistente_DevuelveNull()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var repositorio = CrearRepositorio(db.Context);

            // Act
            var resultado = await repositorio.ObtenerClientes(999, incluirPolizas: true);

            // Assert
            Assert.Null(resultado);
        }

        [Fact]
        public async Task AgregarCliente_ConDatosValidos()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var repositorio = CrearRepositorio(context);
            var cliente = CrearCliente();

            // Act
            var resultado = await repositorio.AgregarCliente(cliente);

            // Assert
            Assert.IsType<CreatedResult>(resultado);

            var clienteGuardado = await context.Clientes
                .AsNoTracking()
                .SingleOrDefaultAsync(c => c.Id == cliente.Id);

            Assert.NotNull(clienteGuardado);
            Assert.Equal(cliente.Nombre, clienteGuardado.Nombre);
            Assert.Equal(cliente.Email, clienteGuardado.Email);
        }

        [Fact]
        public async Task ActualizarCliente_IdCoincide_ActualizaRegistro()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;
            var clienteOriginal = CrearCliente();

            context.Clientes.Add(clienteOriginal);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var clienteActualizado = CrearCliente();
            clienteActualizado.Nombre = "Carlos";
            clienteActualizado.Apellido = "Lopez";
            clienteActualizado.Email = "carlos@example.com";

            var repositorio = CrearRepositorio(context);

            // Act
            var resultado = await repositorio.ActualizarCliente(clienteActualizado, id: 1);

            // Assert
            Assert.IsType<OkResult>(resultado);

            var registroGuardado = await context.Clientes
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.Equal("Carlos", registroGuardado.Nombre);
            Assert.Equal("Lopez", registroGuardado.Apellido);
            Assert.Equal("carlos@example.com", registroGuardado.Email);
        }

        [Fact]
        public async Task ActualizarCliente_IdNoCoincide_DevuelveBadRequest()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var repositorio = CrearRepositorio(db.Context);
            var cliente = CrearCliente(id: 2);

            // Act
            var resultado = await repositorio.ActualizarCliente(cliente, id: 1);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.Equal("El id del cliente no coincide.", badRequest.Value);
        }

        [Fact]
        public async Task ActualizarCliente_ClienteInexistente_DevuelveNotFound()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var repositorio = CrearRepositorio(db.Context);
            var cliente = CrearCliente(id: 999);

            // Act
            var resultado = await repositorio.ActualizarCliente(cliente, id: 999);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
            Assert.Equal(
                "No se encontró el cliente con el id proporcionado.",
                notFound.Value);
        }

        [Fact]
        public async Task EliminarCliente_ClienteExistente_EliminaRegistro()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;

            context.Clientes.Add(CrearCliente());
            await context.SaveChangesAsync();

            var repositorio = CrearRepositorio(context);

            // Act
            var resultado = await repositorio.EliminarCliente(1);

            // Assert
            Assert.IsType<NoContentResult>(resultado);
            Assert.False(await context.Clientes.AnyAsync(c => c.Id == 1));
        }

        [Fact]
        public async Task EliminarCliente_ClienteInexistente_DevuelveNotFound()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var repositorio = CrearRepositorio(db.Context);

            // Act
            var resultado = await repositorio.EliminarCliente(999);

            // Assert
            Assert.IsType<NotFoundResult>(resultado);
        }

        [Fact]
        public async Task ObtenerClientesDTO_ConClientes_DevuelveTodosLosDTOConNombreCompleto()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var context = db.Context;

            context.Clientes.AddRange(
                CrearCliente(id: 1),
                new Cliente
                {
                    Id = 2,
                    Nombre = "Maria",
                    Apellido = "Garcia",
                    Email = "maria@example.com",
                    Telefono = "0987654321"
                });

            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            // En esta prueba usamos AutoMapper real, no un mock,
            // porque estamos comprobando el mapeo Cliente -> ClienteDTO.
            var repositorio = new RepositorioClientes(CrearMapper(), context);

            // Act
            var resultado = (await repositorio.ObtenerClientesDTO()).ToList();

            // Assert
            Assert.Equal(2, resultado.Count);

            var juan = Assert.Single(resultado.Where(dto => dto.Id == 1));
            Assert.Equal("Juan Perez", juan.NombreCompleto);

            var maria = Assert.Single(resultado.Where(dto => dto.Id == 2));
            Assert.Equal("Maria Garcia", maria.NombreCompleto);
        }

        [Fact]
        public async Task ObtenerClientesDTO_SinClientes_DevuelveColeccionVacia()
        {
            // Arrange
            await using var db = await SqliteDbUtilidades.CreateAsync();
            var repositorio = new RepositorioClientes(CrearMapper(), db.Context);

            // Act
            var resultado = await repositorio.ObtenerClientesDTO();

            // Assert
            Assert.NotNull(resultado);
            Assert.Empty(resultado);
        }


    }
}
