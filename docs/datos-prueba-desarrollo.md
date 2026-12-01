# Datos de prueba para desarrollo

> **Solo para el ambiente de desarrollo.** Estas cuentas y configuraciones son datos de prueba. No utilizarlas ni copiarlas a producción.

Esta guía agrupa los datos por el tipo de prueba para facilitar su selección. Los valores se transcriben de la información proporcionada.

## 1. Usuarios por terminal

Para una prueba asociada a una terminal, seleccione el código y el usuario correspondiente al rol con que se realizará la operación.

| Terminal | Código | Tipo de usuario | Usuario | Contraseña |
| --- | ---: | --- | ---: | ---: |
| Pampilla | `23` | Planta | `1401700` | `87654321` |
| Pampilla | `23` | Mayorista | `18340000` | `87654321` |
| Cusco | `03` | Planta | `1400500` | `87654321` |
| Cusco | `03` | Mayorista | `15851400` | `87654321` |
| Monte Azul | `107` | Planta | `15693800` | `87654321` |
| Monte Azul | `107` | Mayorista | `15950300` | `87654321` |
| Callao | `26` | Planta | `1399600` | `87654321` |
| Callao | `26` | Mayorista | `14049100` | `87654321` |

## 2. Datos de placas y DGH

Use estos registros cuando la prueba necesite asociar una placa con su DGH y capacidad.

| DGH | Placa | Capacidad | Usuario indicado | Contraseña indicada |
| --- | --- | ---: | ---: | ---: |
| `133312-060-080425` | `ADE-976` | `11000` | `13331200` | `87654321` |
| `118301-060-300626` | `M3C-980` | `9200` | `11830100` | `87654321` |

La información original no indica la unidad de medida de la capacidad ni el rol o la relación del usuario de esta tabla con las terminales. Se conservan los nombres y valores recibidos; confirmar esos datos con el responsable del ambiente si la prueba depende de ellos.

## 3. Usuario cliente

La configuración recibida también incluye estas credenciales de cliente:

| Usuario | Contraseña |
| ---: | ---: |
| `0951700` | `87654321` |

No se especificó una terminal o placa asociada a este usuario.

## Preparación de una prueba

1. Confirme que la ejecución apunta al ambiente de desarrollo.
2. Identifique si la prueba requiere un usuario de planta, mayorista o cliente y tome las credenciales de la sección correspondiente.
3. Si se requiere transporte, seleccione una placa y su registro DGH de la tabla anterior.
4. No asuma unidades de capacidad ni asociaciones que no estén indicadas en esta guía; confirme esos datos con el responsable del ambiente.
