namespace AssetManagement.Core.Entidades;
public class PeriodoDepreciacion
{
    public int IdActivo { get; set; }
    public int Anio { get; set; }
    public Activo Activo { get; set; } = null!;
}
