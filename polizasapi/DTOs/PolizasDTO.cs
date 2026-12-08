namespace polizas_api.DTOs
{
    public class PolizasDTO
    {
        public int Id { get; set; }
        public required string NombrePoliza { get; set; }
        public int ClienteId { get; set; }
        public List<ClienteCompletoDTO> Clientes { get; set; } = new List<ClienteCompletoDTO>();
        public string? UsuarioId { get; set; }
    }
}
