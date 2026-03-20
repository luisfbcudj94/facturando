# Facturando (Angular + .NET)

Plataforma base para facturación electrónica en Colombia con arquitectura de **API intermediaria**:

- **Frontend**: Angular (`frontend/facturando-web`)
- **Backend**: .NET 8 Clean Architecture (`backend/Facturando.sln`)

## Qué hace este proyecto

- Captura datos simples de factura desde UI Angular.
- Envía la factura al backend intermediario.
- El backend transforma datos, genera XML + ZIP base64 y llama a DIAN mediante adaptador.
- Consulta estado de la factura por `trackId`.
- Incluye modo **Mock** para desarrollo local sin bloquearte por credenciales DIAN.

## Investigación DIAN (resumen práctico)

Se validó que DIAN maneja ambientes separados:

- **Habilitación (pruebas)**: https://catalogo-vpfe-hab.dian.gov.co/
- **Producción**: https://catalogo-vpfe.dian.gov.co/

Servicio SOAP confirmado:

- **Habilitación WSDL**: https://vpfe-hab.dian.gov.co/WcfDianCustomerServices.svc?wsdl
- **Producción WSDL**: https://vpfe.dian.gov.co/WcfDianCustomerServices.svc?wsdl

Operaciones detectadas en WSDL:

`SendBillSync`, `SendBillAsync`, `SendTestSetAsync`, `GetStatus`, `GetStatusZip`, `GetXmlByDocumentKey`, `GetNumberingRange`, `SendEventUpdateStatus`, entre otras.

> Nota clave: para envío real DIAN exige cumplimiento del anexo técnico (UBL + firma digital XAdES y flujo de habilitación/registro). Este proyecto deja el **intermediario listo** y la arquitectura preparada para incorporar firma/validaciones completas.

## Arquitectura backend

- `Facturando.Api`: Controllers, configuración y exposición HTTP.
- `Facturando.Application`: contratos y casos de uso (`IInvoiceService`).
- `Facturando.Domain`: modelos de negocio de factura.
- `Facturando.Infrastructure`: adaptadores DIAN:
  - `MockDianGateway` (local)
  - `SoapDianGateway` (Habilitación/Producción)

Configuración DIAN en `backend/Facturando.Api/appsettings.json`:

```json
"Dian": {
  "Mode": "Mock",
  "HabilitacionServiceUrl": "https://vpfe-hab.dian.gov.co/WcfDianCustomerServices.svc",
  "ProduccionServiceUrl": "https://vpfe.dian.gov.co/WcfDianCustomerServices.svc",
  "MockLatencyMs": 300
}
```

Valores para `Mode`: `Mock`, `Habilitacion`, `Produccion`.

## Cómo ejecutar

### 1) Backend

```powershell
cd backend
# Opcional: si tienes un NuGet corporativo que falle por credenciales, ya existe NuGet.config local
# dotnet restore Facturando.sln

dotnet run --project .\Facturando.Api\Facturando.Api.csproj --urls http://localhost:5171
```

API health:

- `GET http://localhost:5171/api/health`

### 2) Frontend

```powershell
cd frontend/facturando-web
npm install
npm start
```

UI:

- `http://localhost:4200`

### 3) Arranque rápido (Windows)

Desde la raíz del repo:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\start-all.ps1
```

También puedes abrirlos por separado:

- `scripts\start-backend.cmd`
- `scripts\start-frontend.cmd`

## Endpoints principales

- `POST /api/invoices/issue`
- `GET /api/invoices/status/{trackId}`

### Ejemplo `POST /api/invoices/issue`

```json
{
  "prefix": "SETP",
  "number": "1001",
  "issuedAt": null,
  "seller": {
    "documentType": "31",
    "documentNumber": "900999888",
    "name": "Mi Empresa SAS",
    "email": "facturacion@miempresa.com",
    "address": "Cra 10 # 20-30",
    "city": "Bogota",
    "countryCode": "CO"
  },
  "buyer": {
    "documentType": "13",
    "documentNumber": "10203040",
    "name": "Cliente Demo",
    "email": "cliente@correo.com",
    "address": "Calle 123 # 45-67",
    "city": "Medellin",
    "countryCode": "CO"
  },
  "items": [
    {
      "code": "ITEM-001",
      "description": "Servicio profesional",
      "quantity": 1,
      "unitPrice": 100000,
      "taxPercent": 19
    }
  ],
  "currency": "COP",
  "signedZipBase64": "",
  "testSetId": "",
  "clientReference": "cliente-demo-001"
}
```

## Próximos pasos recomendados

1. Implementar generador UBL 2.1 completo conforme anexo DIAN.
2. Integrar firma XAdES-BES con certificado del facturador.
3. Agregar autenticación multi-tenant (JWT) para tus clientes.
4. Persistir trazabilidad (SQL) de envíos, estados y respuestas DIAN.
5. Implementar cola/reintentos para robustez operativa.
