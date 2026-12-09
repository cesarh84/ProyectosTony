using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using polizas_api.Controllers;
using polizas_api.Datos;
using polizas_api.Entidades;
using polizas_api.Interfaces;
using polizas_api.Repositorios;
using Microsoft.EntityFrameworkCore;
using polizas_api.DTOs;

namespace PruebasXUnit
{
    public class RepositorioPolizasTest
    {
        [Fact]
        public async Task EliminarPoliza_Test()
        {
            // Arrange
            var mockRepositorioPolizas = new Mock<IPolizasService>();
            var polizaId = 1;
            mockRepositorioPolizas.Setup(s => s.EliminarPoliza(polizaId))
                .ReturnsAsync(new NoContentResult());

            //Act
            var result = await mockRepositorioPolizas.Object.EliminarPoliza(polizaId);

            //Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task ActualizarPolizaEscenarioCorrecto_Test()
        {
            // Arrange
            var mockRepositorioPolizas = new Mock<IPolizasService>();
            var polizaItem = new Poliza
            {
                Id = 1,
                PolizaNombre = "PolizaTest",
                ClienteId = 1,
                UsuarioId = "sdfasfas-asdfasdf-asdfadsf"
            };

            mockRepositorioPolizas.Setup(s => s.ActualizarPoliza(polizaItem, 1))
                .ReturnsAsync(new OkResult());

            //Act
            var result = await mockRepositorioPolizas.Object.ActualizarPoliza(polizaItem, 1);

            //Assert
            Assert.IsType<OkResult>(result);
        }

        [Theory]
        [InlineData("PolizaTest", 1)]
        [InlineData("", 1)]
        [InlineData("PolizaTest", 2)] //prueba para cuando los ids no coinciden
        public async Task AgregarPolizaConDatosEscenarioCorrecto_Test(string nombrePoliza, int clienteId)
        {
            //Arange
            var mockRepositorioPolizas = new Mock<IPolizasService>();
            var mockContext = new Mock<ApplicationDbContext>();

            var poliza = new Poliza
            {
                PolizaNombre = nombrePoliza,
                ClienteId = clienteId
            };

            if (string.IsNullOrEmpty(nombrePoliza))
            {
                mockRepositorioPolizas.Setup(r => r.AgregarPoliza(poliza))
                    .ReturnsAsync(new BadRequestObjectResult("El nombre de la poliza es requerido"));
            }
            else if (clienteId != 1)
            {

                mockRepositorioPolizas.Setup(r => r.AgregarPoliza(poliza))
                    .ReturnsAsync(new BadRequestObjectResult($"El cliente de la poliza id {poliza.Id} no existe"));
            }
            else
            {
                mockRepositorioPolizas.Setup(r => r.AgregarPoliza(poliza))
                    .ReturnsAsync(new CreatedResult());
            }

            //Act
            var result = await mockRepositorioPolizas.Object.AgregarPoliza(poliza);

            //Assert
            if (string.IsNullOrEmpty(nombrePoliza))
            {
                Assert.IsType<BadRequestObjectResult>(result);
            }
            else if (clienteId != 1)
            {
                Assert.IsType<BadRequestObjectResult>(result);
            }
            else
            {
                Assert.IsType<CreatedResult>(result);
            }
        }

        [Fact]
        public async Task ObtenerPolizas_Test()
        {
            // Arrange
            var mockRepositorioPolizas = new Mock<IPolizasService>();
            var idpoliza = 1;

            mockRepositorioPolizas
                .Setup(r => r.ObtenerPolizas(idpoliza))
                .ReturnsAsync(new PolizasDTO {
                    Id = idpoliza,
                    NombrePoliza = "Poliza1",
                    ClienteId = 1,
                    Clientes = new List<ClienteCompletoDTO>
                    {
                        new ClienteCompletoDTO
                        {
                            Id = 1,
                            Nombre = "Cliente1",
                            Apellido = "Apellido1",
                            Email = "cliente1@example.com",
                            Telefono = "1234567890"
                        }
                    },
                    UsuarioId = "usuario1"
                });

            // Act
            var result = await mockRepositorioPolizas.Object.ObtenerPolizas(idpoliza);

            // Assert
            await Verify(result);
        }
    }
}
