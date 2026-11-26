# Laboratorio 14A Code First

API REST con ASP.NET Core, Entity Framework Core y SQLite. El modelo C# crea las tablas Customers, Products, Invoices y Details con las claves del diagrama al iniciar la aplicación.

## Ejecutar

Abre la solución en Visual Studio 2022, selecciona el perfil `http` y presiona F5. También puedes ejecutar `dotnet run --launch-profile http` con el SDK de .NET 9. La API escucha en `http://localhost:5257` y genera la base `laboratorio14a.db` en el directorio de trabajo.

Abre `Laboratorio14A.http` en Visual Studio y ejecuta las solicitudes en orden sobre una base nueva. Si la base ya contiene datos, sustituye los IDs de ejemplo por los que devuelvan las inserciones.

## Operaciones

Busca por texto con los siguientes endpoints. Admiten coincidencias parciales e ignoran mayúsculas y tildes, conservando la distinción entre `n` y `ñ`.

- `GET /api/invoices?q=ana%20perez` busca por nombre, apellido, documento o número de factura. Devuelve el número y el cliente de cada coincidencia.
- `GET /api/customers?q=perez` busca por nombre, apellido o documento. El documento permite distinguir clientes con el mismo nombre.
- `GET /api/products?q=cuaderno` busca por nombre y devuelve también el precio.
- `GET /api/invoices/1/details` usa el ID devuelto por la búsqueda y muestra los nombres de los productos de esa factura.

| Método | Ruta | Cuerpo JSON |
| --- | --- | --- |
| POST | /api/products | name, price |
| DELETE | /api/products | id |
| POST | /api/customers | firstName, lastName, documentNumber |
| DELETE | /api/customers | id |
| POST | /api/invoices | idCustomer, date, invoiceNumber, total |
| PATCH | /api/customers/document | id, documentNumber, email |
| PATCH | /api/products/price | id, precio, lastName (opcional) |
| POST | /api/invoices/batch | idCliente, invoices (lista con date, invoiceNumber y total) |
| DELETE | /api/products/batch | lista de objetos con id |
| POST | /api/invoices/details | idInvoice, details (lista con idProduct, amount, price y subTotal) |

La solicitud de precio admite `lastName` porque figura en el Word. La operación modifica el precio y el modelo `Product` solo tiene nombre y precio, además de su identificador. `Email` se añadió a `Customer` para poder guardarlo al actualizar el documento. Los importes se representan con `decimal` para conservar su precisión.

Las operaciones por lotes guardan todos sus cambios en una sola llamada a `SaveChangesAsync`. Si falta un registro relacionado, la API devuelve 404. Si se intenta borrar un cliente con facturas o un producto referenciado por un detalle, devuelve 409.
