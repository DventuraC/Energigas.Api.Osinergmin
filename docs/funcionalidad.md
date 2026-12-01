# Funcionalidad y API

La API proporciona una fachada REST para tres operaciones de órdenes Osinergmin y un endpoint de estado. Los ejemplos usan nombres de propiedades JSON en camelCase, como los serializa ASP.NET Core por defecto.

## Estado del servicio

### `GET /api/health`

No requiere cuerpo. Devuelve estado, versión declarada por el controlador y marca de tiempo UTC. Es una comprobación de que el proceso HTTP responde; no verifica por sí sola la conectividad SOAP.

## Generar una orden simple

### `POST /api/scop/create`

Recibe credenciales y datos de orden. Cada detalle identifica el producto y la cantidad solicitada.

```json
{
  "userLogin": "<usuario-osinergmin>",
  "userPassword": "<clave-osinergmin>",
  "typeTransaction": "<tipo-transaccion>",
  "codeWhosaleEquivalent": "<codigo-mayorista>",
  "codePlantEquivalent": "<codigo-planta>",
  "transportPlate": "ABC123",
  "deliveryDate": "2026-12-01T10:00:00Z",
  "tail": "<cola-opcional>",
  "details": [
    {
      "productCode": "<codigo-producto>",
      "requestedQuantity": 100
    }
  ]
}
```

La respuesta contiene código de autorización y fecha/hora de registro si Osinergmin acepta la operación.

## Consultar orden por código

### `POST /api/wholesaledistribution/order-by-code`

```json
{
  "userLogin": "<usuario-osinergmin>",
  "userPassword": "<clave-osinergmin>",
  "codeWhosaleEquivalent": "<codigo-mayorista>",
  "codePlantEquivalent": "<codigo-planta>",
  "scop": "<codigo-autorizacion>"
}
```

Devuelve los datos de la orden y sus detalles, incluyendo cantidades solicitadas, despachadas y vendidas cuando estén presentes en la respuesta externa.

## Registrar atención de orden

### `POST /api/wholesaledistribution/order-attention`

```json
{
  "userLogin": "<usuario-osinergmin>",
  "userPassword": "<clave-osinergmin>",
  "codeWhosaleEquivalent": "<codigo-mayorista>",
  "codePlantEquivalent": "<codigo-planta>",
  "scop": "<codigo-autorizacion>",
  "numberInvoice": "<numero-factura>",
  "dateInvoice": "<fecha-factura>",
  "details": [
    {
      "codeDetail": "<detalle-pedido>",
      "codeProduct": "<codigo-producto>",
      "amountSoul": 100,
      "plate": "ABC123",
      "status": "<estado>"
    }
  ]
}
```

La respuesta incluye código de autorización, resultado, código de error y descripción del estado cuando los devuelve el servicio.

## Formato general de respuesta y errores

Las operaciones de negocio devuelven el sobre `ApiResponse<T>` con `success`, `statusCode`, `message`, `data` y `timestamp`. En error puede aparecer `errors`. Los fallos de validación del modelo retornan HTTP 400; los errores de negocio SOAP se transforman en HTTP 503 y los errores inesperados en HTTP 500.

Los ejemplos son plantillas: sustituya los valores entre `<...>` por datos válidos del ambiente Osinergmin. La API envía credenciales al servicio SOAP, por lo que los consumidores deben transmitirlas mediante HTTPS y protegerlas como secretos.
