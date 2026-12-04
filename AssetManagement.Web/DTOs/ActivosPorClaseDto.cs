namespace AssetManagement.Web.DTOs
{
    public class ActivosPorClaseDto
    {
        public string Clase { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal ValorAdquisicionTotal { get; set; }
        public decimal ValorNetoTotal { get; set; }
    }
}
