using System.Globalization;
using System.Linq;
using SupermercadoCRUD.Modules.Sales.Dominio;
using SupermercadoCRUD.Modules.Sales.Aplicacion;

namespace SupermercadoCRUD.Modules.Sales.Presentacion
{
    public class VentaConsoleHandler
    {
        private readonly IVentaRepository _ventas;
        private readonly IDetalleVentaRepository _detalles;

        public VentaConsoleHandler(IVentaRepository ventas, IDetalleVentaRepository detalles)
        {
            _ventas = ventas;
            _detalles = detalles;
        }

        // Listar todas las ventas  
        public async Task ListarAsync()
        {
            var items = await _ventas.GetAllAsync();
            Console.WriteLine("Id | Fecha_Venta | Id_Cliente | Id_Empleado | Total | Metodo_Pago | Estado");
            foreach (var v in items)
                Console.WriteLine($"{v.Id_Venta} | {v.Fecha_Venta:yyyy-MM-dd HH:mm} | {v.Id_Cliente} | {v.Id_Empleado} | {v.Total} | {v.Metodo_Pago} | {v.Estado}");
        }


        // Crea venta recibiendo las lineas ya armadas 
        public async Task<int> CrearVentaAsync(
            int idCliente,
            int idEmpleado,
            string metodoPago,
            bool estado,
            IEnumerable<(int idProducto, int cantidad, decimal precioUnit)> lineas)
        {
            var venta = new Venta
            {
                Fecha_Venta = DateTime.Now,
                Id_Cliente = idCliente,
                Id_Empleado = idEmpleado,
                Metodo_Pago = metodoPago,
                Estado = estado,
                Total = lineas.Sum(l => l.cantidad * l.precioUnit)
            };

            var vCreada = await _ventas.AddAsync(venta);

            foreach (var l in lineas)
            {
                var det = new Detalle_Venta
                {
                    Id_Venta = vCreada.Id_Venta,
                    Id_Producto = l.idProducto,
                    Cantidad = l.cantidad,
                    Precio_Unitario = l.precioUnit,
                    Subtotal = l.cantidad * l.precioUnit
                };
                await _detalles.AddAsync(det);
            }

            Console.WriteLine($"Venta creada con Id {vCreada.Id_Venta} por total {vCreada.Total}");
            return vCreada.Id_Venta;
        }


        
        public async Task CrearVentaConDetalleAsync()
        {
            Console.Write("Id Cliente: ");
            if (!int.TryParse(Console.ReadLine(), out var idCliente)) { Console.WriteLine("Id Cliente inválido."); return; }

            Console.Write("Id Empleado: ");
            if (!int.TryParse(Console.ReadLine(), out var idEmpleado)) { Console.WriteLine("Id Empleado inválido."); return; }

            await CrearVentaConDetalleAsync(idCliente, idEmpleado);
        }

        
        public async Task CrearVentaConDetalleAsync(int idCliente, int idEmpleado)
        {
            Console.Write("Método de pago: ");
            var metodo = Console.ReadLine() ?? "EFECTIVO";

            Console.Write("Estado (1 true/ 0 false): ");
            if (!bool.TryParse(Console.ReadLine(), out var estado)) estado = true;

            var lineas = new List<(int idProducto, int cantidad, decimal precioUnit)>();
            Console.WriteLine("=== Ingrese detalles (enter en IdProducto para terminar) ===");

            while (true)
            {
                Console.Write("Id Producto: ");
                var s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s)) break;
                if (!int.TryParse(s, out var idProd)) { Console.WriteLine("Id Producto inválido."); continue; }

                Console.Write("Cantidad: ");
                if (!int.TryParse(Console.ReadLine(), out var cant) || cant <= 0) { Console.WriteLine("Cantidad inválida."); continue; }

                Console.Write("Precio unitario: ");
                var sp = Console.ReadLine();
                if (!decimal.TryParse(sp, NumberStyles.Any, CultureInfo.InvariantCulture, out var precioUnit))
                {
                    Console.WriteLine("Precio inválido.");
                    continue;
                }

                lineas.Add((idProd, cant, precioUnit));
            }

            if (lineas.Count == 0)
            {
                Console.WriteLine("No se ingresaron detalles; venta cancelada.");
                return;
            }

            await CrearVentaAsync(idCliente, idEmpleado, metodo, estado, lineas);
        }

        
        public async Task<int> CrearVentaConDetalleAsync(Venta venta, List<Detalle_Venta> detalles)
        {
            if (venta == null) { Console.WriteLine("Venta nula."); return 0; }
            if (detalles == null || detalles.Count == 0) { Console.WriteLine("No hay detalles."); return 0; }

            if (venta.Fecha_Venta == default) venta.Fecha_Venta = DateTime.Now;

            // Aseguramos subtotales y total
            foreach (var d in detalles)
            {
                if (d.Subtotal == 0m)
                    d.Subtotal = d.Cantidad * d.Precio_Unitario;
            }
            venta.Total = detalles.Sum(d => d.Subtotal);

            // Guardamos la venta
            var creada = await _ventas.AddAsync(venta);

            // Guardamos los detalles con el Id de la venta creada
            foreach (var d in detalles)
            {
                d.Id_Venta = creada.Id_Venta;
                await _detalles.AddAsync(d);
            }

            Console.WriteLine($"Venta creada con Id {creada.Id_Venta} por total {creada.Total}");
            return creada.Id_Venta;
        }

        public async Task AnularAsync(int idVenta)
        {
            var venta = await _ventas.GetByIdAsync(idVenta);
            if (venta is null) { Console.WriteLine("Venta no encontrada."); return; }
            venta.Estado = false;
            var ok = await _ventas.UpdateAsync(venta);
            Console.WriteLine(ok ? "Venta anulada." : "No se pudo anular.");
        }
    }
}
