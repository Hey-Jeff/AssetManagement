namespace AssetManagement.Core.Entidades;
public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Contrasenna { get; set; } = string.Empty;
    public int IdRole { get; set; }
    public bool Estado { get; set; }
    public bool EstadoContrasenna { get; set; }
    public UsuarioRole Role { get; set; } = null!;
}
