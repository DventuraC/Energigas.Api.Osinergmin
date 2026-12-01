# Energigas API Osinergmin

API REST desarrollada en ASP.NET Core que permite generar y consultar órdenes de pedido y registrar la atención de órdenes en Osinergmin. La API recibe solicitudes JSON, las transforma en mensajes SOAP y devuelve respuestas JSON.

## Requisitos

- .NET SDK 10.0.
- Acceso de red al servicio SOAP de Osinergmin del ambiente que se utilizará.
- Credenciales válidas de usuario Osinergmin para las operaciones de negocio.
- Configuración de `OsinergminSettings:Domain` antes de iniciar la aplicación.

El proyecto no contiene persistencia ni requiere una base de datos para las funciones implementadas.

## Ejecutar localmente

Desde la raíz del repositorio:

```powershell
dotnet restore Energigas.Api.Osinergmin.slnx
dotnet run --project Energigas.Api.Osinergmin/Energigas.Api.Osinergmin.csproj
```

El perfil de desarrollo define `http://localhost:5078` y `https://localhost:7193`. La documentación Swagger se publica en `/swagger` cuando está habilitada.

## Funcionalidades disponibles

- `POST /api/scop/create`: genera una orden de pedido simple.
- `POST /api/wholesaledistribution/order-by-code`: consulta una orden usando su código de autorización SCOP.
- `POST /api/wholesaledistribution/order-attention`: registra la atención/venta de una orden.
- `GET /api/health`: comprueba que la API responde.

Las rutas se generan en minúsculas. Las tres operaciones de negocio requieren credenciales Osinergmin en el cuerpo JSON. La autenticación JWT está preparada parcialmente en el código, pero su configuración y middleware están comentados; por tanto, actualmente estas rutas no exigen JWT.

## Configuración

Configure el dominio SOAP mediante `OsinergminSettings:Domain` (por ejemplo, la variable de entorno `OsinergminSettings__Domain`). Para Swagger protegido, configure `SwaggerAuth:Username` y `SwaggerAuth:Password` con secretos del entorno y habilite Swagger según la política de despliegue. No use credenciales de desarrollo en producción.

## Documentación del proyecto

La documentación complementaria se mantiene separada de este README:

- [Arquitectura](docs/arquitectura.md)
- [Funcionalidad y API](docs/funcionalidad.md)
- [Requisitos, configuración y operación](docs/requisitos-y-operacion.md)
- [Datos de prueba (solo desarrollo)](docs/datos-prueba-desarrollo.md)
