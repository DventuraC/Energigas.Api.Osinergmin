# Arquitectura

## Resumen

La solución usa una separación por proyectos y responsabilidades. El flujo de una operación es:

```text
Cliente HTTP
  -> API (controlador y middleware)
  -> Application (servicio de caso de uso e interfaces)
  -> Infrastructure (cliente SOAP de Osinergmin)
  -> Servicio SOAP de Osinergmin
```

La respuesta SOAP se interpreta y transforma en DTOs de respuesta; el controlador la expone como JSON.

## Proyectos

| Proyecto | Responsabilidad |
| --- | --- |
| `Energigas.Api.Osinergmin` | Aplicación ASP.NET Core, rutas REST, configuración del pipeline, Swagger y middleware HTTP. |
| `Application` | Servicio de órdenes, DTOs REST e interfaces que desacoplan la lógica de aplicación del transporte SOAP. |
| `Infrastructure` | Cliente HTTP SOAP, construcción de sobres XML, análisis de respuestas y configuración del endpoint externo. |
| `Shared` | Respuesta HTTP común, errores de Osinergmin y utilidades compartidas. |
| `Domain` | Proyecto de dominio incluido en la solución; actualmente no contiene tipos de dominio utilizados por los casos implementados. |

## Componentes principales

- `ScopController` expone la creación de órdenes simples.
- `WholesaleDistributionController` expone consulta y atención de órdenes.
- `PurchaseOrderService` implementa los casos de aplicación y delega en `ISoapOsinergminClient`.
- `SoapOsinergminClient` llama a los servicios SOAP y mapea los DTOs de negocio a las solicitudes SOAP.
- `XmBuilder` genera los fragmentos XML y `SoapResponseParser` extrae datos de las respuestas.
- `GlobalExceptionMiddleware` convierte excepciones en respuestas JSON comunes.
- `SwaggerBasicAuthMiddleware` limita el acceso a la interfaz y recursos Swagger cuando Swagger está habilitado.

## Dependencias e infraestructura

La inyección de dependencias registra `IPurchaseOrderService` y `ISoapOsinergminClient`. El cliente nombrado `OsinergminConfig` utiliza `OsinergminSettings:Domain` como dirección base y envía solicitudes HTTP POST con contenido `application/soap+xml`.

No hay repositorios, almacenamiento ni acceso a una base de datos en los flujos actuales. La integración depende de la disponibilidad, configuración y credenciales del servicio externo Osinergmin.

## Errores y respuestas

Las respuestas de éxito de las operaciones de negocio se envuelven en `ApiResponse<T>` (`success`, `statusCode`, `message`, `data`, `timestamp`). Los errores de validación generan HTTP 400. Las excepciones procesadas por el middleware generan una respuesta JSON; los errores de Osinergmin se exponen actualmente con HTTP 503 y su código en `errors`. Los errores no controlados generan HTTP 500.

La configuración de autenticación JWT del proyecto está comentada en `Program.cs`; los endpoints de negocio no tienen actualmente una política JWT activa.
