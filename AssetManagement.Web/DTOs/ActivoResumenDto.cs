namespace AssetManagement.Web.DTOs
{
    public class ActivoResumenDto
    {
        public int IdActivo { get; set; }
        public string DescripcionActivo { get; set; } = string.Empty;
        public string Clase { get; set; } = string.Empty;
        public string Responsable { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal ValorAdquisicion { get; set; }
        public decimal ValorNeto { get; set; }
    }
}