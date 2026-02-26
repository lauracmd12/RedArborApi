# RedArbor Employee API

API REST para gestión de empleados — Prueba Técnica RedArbor  
**Stack:** .NET 8 · SQLite · CQRS · DDD · Clean Architecture · xUnit

---

## ¿Cómo correr el proyecto? (3 pasos)

```bash
# 1. Clonar el repositorio
git clone https://github.com/TU_USUARIO/redarbor-api.git
cd redarbor-api

# 2. Restaurar dependencias
dotnet restore

# 3. Correr la API
dotnet run --project src/RedArbor.API
```

Al arrancar por primera vez se crea automáticamente el archivo `redarbor.db`
con la tabla `Employees`. No necesitas instalar ninguna base de datos.

**Swagger UI:** abre `http://localhost:5000` en tu navegador.

---

## Correr los tests

```bash
dotnet test tests/RedArbor.UnitTests
```

---

## Endpoints

| Método | Ruta | Descripción | Respuesta |
|--------|------|-------------|-----------|
| `GET` | `/api/redarbor` | Todos los empleados | `200 OK` |
| `GET` | `/api/redarbor/{id}` | Empleado por ID | `200 OK` / `404` |
| `POST` | `/api/redarbor` | Crear empleado | `201 Created` |
| `PUT` | `/api/redarbor/{id}` | Actualizar empleado | `204 No Content` |
| `DELETE` | `/api/redarbor/{id}` | Eliminar empleado | `204 No Content` |

---

## Pasos de la prueba con curl

### 1. Insertar empleado
```bash
curl -i -X POST \
  -H "Content-Type: application/json" \
  -d '{
    "CompanyId": 1,
    "CreatedOn": "2000-01-01T00:00:00",
    "DeletedOn": "2000-01-01T00:00:00",
    "Email": "test1@test.test.tmp",
    "Fax": "000.000.000",
    "Name": "test1",
    "Lastlogin": "2000-01-01T00:00:00",
    "Password": "test",
    "PortalId": 1,
    "RoleId": 1,
    "StatusId": 1,
    "Telephone": "000.000.000",
    "UpdatedOn": "2000-01-01T00:00:00",
    "Username": "test1"
  }' \
  http://localhost:5000/api/redarbor
```

### 2. Ver todos los empleados
```bash
curl -s http://localhost:5000/api/redarbor | jq .
```

### 3. Ver empleado por ID
```bash
curl -s http://localhost:5000/api/redarbor/1 | jq .
```

### 4. Actualizar username a "test1updated"
```bash
curl -s -X PUT \
  -H "Content-Type: application/json" \
  -d '{
    "CompanyId": 1,
    "Email": "test1@test.test.tmp",
    "Password": "test",
    "PortalId": 1,
    "RoleId": 1,
    "StatusId": 1,
    "Username": "test1updated"
  }' \
  http://localhost:5000/api/redarbor/1
```

### 5. Verificar actualización
```bash
curl -s http://localhost:5000/api/redarbor | jq .
```

### 6. Eliminar empleado
```bash
curl -s -X DELETE http://localhost:5000/api/redarbor/1
```

### 7. Verificar que no existe
```bash
curl -s http://localhost:5000/api/redarbor | jq .
```

---

## Arquitectura

```
RedArborAPI/
├── src/
│   ├── RedArbor.API/              → Controllers, Middleware, Program.cs
│   ├── RedArbor.Application/      → Commands, Queries, Handlers, DTOs (CQRS)
│   ├── RedArbor.Domain/           → Entidad Employee (DDD)
│   └── RedArbor.Infrastructure/   → EF Core + Dapper + SQLite
└── tests/
    └── RedArbor.UnitTests/        → 12 pruebas unitarias (xUnit + Moq)
```

### Patrón CQRS aplicado

```
Escrituras (POST, PUT, DELETE)     Lecturas (GET)
───────────────────────────        ───────────────────────
Command → Handler                  Query → Handler
    ↓                                  ↓
Entity Framework Core              Dapper (SQL directo)
    ↓                                  ↓
INSERT / UPDATE / DELETE           SELECT → EmployeeDto
    ↓                                  ↓
redarbor.db                        redarbor.db
```

### Base de datos SQLite

El archivo `redarbor.db` se crea automáticamente en la carpeta del proyecto
cuando arranca la API por primera vez. Los datos persisten entre reinicios.

Para verlos visualmente se puede usar
[DB Browser for SQLite](https://sqlitebrowser.org/) (gratuito).

---

## Campos obligatorios

| Campo | Validación |
|-------|-----------|
| `CompanyId` | Entero mayor que 0 |
| `Email` | Formato email válido |
| `Password` | Mínimo 4 caracteres |
| `PortalId` | Entero mayor que 0 |
| `RoleId` | Entero mayor que 0 |
| `StatusId` | Entero mayor que 0 |
| `Username` | No puede estar vacío |

Si falta alguno → `400 Bad Request` con detalle del error.
