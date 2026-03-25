
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.Inventory.Presentacion;
using SupermercadoCRUD.Modules.Inventory.Infraestructura.Persistencia;
using SupermercadoCRUD.Modules.Inventory.Dominio;
using SupermercadoCRUD.Modules.CRM.Presentacion;
using SupermercadoCRUD.Modules.CRM.Infraestructura.Persistencia;
using SupermercadoCRUD.Modules.CRM.Dominio;
using SupermercadoCRUD.Modules.HR.Presentacion;
using SupermercadoCRUD.Modules.HR.Infraestructura.Persistencia;
using SupermercadoCRUD.Modules.HR.Dominio;
using SupermercadoCRUD.Modules.Sales.Presentacion;
using SupermercadoCRUD.Modules.Sales.Infraestructura.Persistencia;
using SupermercadoCRUD.Modules.Sales.Dominio;

using Dapper;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Mostrar la ruta REAL de la BD que usara la fábrica
Console.WriteLine($"Usando base de datos: {SupermercadoCRUD.Infraestructura.SqliteConnectionFactory.DatabasePath}");

// Repositorios 

var categoriaRepo = new CategoriaRepository();
var proveedorRepo = new ProveedorRepository();
var productoRepo  = new ProductoRepository();

var clienteRepo   = new ClienteRepository();
var empleadoRepo  = new EmpleadoRepository();

var ventaRepo     = new VentaRepositorio();
var detalleRepo   = new DetalleVentaRepository();

// Handlers

var categoriaHandler = new CategoriaConsoleHandler(categoriaRepo);
var proveedorHandler = new ProveedorConsoleHandler(proveedorRepo);
var productoHandler  = new ProductoConsoleHandler(productoRepo);

var clienteHandler   = new ClienteConsoleHandler(clienteRepo);
var empleadoHandler  = new EmpleadoConsoleHandler(empleadoRepo);

var ventaHandler     = new VentaConsoleHandler(ventaRepo, detalleRepo);

Console.WriteLine("Supermercado CRUD listo.\n");

// Diagnostico inicial: ver que tablas detecta 
await MostrarTablasDetectadasAsync();

while (true)
{
    Console.WriteLine("===== MENÚ =====");
    Console.WriteLine("1) Categorías");
    Console.WriteLine("2) Proveedores");
    Console.WriteLine("3) Productos");
    Console.WriteLine("4) Clientes");
    Console.WriteLine("5) Empleados");
    Console.WriteLine("6) Ventas");
    Console.WriteLine("7) Detalles de Venta");
    Console.WriteLine("8) Diagnóstico (listar tablas)");
    Console.WriteLine("0) Salir");
    Console.Write("Opción: ");
    var opt = Console.ReadLine();
    Console.WriteLine();

    try
    {
        switch (opt)
        {
            case "1": await MenuCategorias(); break;
            case "2": await MenuProveedores(); break;
            case "3": await MenuProductos(); break;
            case "4": await MenuClientes(); break;
            case "5": await MenuEmpleados(); break;
            case "6": await MenuVentas(); break;
            case "7": await ListarDetalles(); break;
            case "8": await MostrarTablasDetectadasAsync(); break;
            case "0": return;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine();
}

// Submenus CRUD

async Task MenuCategorias()
{
    Console.WriteLine("-- CATEGORÍAS --");
    Console.WriteLine("1) Listar");
    Console.WriteLine("2) Agregar");
    Console.WriteLine("3) Actualizar");
    Console.WriteLine("4) Eliminar");
    Console.Write("Opción: ");
    var o = Console.ReadLine();
    Console.WriteLine();

    switch (o)
    {
        case "1":
            await categoriaHandler.ListarAsync();
            break;
        case "2":
        {
            var c = new Categoria
            {
                Nombre = Ask("Nombre: "),
                Descripcion = Ask("Descripción: "),
                Estado = AskBool("Estado (1 activo / 0 inactivo): ")
            };
            await categoriaHandler.AgregarAsync(c);
            break;
        }
        case "3":
        {
            var id = AskInt("Id_Categoria a actualizar: ");
            var c = new Categoria
            {
                Nombre = Ask("Nombre: "),
                Descripcion = Ask("Descripción: "),
                Estado = AskBool("Estado (1 activo / 0 inactivo): ")
            };
            await categoriaHandler.ActualizarAsync(id, c);
            break;
        }
        case "4":
        {
            var id = AskInt("Id_Categoria a eliminar: ");
            await categoriaHandler.EliminarAsync(id);
            break;
        }
        default: Console.WriteLine("Opción no válida."); break;
    }
}

async Task MenuProveedores()
{
    Console.WriteLine("-- PROVEEDORES --");
    Console.WriteLine("1) Listar");
    Console.WriteLine("2) Agregar");
    Console.WriteLine("3) Actualizar");
    Console.WriteLine("4) Eliminar");
    Console.Write("Opción: ");
    var o = Console.ReadLine();
    Console.WriteLine();

    switch (o)
    {
        case "1":
            await proveedorHandler.ListarAsync();
            break;
        case "2":
        {
            var p = new Proveedor
            {
                Nombre = Ask("Nombre: "),
                Contacto = Ask("Contacto: "),
                Telefono = Ask("Teléfono: "),
                Correo = Ask("Correo: "),
                Direccion = Ask("Dirección: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await proveedorHandler.AgregarAsync(p);
            break;
        }
        case "3":
        {
            var id = AskInt("Id_Proveedor a actualizar: ");
            var p = new Proveedor
            {
                Nombre = Ask("Nombre: "),
                Contacto = Ask("Contacto: "),
                Telefono = Ask("Teléfono: "),
                Correo = Ask("Correo: "),
                Direccion = Ask("Dirección: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await proveedorHandler.ActualizarAsync(id, p);
            break;
        }
        case "4":
        {
            var id = AskInt("Id_Proveedor a eliminar: ");
            await proveedorHandler.EliminarAsync(id);
            break;
        }
        default: Console.WriteLine("Opción no válida."); break;
    }
}

async Task MenuProductos()
{
    Console.WriteLine("-- PRODUCTOS --");
    Console.WriteLine("1) Listar");
    Console.WriteLine("2) Agregar");
    Console.WriteLine("3) Actualizar");
    Console.WriteLine("4) Eliminar");
    Console.Write("Opción: ");
    var o = Console.ReadLine();
    Console.WriteLine();

    switch (o)
    {
        case "1":
            await productoHandler.ListarAsync();
            break;
        case "2":
        {
            var pr = new Producto
            {
                Nombre = Ask("Nombre: "),
                Descripcion = Ask("Descripción: "),
                Precio = AskDecimal("Precio: "),
                Stock = AskInt("Stock: "),
                Id_Categoria = AskInt("Id_Categoria: "),
                Id_Proveedor = AskInt("Id_Proveedor: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await productoHandler.AgregarAsync(pr);
            break;
        }
        case "3":
        {
            var id = AskInt("Id_Producto a actualizar: ");
            var pr = new Producto
            {
                Nombre = Ask("Nombre: "),
                Descripcion = Ask("Descripción: "),
                Precio = AskDecimal("Precio: "),
                Stock = AskInt("Stock: "),
                Id_Categoria = AskInt("Id_Categoria: "),
                Id_Proveedor = AskInt("Id_Proveedor: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await productoHandler.ActualizarAsync(id, pr);
            break;
        }
        case "4":
        {
            var id = AskInt("Id_Producto a eliminar: ");
            await productoHandler.EliminarAsync(id);
            break;
        }
        default: Console.WriteLine("Opción no válida."); break;
    }
}

async Task MenuClientes()
{
    Console.WriteLine("-- CLIENTES --");
    Console.WriteLine("1) Listar");
    Console.WriteLine("2) Agregar");
    Console.WriteLine("3) Actualizar");
    Console.WriteLine("4) Eliminar");
    Console.Write("Opción: ");
    var o = Console.ReadLine();
    Console.WriteLine();

    switch (o)
    {
        case "1":
            await clienteHandler.ListarAsync();
            break;
        case "2":
        {
            var c = new Cliente
            {
                Nombre = Ask("Nombre: "),
                Documento = Ask("Documento: "),
                Telefono = Ask("Teléfono: "),
                Direccion = Ask("Dirección: "),
                Correo = Ask("Correo: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await clienteHandler.AgregarAsync(c);
            break;
        }
        case "3":
        {
            var id = AskInt("Id_Cliente a actualizar: ");
            var c = new Cliente
            {
                Nombre = Ask("Nombre: "),
                Documento = Ask("Documento: "),
                Telefono = Ask("Teléfono: "),
                Direccion = Ask("Dirección: "),
                Correo = Ask("Correo: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await clienteHandler.ActualizarAsync(id, c);
            break;
        }
        case "4":
        {
            var id = AskInt("Id_Cliente a eliminar: ");
            await clienteHandler.EliminarAsync(id);
            break;
        }
        default: Console.WriteLine("Opción no válida."); break;
    }
}

async Task MenuEmpleados()
{
    Console.WriteLine("-- EMPLEADOS --");
    Console.WriteLine("1) Listar");
    Console.WriteLine("2) Agregar");
    Console.WriteLine("3) Actualizar");
    Console.WriteLine("4) Eliminar");
    Console.Write("Opción: ");
    var o = Console.ReadLine();
    Console.WriteLine();

    switch (o)
    {
        case "1":
            await empleadoHandler.ListarAsync();
            break;
        case "2":
        {
            var e = new Empleado
            {
                Nombre = Ask("Nombre: "),
                Documento = Ask("Documento: "),
                Cargo = Ask("Cargo: "),
                Telefono = Ask("Teléfono: "),
                Correo = Ask("Correo: "),
                Salario = AskDecimal("Salario: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await empleadoHandler.AgregarAsync(e);
            break;
        }
        case "3":
        {
            var id = AskInt("Id_Empleado a actualizar: ");
            var e = new Empleado
            {
                Nombre = Ask("Nombre: "),
                Documento = Ask("Documento: "),
                Cargo = Ask("Cargo: "),
                Telefono = Ask("Teléfono: "),
                Correo = Ask("Correo: "),
                Salario = AskDecimal("Salario: "),
                Estado = AskBool("Estado (1/0): ")
            };
            await empleadoHandler.ActualizarAsync(id, e);
            break;
        }
        case "4":
        {
            var id = AskInt("Id_Empleado a eliminar: ");
            await empleadoHandler.EliminarAsync(id);
            break;
        }
        default: Console.WriteLine("Opción no válida."); break;
    }
}

async Task MenuVentas()
{
    Console.WriteLine("-- VENTAS --");
    Console.WriteLine("1) Listar");
    Console.WriteLine("2) Agregar venta");
    Console.WriteLine("3) Eliminar venta");
    Console.Write("Opción: ");
    var o = Console.ReadLine();
    Console.WriteLine();

    switch (o)
    {
        case "1":
            await ventaHandler.ListarAsync();
            break;
        case "2":
        {
            var idCliente  = AskInt("Id_Cliente: ");
            var idEmpleado = AskInt("Id_Empleado: ");
            var metodo     = Ask("Método de pago: ");
            var total      = AskDecimal("Total (suma de subtotales): ");

            var v = new Venta
            {
                Id_Cliente = idCliente,
                Id_Empleado = idEmpleado,
                Metodo_Pago = metodo,
                Total = total,
                Estado = true
            };

            var d = new Detalle_Venta
            {
                Id_Producto = AskInt("Detalle - Id_Producto: "),
                Cantidad = AskInt("Detalle - Cantidad: "),
                Precio_Unitario = AskDecimal("Detalle - Precio Unitario: "),
                Subtotal = AskDecimal("Detalle - Subtotal: ")
            };

            await ventaHandler.CrearVentaConDetalleAsync(v, new List<Detalle_Venta> { d });
            Console.WriteLine("Venta creada.");
            break;
        }
        case "3":
        {
            var id = AskInt("Id_Venta a eliminar: ");
            var ok = await ventaRepo.DeleteAsync(id);
            Console.WriteLine(ok ? "Venta eliminada." : "No se pudo eliminar.");
            break;
        }
        default: Console.WriteLine("Opción no válida."); break;
    }
}

async Task ListarDetalles()
{
    var detalles = await detalleRepo.GetAllAsync();
    foreach (var d in detalles)
        Console.WriteLine($"{d.Id_Detalle} | Venta:{d.Id_Venta} | Prod:{d.Id_Producto} | Cant:{d.Cantidad} | PU:{d.Precio_Unitario} | Subtotal:{d.Subtotal}");
}

// Helpers de entrada

string Ask(string label)
{
    Console.Write(label);
    return Console.ReadLine() ?? string.Empty;
}

int AskInt(string label)
{
    while (true)
    {
        Console.Write(label);
        if (int.TryParse(Console.ReadLine(), out var v)) return v;
        Console.WriteLine("Valor inválido, intenta de nuevo.");
    }
}

decimal AskDecimal(string label)
{
    while (true)
    {
        Console.Write(label);
        if (decimal.TryParse(Console.ReadLine(), out var v)) return v;
        Console.WriteLine("Valor inválido, intenta de nuevo.");
    }
}

bool AskBool(string label)
{
    while (true)
    {
        Console.Write(label);
        var s = Console.ReadLine();
        if (s == "1" || s?.Trim().ToLower() == "true")  return true;
        if (s == "0" || s?.Trim().ToLower() == "false") return false;
        Console.WriteLine("Ingresa 1/0 o true/false.");
    }
}


// Diagnostico: ver que tablas ve la conexion real de los repos

async Task MostrarTablasDetectadasAsync()
{
    try
    {
        var f = new SqliteConnectionFactory();
        using var c = f.CreateConnection();
        var tablas = await c.QueryAsync<string>(
            "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;");
        Console.WriteLine("Tablas detectadas: " + string.Join(", ", tablas));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Diagnóstico falló: {ex.Message}");
    }
}
