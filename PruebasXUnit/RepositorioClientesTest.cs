using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using polizas_api.Controllers;
using polizas_api.Datos;
using polizas_api.Entidades;
using polizas_api.Interfaces;
using polizas_api.Repositorios;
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

        [Fact]
        public async Task EliminarCliente_Test()
        {   
            // Arrange
            var mockRepositorioClientes = new Mock<IClientesService>();
            int id = 1;
            mockRepositorioClientes.Setup(s => s.EliminarCliente(id))
                .ReturnsAsync(new NoContentResult());

            //Act
            var result = await mockRepositorioClientes.Object.EliminarCliente(id);

            //Assert
            Assert.IsType<NoContentResult>(result);
        }   

        [Fact]
        public async Task ActualizarCliente_Test()
        {
            // Arrange
            var mockRepositorioClientes = new Mock<IClientesService>();
            var cliente = new Cliente
            {
                Id = 1,
                Nombre = "Cliente",
                Apellido = "Test",
                Email = "updateCliente@gmail.com",
                Telefono = "1234567890"
            };

            mockRepositorioClientes.Setup(s => s.ActualizarCliente(cliente, 1))
                .ReturnsAsync(new OkResult());

            //Act
            var result = await mockRepositorioClientes.Object.ActualizarCliente(cliente, 1);

            //Assert
            Assert.IsType<OkResult>(result);
        }


        [Fact]
        public async Task AgregarClienteConDatos_Test()
        {
            //Arange
            var mockRepositorioClientes = new Mock<IClientesService>();
            var cliente = new Cliente
            {
                Id = 1,
                Nombre = "Cliente",
                Apellido = "Test",
                Email = "testcliente@gmail.com",
                Telefono = "1234567890"
            };

            mockRepositorioClientes.Setup(r => r.AgregarCliente(cliente))
                .ReturnsAsync(new CreatedResult());

            //Act
            var result = await mockRepositorioClientes.Object.AgregarCliente(cliente);

            //Assert
            Assert.IsType<CreatedResult>(result);
        }    

        [Fact]
        public void ObtenerClientesDTOConDatos_Test()
        {
            // Arrange
            var mockMapper = new Mock<IMapper>();
            var mockContext = new Mock<ApplicationDbContext>();
            var repositorioClientes = new RepositorioClientes(mockMapper.Object, mockContext.Object);
            // Act
            var result = repositorioClientes.ObtenerClientesDTO();
            // Assert
            Assert.NotNull(result);
        }

        [Theory]
        [InlineData(1, true)]
        [InlineData(2, true)]
        public async Task ObtenerClientesDiversosEscenarios_Test(int id, bool incluirPolizas)
        {
            // Arrange
            var mockRepositorioClientes = new Mock<IClientesService>();

            if (incluirPolizas)
            {
                mockRepositorioClientes
                .Setup(r => r.ObtenerClientes(id, incluirPolizas))
                .ReturnsAsync(new Cliente
                {
                    Id = id,
                    Nombre = "Juan",
                    Apellido = "Perez",
                    Email = "test@gmail.com",
                    Telefono = "1234567890",
                    Polizas =
                    [
                        new Poliza
                    {
                        Id = 1,
                        PolizaNombre = "Poliza 1",
                        ClienteId = id
                    }
                    ]
                });
            }
            else
            {
                mockRepositorioClientes
                .Setup(r => r.ObtenerClientes(id, incluirPolizas))
                .ReturnsAsync(new Cliente
                {
                    Id = id,
                    Nombre = "Ian",
                    Apellido = "Perez",
                    Email = "testIan@gmail.com",
                    Telefono = "145345435445"
                });
            }

            // Act
            var result = await mockRepositorioClientes.Object.ObtenerClientes(id, incluirPolizas);

            // Assert
            await Verify(result);
        }
    }
}
