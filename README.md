# Supermercado CRUD (Dapper + SQLite)

Aplicación de **consola .NET 8** para gestionar un “supermercado” con operaciones **CRUD** sobre **SQLite**, implementadas con **Dapper** (micro-ORM).  
La app trabaja **con el archivo** `DataBase/supermercado.db3` y ofrece un menú con submenús por módulo:

- **Inventory**: Categorías, Proveedores, Productos  
- **CRM**: Clientes  
- **HR**: Empleados  
- **Sales**: Ventas y Detalles de Venta  
- **Utilidad**: Diagnóstico (lista tablas detectadas)

---

##  Requisitos

- **.NET SDK 8.0**
- Paquetes NuGet (restaurados al compilar):
  - `Dapper`
  - `Microsoft.Data.Sqlite`
  - `Microsoft.Extensions.Configuration.*` (para leer `appsettings.json`)

---

##  Configuración

La cadena de conexión está en **`appsettings.json`**:

```json
{
  "ConnectionStrings": {
    "Default": "Data Source=DataBase/supermercado.db3"
  }
}
```

- La ruta es relativa a la carpeta del proyecto.
- Al iniciar, la app imprime la ruta absoluta del archivo que usará.
- El menú incluye Diagnóstico para mostrar las tablas visibles en esa base.

>  Si tu `.db3` estaba en otra carpeta, muévelo a `DataBase/` o ajusta la ruta en `appsettings.json`.

---

## Ejecución

```bash
dotnet restore
dotnet build
dotnet run
```

Salida esperada al inicio:

```
Usando base de datos: C:\...\SupermercadoAppVersionDapper\DataBase\supermercado.db3
===== MENÚ =====
1) Categorías
2) Proveedores
3) Productos
4) Clientes
5) Empleados
6) Ventas
7) Detalles de Venta
8) Diagnóstico (listar tablas)
0) Salir
```

---

##  Uso del menú

Cada submenú ofrece **Listar / Agregar / Actualizar / Eliminar** (según aplique).  
En **Ventas** puedes:

- Listar ventas
- Crear una venta (solicita datos y al menos un detalle)
- Eliminar una venta

En **Detalles de Venta** puedes listar todos los detalles.  
En **Diagnóstico** se listan las tablas que ve SQLite en el archivo (`sqlite_master`).

---

##  Arquitectura y estructura

Organización por **capas** y **módulos**:

.
├─ DataBase/
│  ├─ DDL.sql
│  └─ supermercado.db3
│
├─ Infraestructura/
│  └─ SqliteConnectionFactory.cs           # Lee appsettings.json y crea conexiones SQLite
│
├─ Modules/
│  ├─ CRM/
│  │  ├─ Dominio/
│  │  │  └─ Cliente.cs
│  │  ├─ Aplicacion/
│  │  │  └─ IClienteRepository.cs
│  │  ├─ Infraestructura/
│  │  │  └─ Persistencia/
│  │  │     └─ ClienteRepository.cs
│  │  └─ Presentacion/
│  │     └─ ClienteConsoleHandler.cs
│  │
│  ├─ HR/
│  │  ├─ Dominio/
│  │  │  └─ Empleado.cs
│  │  ├─ Aplicacion/
│  │  │  └─ IEmpleadoRepository.cs
│  │  ├─ Infraestructura/
│  │  │  └─ Persistencia/
│  │  │     └─ EmpleadoRepository.cs
│  │  └─ Presentacion/
│  │     └─ EmpleadoConsoleHandler.cs
│  │
│  ├─ Inventory/
│  │  ├─ Dominio/                           // POCOs: Categoria, Producto, Proveedor
│  │  │  ├─ Categoria.cs
│  │  │  ├─ Producto.cs
│  │  │  └─ Proveedor.cs
│  │  ├─ Aplicacion/                        // Interfaces: ICategoriaRepository, IProductoRepository, ...
│  │  │  ├─ ICategoriaRepository.cs
│  │  │  ├─ IProductoRepository.cs
│  │  │  └─ IProveedorRepository.cs
│  │  ├─ Infraestructura/                   // Repos con Dapper: CategoriaRepository, ...
│  │  │  └─ Persistencia/
│  │  │     ├─ CategoriaRepository.cs
│  │  │     ├─ ProductoRepository.cs
│  │  │     └─ ProveedorRepository.cs
│  │  └─ Presentacion/                      // ConsoleHandlers para el submenú
│  │     ├─ CategoriaConsoleHandler.cs
│  │     ├─ ProductoConsoleHandler.cs
│  │     └─ ProveedorConsoleHandler.cs
│  │
│  └─ Sales/
│     ├─ Dominio/
│     │  ├─ Detalle_Venta.cs
│     │  └─ Venta.cs
│     ├─ Aplicacion/
│     │  ├─ IDetalleVentaRepository.cs
│     │  └─ IVentaRepository.cs
│     ├─ Infraestructura/
│     │  └─ Persistencia/
│     │     ├─ DetalleVentaRepository.cs
│     │     └─ VentaRepository.cs
│     └─ Presentacion/
│        └─ VentaConsoleHandler.cs
│
├─ Shared/
│  └─ Aplicacion/
│     └─ IGenericRepository.cs
│
├─ appsettings.json                         # Ruta del .db3 (usada por SqliteConnectionFactory)
├─ Program.cs                               # Menú, orquestación y wiring de handlers/repos
├─ SupermercadoCRUD.csproj
├─ bin/
└─ obj/


- **Dominio**: entidades que mapean 1:1 a las tablas.
- **Aplicación**: contratos de repositorios.
- **Infraestructura/Persistencia**: implementaciones con **Dapper**.
- **Presentación**: *handlers* de consola que interactúan con el usuario.

---

## Dapper y mapeo (alias)

Para respetar los nombres con guion bajo del esquema, se usan **alias** en los `SELECT`.  
Ejemplo típico de `GetAllAsync()`:

```csharp
using var c = SqliteConnectionFactory.CreateConnection();
const string sql = @"
  SELECT id_categoria AS Id_Categoria,
         nombre       AS Nombre,
         descripcion  AS Descripcion,
         estado       AS Estado
  FROM Categoria;";
var items = await c.QueryAsync<Categoria>(sql);
return items.ToList();
```

> Este patrón se repite para **Cliente, Empleado, Proveedor, Producto, Venta y Detalle_Venta**, **incluyendo todos los campos** definidos en tu schema (ningún atributo queda por fuera).

---

##  Flujo de ventas

El *handler* de **Ventas**:

1. Inserta la venta (fecha actual, cliente, empleado, método, total, estado).  
2. Inserta los detalles de venta (producto, cantidad, precio unitario, subtotal).  


---

##  Objetivos de migración a Dapper (cumplidos)

- Reemplazo de **ADO.NET crudo** por **Dapper** → menos *boilerplate* y código más legible.
- **Mapeo automático** de filas a objetos vía `Query`/`QueryAsync`.
- **Consultas parametrizadas** → ayuda contra **SQL Injection**.
- **Rendimiento** y **mantenibilidad** mejorados.
- **Interfaces originales** preservadas; el consumo desde *handlers* no cambia.

Documentación oficial: <https://github.com/DapperLib/Dapper>

---

##  Diagnostico y solución de problemas

**1) “no such table: X”**  
- Corre **8) Diagnóstico** y revisa si la tabla aparece.  
- Confirma que `appsettings.json` apunta al archivo correcto y que ese archivo **sí** contiene la tabla.  
- Verifica que ejecutes la app desde la carpeta del proyecto (evita confundir rutas relativas).

**2) “unable to open database file”**  
- Asegúrate de que exista `DataBase/supermercado.db3`.  
- Revisa permisos y que el archivo no esté en uso por otra app.

**3) No se muestran todos los campos**  
- Usa **alias `AS`** en `SELECT` para mapear *exactamente* a las propiedades del POCO.

**4) Cambié el archivo .db3 y no se refleja**  
- Ejecuta `dotnet clean`, luego `dotnet build` y `dotnet run`.  
- Confirma la **ruta absoluta** que imprime la app al iniciar.

---

##  Comandos útiles

```bash
# Limpia artefactos
dotnet clean

# Restaura y compila
dotnet restore
dotnet build

# Ejecuta
dotnet run
```

---