using AssetManagement.Core.Datos;
using AssetManagement.Core.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
public static class DbInitializer
{
    public static async Task CrearAdministradorAsync(IServiceProvider services, IConfiguration config)
    {
        var db = services.GetRequiredService<AssetManagementDbContext>();
        var correo = config["Admin:Correo"]?.Trim().ToLowerInvariant();
        var clave = config["Admin:Contrasenna"];
        if (string.IsNullOrWhiteSpace(correo) || !MailAddress.TryCreate(correo, out var mail) || mail.Address != correo || correo.Length > 254)
            throw new InvalidOperationException("Configure Admin:Correo válido.");
        if (string.IsNullOrWhiteSpace(clave) || clave.Length < 12)
            throw new InvalidOperationException("Configure Admin:Contrasenna de al menos 12 caracteres.");
        var existente = await db.Usuarios.SingleOrDefaultAsync(x => x.Correo == correo);
        if (existente != null) {
            if (existente.IdRole != 1 || !existente.Estado) throw new InvalidOperationException("La cuenta existente no es un administrador activo.");
            Console.WriteLine("Administrador existente; no se modificó."); return;
        }
        var usuario = new Usuario { Nombre = "Administrador", Correo = correo, IdRole = 1, Estado = true, EstadoContrasenna = true };
        usuario.Contrasenna = services.GetRequiredService<IPasswordHasher<Usuario>>().HashPassword(usuario, clave);
        db.Usuarios.Add(usuario); await db.SaveChangesAsync();
        Console.WriteLine("Administrador inicial creado.");
    }
}
