# Requisitos, configuración y operación

## Requisitos de ejecución

- Windows, Linux o macOS con .NET SDK 10.0 instalado.
- Acceso de red HTTPS al endpoint SOAP de Osinergmin configurado.
- Credenciales y códigos operativos autorizados para las transacciones requeridas.
- Certificados TLS válidos para el servicio externo y, en HTTPS local, para el perfil de desarrollo.

No se requiere base de datos ni servicio de almacenamiento para la funcionalidad actual.

## Configuración

La aplicación carga `appsettings.json`, el archivo del ambiente y variables de entorno de ASP.NET Core. Valores importantes:

| Clave | Requerido | Uso |
| --- | --- | --- |
| `OsinergminSettings:Domain` | Sí | URL base del SOAP. Sin ella, el cliente nombrado no puede inicializarse. |
| `SwaggerAuth:Username` | Si Swagger está habilitado | Usuario para proteger `/swagger`. |
| `SwaggerAuth:Password` | Si Swagger está habilitado | Contraseña para proteger `/swagger`; suministrarla como secreto del ambiente. |
| `EnableSwaggerInProd` | No | Permite publicar Swagger fuera de Development cuando vale `true`. |
| `ASPNETCORE_ENVIRONMENT` | No | Selecciona el archivo de configuración del ambiente; los perfiles locales usan `Development`. |

Para configurar el dominio mediante PowerShell:

```powershell
$env:OsinergminSettings__Domain = "https://<host-osinergmin>"
```

Use el almacén de secretos del entorno de despliegue para credenciales de Swagger y otros secretos; no los agregue a archivos versionados. Las credenciales del usuario Osinergmin se envían en el cuerpo de cada operación de negocio.

## Restaurar y ejecutar

Desde la raíz del repositorio:

```powershell
dotnet restore Energigas.Api.Osinergmin.slnx
dotnet run --project Energigas.Api.Osinergmin/Energigas.Api.Osinergmin.csproj
```

Los perfiles locales se definen en `Energigas.Api.Osinergmin/Properties/launchSettings.json`: HTTP en el puerto 5078 y HTTPS en 7193. Compruebe la disponibilidad con `GET /api/health`. En Development, Swagger se publica en `/swagger`; su middleware solicita autenticación Basic si la configuración tiene credenciales válidas.

## Operación y despliegue

1. Defina `ASPNETCORE_ENVIRONMENT` y el dominio SOAP para el ambiente.
2. Configure credenciales de Swagger mediante secretos si se habilita esa interfaz. Revise `EnableSwaggerInProd` antes de exponerla en producción.
3. Despliegue detrás de HTTPS y permita salida de red al host Osinergmin.
4. Monitoree respuestas HTTP y logs de la API; `GET /api/health` solo indica que la API está respondiendo, no que el SOAP esté disponible.
5. Use `/swagger` para inspeccionar los contratos solo en ambientes en los que esté autorizado.

## Límites observados en el código

- La validación de JWT está comentada en `Program.cs`; no considerar la API protegida por JWT hasta habilitar y configurar esa integración.
- El middleware global asigna HTTP 503 a excepciones Osinergmin y HTTP 500 a errores no controlados. Un error de conexión HTTP externo también puede terminar como error no controlado.
- La sonda de salud no ejecuta una llamada de verificación al servicio SOAP.
- No hay migraciones, esquema ni tareas de base de datos asociados a la solución actual.
