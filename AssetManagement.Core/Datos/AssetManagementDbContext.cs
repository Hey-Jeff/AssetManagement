using Microsoft.EntityFrameworkCore;
using AssetManagement.Core.Entidades;
namespace AssetManagement.Core.Datos;
public class AssetManagementDbContext(DbContextOptions<AssetManagementDbContext> options) : DbContext(options)
{
    public DbSet<Clase> Clases => Set<Clase>();
    public DbSet<UsuarioRole> Roles => Set<UsuarioRole>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Activo> Activos => Set<Activo>();
    public DbSet<PeriodoDepreciacion> PeriodosDepreciacion => Set<PeriodoDepreciacion>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Clase>(e =>
        {
            e.ToTable("CLASE", t => { t.HasCheckConstraint("CK_CLASE_VIDA", "[VIDA_UTIL] > 0"); });
            e.HasKey(x => x.IdClase);
            e.Property(x => x.IdClase).HasColumnName("ID_CLASE").ValueGeneratedNever();
            e.Property(x => x.DescripcionClase).HasColumnName("DESCRIPCION_CLASE").IsRequired().HasMaxLength(150);
            e.Property(x => x.VidaUtil).HasColumnName("VIDA_UTIL");
            e.HasData(
                new Clase { IdClase = 1, DescripcionClase = "Vehículos", VidaUtil = 10 },
                new Clase { IdClase = 2, DescripcionClase = "Edificio", VidaUtil = 25 },
                new Clase { IdClase = 3, DescripcionClase = "Maquinaria y Equipo", VidaUtil = 5 },
                new Clase { IdClase = 4, DescripcionClase = "Computadoras", VidaUtil = 3 },
                new Clase { IdClase = 5, DescripcionClase = "Servidores", VidaUtil = 5 },
                new Clase { IdClase = 6, DescripcionClase = "Licencias", VidaUtil = 8 },
                new Clase { IdClase = 10, DescripcionClase = "Software", VidaUtil = 5 },
                new Clase { IdClase = 11, DescripcionClase = "Maquinaria Pesada", VidaUtil = 10 });
        });
        b.Entity<UsuarioRole>(e =>
        {
            e.ToTable("USUARIO_ROLE");
            e.HasKey(x => x.IdRole);
            e.Property(x => x.IdRole).HasColumnName("ID_ROLE").ValueGeneratedNever();
            e.Property(x => x.NombreRole).HasColumnName("NOMBRE_ROLE").IsRequired().HasMaxLength(150);
            e.Property(x => x.DescripcionPermisos).HasColumnName("DESCRIPCION_PERMISOS").IsRequired().HasMaxLength(300);
            e.HasData(
                new UsuarioRole { IdRole = 1, NombreRole = "ADMIN", DescripcionPermisos = "Administración de usuarios y permisos." },
                new UsuarioRole { IdRole = 2, NombreRole = "CONTADOR", DescripcionPermisos = "Gestión contable y depreciación de activos por clase." },
                new UsuarioRole { IdRole = 3, NombreRole = "TAGGER", DescripcionPermisos = "Registro de activos y de su información básica." });
        });
        b.Entity<Usuario>(e =>
        {
            e.ToTable("USUARIO");
            e.HasKey(x => x.IdUsuario);
            e.Property(x => x.IdUsuario).HasColumnName("ID_USUARIO");
            e.Property(x => x.Nombre).HasColumnName("NOMBRE").IsRequired().HasMaxLength(150);
            e.Property(x => x.Correo).HasColumnName("CORREO").IsRequired().HasMaxLength(254);
            e.Property(x => x.Contrasenna).HasColumnName("CONTRASENNA").IsRequired().HasMaxLength(512);
            e.Property(x => x.IdRole).HasColumnName("ID_ROLE");
            e.Property(x => x.Estado).HasColumnName("ESTADO");
            e.Property(x => x.EstadoContrasenna).HasColumnName("ESTADO_CONTRASENNA");
            e.HasIndex(x => x.Correo).IsUnique();
            e.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.IdRole).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<Estado>(e =>
        {
            e.ToTable("ESTADO");
            e.HasKey(x => x.IdEstado);
            e.Property(x => x.IdEstado).HasColumnName("ID_ESTADO").ValueGeneratedNever();
            e.Property(x => x.DescripcionEstado).HasColumnName("DESCRIPCION_ESTADO").IsRequired().HasMaxLength(150);
            e.HasData(
                new Estado { IdEstado = 1, DescripcionEstado = "Activo en Bodega" },
                new Estado { IdEstado = 2, DescripcionEstado = "Activo en Construcción" },
                new Estado { IdEstado = 3, DescripcionEstado = "Activo en Uso" },
                new Estado { IdEstado = 4, DescripcionEstado = "Activo Deteriorado" },
                new Estado { IdEstado = 5, DescripcionEstado = "Activo Donado" });
        });
        b.Entity<Activo>(e =>
        {
            e.ToTable("ACTIVO", t => { t.HasCheckConstraint("CK_ACTIVO_VALOR", "[VALOR_ADQUISICION] >= 0"); t.HasCheckConstraint("CK_ACTIVO_PERIODOS", "[PERIODOS_DEPRECIADOS] >= 0"); });
            e.HasKey(x => x.IdActivo);
            e.Property(x => x.IdActivo).HasColumnName("ID_ACTIVO");
            e.Property(x => x.IdClase).HasColumnName("ID_CLASE");
            e.Property(x => x.IdUbicacion).HasColumnName("ID_UBICACION");
            e.Property(x => x.IdDuenno).HasColumnName("ID_DUENNO");
            e.Property(x => x.IdEstado).HasColumnName("ID_ESTADO");
            e.Property(x => x.DescripcionActivo).HasColumnName("DESCRIPCION_ACTIVO").IsRequired().HasMaxLength(500);
            e.Property(x => x.ValorAdquisicion).HasColumnName("VALOR_ADQUISICION").HasPrecision(18, 2);
            e.Property(x => x.FechaAdquisicion).HasColumnName("FECHA_ADQUISICION").HasColumnType("date");
            e.Property(x => x.PeriodosDepreciados).HasColumnName("PERIODOS_DEPRECIADOS").HasDefaultValue(0);
            e.HasOne(x => x.Clase).WithMany().HasForeignKey(x => x.IdClase).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Duenno).WithMany().HasForeignKey(x => x.IdDuenno).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.IdEstado).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<PeriodoDepreciacion>(e =>
        {
            e.ToTable("PERIODO_DEPRECIACION", t => { t.HasCheckConstraint("CK_PERIODO_ANIO", "[ANIO] BETWEEN 1 AND 9999"); });
            e.HasKey(x => new { x.IdActivo, x.Anio });
            e.Property(x => x.IdActivo).HasColumnName("ID_ACTIVO");
            e.Property(x => x.Anio).HasColumnName("ANIO");
            e.HasOne(x => x.Activo).WithMany().HasForeignKey(x => x.IdActivo).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
