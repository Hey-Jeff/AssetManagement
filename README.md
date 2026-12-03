# Asset Management — Persona 1

Solución .NET 8, SQL Server y EF Core 8. Tres proyectos: Core (entidades y contexto), API (conexión y arranque), Web (MVC y prueba HTTP). No incluye login, gestión de usuarios, registro/depreciación ni Dashboard.

## Instalación en Windows
1. Instalar SDK .NET 8, SQL Server LocalDB (o SQL Server Express/Developer) y opcionalmente SSMS.
2. Abrir PowerShell en esta carpeta. `dotnet --list-sdks`.
3. Por defecto se usa LocalDB con autenticación Windows. Para otra instancia, configurar `$env:ConnectionStrings__Principal` con la cadena correspondiente antes de ejecutar los comandos. No versionar credenciales.
4. Ejecutar `powershell -ExecutionPolicy Bypass -File .\Configurar.ps1` (genera la migración inicial si falta y la aplica). Conservar y subir a Git los archivos Migrations generados.
5. Crear administrador desde la misma terminal:

```powershell
$env:Admin__Correo = 'admin@example.com'
$secret = Read-Host 'Contraseña inicial (mínimo 12 caracteres)' -AsSecureString
$env:Admin__Contrasenna = [System.Net.NetworkCredential]::new('', $secret).Password
try { dotnet run --project AssetManagement.API -- --seed-admin } finally { Remove-Item Env:Admin__Contrasenna -ErrorAction SilentlyContinue; Remove-Item Env:Admin__Correo -ErrorAction SilentlyContinue }
```

No hay contraseña predeterminada. El hash usa ASP.NET Core PasswordHasher<Usuario>. Persona 2 debe verificar con VerifyHashedPassword y acordar que EstadoContrasenna=true indica contraseña habilitada. Estado=true indica cuenta activa. El inicializador no modifica una cuenta existente.

## Ejecución
En dos terminales: `dotnet run --project AssetManagement.API` y `dotnet run --project AssetManagement.Web`. Si se usa conexión personalizada, repetir la variable de entorno en la terminal de API.
API: http://localhost:5101/health y http://localhost:5101/swagger. Web: http://localhost:5102. Health solo comprueba HTTP, no la base de datos. SQL Server se valida con la migración y el script SQL de verificación.

## Decisiones de integración
- Se respetan las cinco tablas y catálogos de la guía, incluidos IDs 10 y 11 de CLASE.
- ID_UBICACION nullable y sin FK hasta confirmación del profesor.
- Tabla adicional PERIODO_DEPRECIACION con PK compuesta ID_ACTIVO, ANIO para impedir repetir un período anual. Persona 3 debe insertar período y actualizar PERIODOS_DEPRECIADOS dentro de una transacción, gestionar concurrencia y aplicar límites por vida útil y valor. No se implementa el módulo de depreciación.
- Persona 4 debe calcular valor neto a partir de valor de adquisición, vida útil y períodos, sin columna redundante, y acordar qué estados son disponibles.
- Persona 2 debe normalizar correos, no exponer hashes en DTOs y proteger endpoints/operaciones por rol. La API inicial solo expone health; no contiene endpoints de datos públicos.
- Web consume API por HTTP desde servidor; no necesita CORS para este diseño. HTTP es para desarrollo local; producción requiere HTTPS.
- Importes decimal(18,2); fechas SQL date; claves foráneas restrictivas. IDs de catálogos fijos; IDs de usuarios y activos generados por SQL Server.

## Verificación
Ejecutar `dotnet build`, `dotnet ef migrations list --project AssetManagement.Core --startup-project AssetManagement.API`, y `SQL/Verificar.sql` en SSMS. Esperar 8 clases, 3 roles, 5 estados y al menos un ADMIN activo tras crearlo. Revisar las claves foráneas y la PK compuesta.

## Estado de entrega
Código generado, no compilado ni ejecutado en el entorno de creación (SDK y SQL Server no disponibles). La migración EF se genera localmente mediante Configurar.ps1; no se afirma que ya esté aplicada. No se crearon commits reales.
