using Microsoft.AspNetCore.Mvc;
using polizas_api.DTOs;
using polizas_api.Entidades;

namespace polizas_api.Interfaces
{
    public interface IPolizasService
    {
        Task<PolizasDTO?> ObtenerPolizas(int id);
        Task<ActionResult> AgregarPoliza(Poliza poliza);
        Task<ActionResult> ActualizarPoliza(Poliza poliza, int id);
        Task<ActionResult> EliminarPoliza(int id);
    }
}
