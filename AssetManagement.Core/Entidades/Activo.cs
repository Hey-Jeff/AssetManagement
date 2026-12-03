namespace AssetManagement.Core.Entidades;
public class Activo
{
    public int IdActivo { get; set; }
    public int IdClase { get; set; }
    public int? IdUbicacion { get; set; }
    public int IdDuenno { get; set; }
    public int IdEstado { get; set; }
    public string DescripcionActivo { get; set; } = string.Empty;
    public decimal ValorAdquisicion { get; set; }
    public DateTime FechaAdquisicion { get; set; }
    public int PeriodosDepreciados { get; set; }
    public Clase Clase { get; set; } = null!;
    public Usuario Duenno { get; set; } = null!;
    public Estado Estado { get; set; } = null!;
}
