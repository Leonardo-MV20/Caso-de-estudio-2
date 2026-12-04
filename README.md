## Instalación
1. Abrir Pedidos.sln. Establecer Pedidos.Web como proyecto de inicio. Restaurar NuGet en toda la solución. Compilar.
2. La conexión PedidosConnection está en Web.config y App.config, sin credenciales. Usa `(localdb)\MSSQLLocalDB`, catálogo PedidosGrupo2Db, autenticación integrada. Si se usa SQL Express, cambiar el servidor en ambos archivos. Se recomienda base nueva porque las órdenes antiguas no tienen dueño ni dirección; no borrar una base existente.
3. En Visual Studio, Tools > NuGet Package Manager > Package Manager Console, seleccionar Pedidos.Infrastructure. Ejecutar los siguientes comandos. **La migración nueva debe generarse localmente con EF6; no se ha generado ni ejecutado en este entorno.** La migración original CrearOrdenes se conserva. En una base nueva, aplicar primero CrearOrdenes antes de generar la siguiente migración; si la base ya tiene una migración posterior, no retrocederla. Si existen datos previos, planificar y verificar un backfill real de propietarios/direcciones antes de aplicar cambios obligatorios.

```powershell
Update-Database -TargetMigration CrearOrdenes -ProjectName Pedidos.Infrastructure -StartUpProjectName Pedidos.Web -ConfigurationTypeName Pedidos.Infrastructure.Migrations.Configuration
Add-Migration AgregarIdentityYPropietarioOrden -ProjectName Pedidos.Infrastructure -StartUpProjectName Pedidos.Web -ConfigurationTypeName Pedidos.Infrastructure.Migrations.Configuration
```

4. Revisar la migración generada: tablas AspNet*, DetallesOrden, columnas ApplicationUserId, Direccion y RowVersion; FK de orden a usuario y de detalle a orden; índice de propietario. El Seed crea un índice único filtrado de rastreo cuando exista. El equipo debe conservar los tres archivos de migración generados por EF6 en su entrega.
5. Definir correos y contraseñas de demostración en el proceso de Visual Studio, sin escribirlas en archivos ni enviarlas al repositorio. En Package Manager Console:

```powershell
$env:PEDIDOS_ADMIN_EMAIL = Read-Host 'Correo administrador de demostración'
$env:PEDIDOS_OPERADOR_EMAIL = Read-Host 'Correo operador de demostración'
$env:PEDIDOS_ADMIN_PASSWORD = [System.Net.NetworkCredential]::new('', (Read-Host 'Contraseña administrador' -AsSecureString)).Password
$env:PEDIDOS_OPERADOR_PASSWORD = [System.Net.NetworkCredential]::new('', (Read-Host 'Contraseña operador' -AsSecureString)).Password
Update-Database -ProjectName Pedidos.Infrastructure -StartUpProjectName Pedidos.Web -ConfigurationTypeName Pedidos.Infrastructure.Migrations.Configuration -Verbose
Remove-Item Env:PEDIDOS_ADMIN_PASSWORD,Env:PEDIDOS_OPERADOR_PASSWORD
```

6. Ejecutar con HTTPS IIS Express (https://localhost:44324/).
7. Abrir App_Data/Logs para auditoría. No incluir archivos de log reales ni credenciales en el ZIP.
