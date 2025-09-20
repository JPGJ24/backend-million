# Autor - Juan Pablo Gallego

# Property API - Backend - Million

API REST para gestión de propiedades inmobiliarias desarrollada con .NET 8, MongoDB y arquitectura limpia.

## 🚀 Características

- **Arquitectura Limpia**: Separación clara entre capas (Domain, Application, Infrastructure, API)
- **Base de Datos**: MongoDB para almacenamiento de datos
- **Validaciones**: FluentValidation para validación de datos
- **Mapeo**: AutoMapper para conversión de objetos
- **Documentación**: Swagger/OpenAPI integrado
- **CORS**: Configurado para frontend React/Next.js
- **Error Handling**: Global middleware for exception handling
- **Pruebas**: Pruebas unitarias con xUnit, Moq y FluentAssertions

## 📋 Requisitos

- .NET 8 SDK
- MongoDB (local o en la nube)
- Visual Studio 2022 o VS Code

## 🛠️ Instalación y Configuración

### 1. Clonar el repositorio

```bash
git clone <repository-url>
cd backend-million-tect
```

### 2. Restaurar paquetes NuGet

```bash
dotnet restore
```

### 3. Configurar MongoDB

#### Opción A: MongoDB Local

1. Instalar MongoDB localmente
2. Iniciar el servicio de MongoDB
3. La configuración por defecto ya está lista en `appsettings.json`

````

### 4. Ejecutar la aplicación

```bash
dotnet run --project PropertyAPI.API
````

La API estará disponible en:

- **API**: https://localhost:5254
- **Swagger UI**: https://localhost:5254 (root)

## 📚 Endpoints de la API

### Properties (`/api/properties`)

| Método | Endpoint                          | Descripción                              |
| ------ | --------------------------------- | ---------------------------------------- |
| GET    | `/api/properties`                 | Obtener todas las propiedades            |
| GET    | `/api/properties/{id}`            | Obtener propiedad por ID                 |
| GET    | `/api/properties/owner/{ownerId}` | Obtener propiedades por propietario      |
| GET    | `/api/properties/search`          | Buscar propiedades con filtros           |
| GET    | `/api/properties/{id}/traces`     | Obtener trazas de venta de una propiedad |
| GET    | `/api/properties/{id}/images`     | Obtener imágenes de una propiedad        |
| POST   | `/api/properties`                 | Crear nueva propiedad                    |
| PUT    | `/api/properties/{id}`            | Actualizar propiedad                     |
| DELETE | `/api/properties/{id}`            | Eliminar propiedad                       |

### Owners (`/api/owners`)

| Método | Endpoint           | Descripción                    |
| ------ | ------------------ | ------------------------------ |
| GET    | `/api/owners`      | Obtener todos los propietarios |
| GET    | `/api/owners/{id}` | Obtener propietario por ID     |
| POST   | `/api/owners`      | Crear nuevo propietario        |
| PUT    | `/api/owners/{id}` | Actualizar propietario         |
| DELETE | `/api/owners/{id}` | Eliminar propietario           |

### Search Parameters

Para el endpoint de búsqueda de propiedades (`/api/properties/search`):

- `name`: Filtrar por nombre de propiedad
- `address`: Filtrar por dirección
- `minPrice`: Precio mínimo
- `maxPrice`: Precio máximo
- `propertyType`: Tipo de propiedad (Casa, Apartamento, etc.)
- `minBedrooms`: Número mínimo de habitaciones
- `minBathrooms`: Número mínimo de baños
- `minArea`: Área mínima en m²
- `isAvailable`: Disponibilidad

**Ejemplos de búsqueda:**

```bash
# Búsqueda básica por ciudad
GET /api/properties/search?city=Miami

# Búsqueda por tipo de propiedad
GET /api/properties/search?propertyType=apartment

# Búsqueda por rango de precio
GET /api/properties/search?minPrice=100000&maxPrice=500000

# Búsqueda por amenidades
GET /api/properties/search?amenities=pool,gym

# Búsqueda combinada
GET /api/properties/search?name=Casa&city=Miami&minPrice=100000&maxPrice=500000&propertyType=apartment&featured=true&amenities=pool,gym
```

**Ejemplos de endpoints adicionales:**

```bash
# Obtener trazas de venta de una propiedad
GET /api/properties/68cd9ac9e063c52fe2bd3978/traces

# Obtener imágenes de una propiedad
GET /api/properties/68cd9ac9e063c52fe2bd3978/images

# Obtener propiedades de un propietario específico
GET /api/properties/owner/68cd9ac9e063c52fe2bd3977
```

## 🧪 Ejecutar Pruebas

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar pruebas con cobertura
dotnet test --collect:"XPlat Code Coverage"

# Ejecutar pruebas de un proyecto específico
dotnet test PropertyAPI.Tests
```

## 🗄️ Cargar Datos de Prueba

El proyecto incluye scripts para cargar datos de prueba en la base de datos:

### **Script 1: Crear Propiedad Completa**

```bash
# Crear una propiedad con imágenes y trazas de venta
dotnet run --project CreatePropertyData
```

### **Script 2: Crear Múltiples Propiedades**

```bash
# Crear 4 propiedades adicionales con imágenes y trazas
dotnet run --project AddAllPropertyData
```

### **Script 3: Agregar Imágenes a Villas**

```bash
# Agregar imágenes específicas a propiedades tipo villa
dotnet run AddVillaRoomImages.cs
```

### **Script 4: Agregar Imágenes a Apartamentos de Lujo**

```bash
# Agregar imágenes específicas a apartamentos de lujo
dotnet run AddLuxuryApartmentImages.cs
```

### **Script 5: Agregar Imágenes a Estudios**

```bash
# Agregar imágenes específicas a estudios
dotnet run AddStudioImages.cs
```

### **Script 6: Actualizar Imágenes de Villas**

```bash
# Actualizar imágenes existentes de villas
dotnet run UpdateVillaImages.cs
```

### **Ejecutar Todos los Scripts (Recomendado)**

```bash
# Ejecutar todos los scripts en orden
./run.sh seed-data

# O en Windows
run.bat seed-data
```

## 📊 Datos de Prueba Incluidos

### 👥 Propietarios (6 propietarios)

| ID                         | Nombre             | Email              | Teléfono        |
| -------------------------- | ------------------ | ------------------ | --------------- |
| `68cd9ac9e063c52fe2bd3977` | Juan Pablo Gallego | juan@million.com   | +1 305-123-4567 |
| `68cda012737816d73a8bbc70` | Maria Gonzalez     | maria@million.com  | +1 305-234-5678 |
| `68cda020737816d73a8bbc71` | Carlos Mendoza     | carlos@million.com | +1 407-345-6789 |
| `68cda02d737816d73a8bbc72` | Ana Rodriguez      | ana@million.com    | +1 813-456-7890 |
| `68cda03b737816d73a8bbc73` | Luis Martinez      | luis@million.com   | +1 954-567-8901 |
| `68cda03b737816d73a8bbc74` | Sofia Herrera      | sofia@million.com  | +1 786-678-9012 |

### 🏠 Propiedades (6 propiedades)

#### **Propiedad 1 - Modern Apartment in Zona Rosa** (Venta)

- **ID**: `68cd9ac9e063c52fe2bd3978`
- **Propietario**: Juan Pablo Gallego
- **Precio**: $780,000,000 COP
- **Tipo**: Apartamento
- **Ubicación**: Zona Rosa, Bogotá
- **Imágenes**: 8 total (3 originales + 5 adicionales)
- **Trazas de venta**: 3 (2018, 2020, 2022)

#### **Propiedad 2 - Luxury Apartment Miami Beach** (Venta)

- **ID**: `68cda012737816d73a8bbc71`
- **Propietario**: Maria Gonzalez
- **Precio**: $350,000 USD
- **Tipo**: Apartamento
- **Ubicación**: South Beach, Miami
- **Imágenes**: 6 total (3 originales + 3 adicionales)
- **Amenidades**: pool, gym, security, balcony, parking

#### **Propiedad 3 - Modern Condo with City Views** (Venta)

- **ID**: `68cda020737816d73a8bbc72`
- **Propietario**: Carlos Mendoza
- **Precio**: $700,000 USD
- **Tipo**: Condominio
- **Ubicación**: Downtown, Miami
- **Imágenes**: 6 total (3 originales + 3 adicionales)
- **Trazas de venta**: 2 (2021, 2022)

#### **Propiedad 4 - Cozy Studio Near Beach** (Renta)

- **ID**: `68cda02d737816d73a8bbc73`
- **Propietario**: Ana Rodriguez
- **Precio**: $1,200 USD/mes
- **Tipo**: Estudio
- **Ubicación**: Near Beach, Miami
- **Imágenes**: 6 total (3 originales + 3 adicionales)

#### **Propiedad 5 - Luxury 3BR Apartment for Rent** (Renta)

- **ID**: `68cda03b737816d73a8bbc74`
- **Propietario**: Luis Martinez
- **Precio**: $2,800 USD/mes
- **Tipo**: Apartamento
- **Ubicación**: Brickell, Miami
- **Imágenes**: 6 total (3 originales + 3 adicionales)

#### **Propiedad 6 - Exclusive Waterfront Villa** (Venta)

- **ID**: `68cda03b737816d73a8bbc75`
- **Propietario**: Sofia Herrera
- **Precio**: $3,400,000 USD
- **Tipo**: Villa
- **Ubicación**: Waterfront, Miami
- **Imágenes**: 6 total (3 originales + 3 adicionales)
- **Trazas de venta**: 3 (2017, 2019, 2022)

### 📈 Estadísticas de Datos

- **Total Propietarios**: 6
- **Total Propiedades**: 6 (3 venta, 3 renta)
- **Total Imágenes**: 36 (6 por propiedad)
- **Total Trazas de Venta**: 8 (solo propiedades de venta)
- **Ciudades**: Miami, Bogotá, Orlando, Tampa
- **Tipos de Propiedad**: Apartamento, Condominio, Estudio, Villa, Casa, Oficina

## 📝 Modelos de Datos

### Property

```json
{
  "id": "string",
  "idOwner": "string",
  "name": "string",
  "description": "string",
  "price": "decimal",
  "priceType": "string",
  "currency": "string",
  "images": ["string"],
  "location": {
    "city": "string",
    "zone": "string",
    "address": "string",
    "lat": "double",
    "lng": "double"
  },
  "details": {
    "area": "decimal",
    "bedrooms": "int",
    "bathrooms": "int",
    "parking": "int",
    "yearBuilt": "int?"
  },
  "amenities": ["string"],
  "propertyType": "string",
  "agent": {
    "name": "string",
    "phone": "string",
    "email": "string",
    "image": "string",
    "rating": "decimal",
    "properties": "int"
  },
  "featured": "boolean",
  "createdAt": "datetime",
  "updatedAt": "datetime",
  "owner": "OwnerDto"
}
```

### Owner

```json
{
  "id": "string",
  "name": "string",
  "email": "string",
  "phone": "string",
  "address": "string",
  "photo": "string",
  "birthday": "datetime?",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### PropertyTrace (Historial de Ventas)

```json
{
  "id": "string",
  "idProperty": "string",
  "dateSale": "datetime",
  "name": "string",
  "value": "decimal",
  "tax": "decimal"
}
```

### PropertyImage

```json
{
  "id": "string",
  "idProperty": "string",
  "file": "string",
  "enabled": "boolean"
}
```

## 🔧 Configuración para Frontend

La API está configurada para aceptar peticiones desde:

- `http://localhost:3000` (Next.js por defecto)
- `http://localhost:3001` (puerto alternativo)

Para cambiar los orígenes permitidos, modifica la configuración CORS en `Program.cs`:

```csharp
policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
```

## 📁 Estructura del Proyecto

```
PropertyAPI/
├── PropertyAPI.API/              # Capa de presentación (Controllers, Program.cs)
├── PropertyAPI.Application/      # Capa de aplicación (Services, DTOs, Validators)
├── PropertyAPI.Domain/           # Capa de dominio (Entities, Interfaces)
├── PropertyAPI.Infrastructure/   # Capa de infraestructura (Repositories, MongoDB)
└── PropertyAPI.Tests/           # Pruebas unitarias
```

## 🚀 Comandos Útiles

### Scripts de automatización (Recomendado)

**Linux/macOS:**

```bash
# Hacer ejecutable el script
chmod +x run.sh

# Ejecutar la API
./run.sh run

# Compilar
./run.sh build

# Ejecutar pruebas
./run.sh test

# Ver ayuda
./run.sh help
```

**Windows:**

```cmd
# Ejecutar la API
run.bat run

# Compilar
run.bat build

# Ejecutar pruebas
run.bat test

# Ver ayuda
run.bat help
```

### Comandos manuales

```bash
# Compilar la solución
dotnet build

# Limpiar y reconstruir
dotnet clean && dotnet build

# Ejecutar en modo desarrollo
dotnet run --project PropertyAPI.API --environment Development

# Ejecutar en modo producción
dotnet run --project PropertyAPI.API --environment Production

# Publicar la aplicación
dotnet publish PropertyAPI.API -c Release -o ./publish
```
