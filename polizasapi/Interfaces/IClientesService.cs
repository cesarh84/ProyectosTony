using Microsoft.AspNetCore.Mvc;
using polizas_api.DTOs;
using polizas_api.Entidades;

namespace polizas_api.Interfaces
{
    public interface IClientesService
    {
        Task<IEnumerable<ClienteDTO>> ObtenerClientesDTO();
        Task<Cliente?> ObtenerClientes(int id, bool incluirPolizas);
        Task<ActionResult> AgregarCliente(Cliente cliente);
        Task<ActionResult> ActualizarCliente(Cliente cliente, int id);
        Task<ActionResult> EliminarCliente(int id);
    }
}
