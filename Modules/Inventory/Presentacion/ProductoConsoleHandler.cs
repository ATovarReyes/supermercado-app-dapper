using System.Globalization;
using SupermercadoCRUD.Modules.Inventory.Dominio;
using SupermercadoCRUD.Modules.Inventory.Aplicacion;

namespace SupermercadoCRUD.Modules.Inventory.Presentacion
{
    public class ProductoConsoleHandler
    {
        private readonly IProductoRepository _repo;
        public ProductoConsoleHandler(IProductoRepository repo) => _repo = repo;

        public async Task ListarAsync()
        {
            var items = await _repo.GetAllAsync();
            Console.WriteLine("Id | Nombre | Descripcion | Precio | Stock | Id_Categoria | Id_Proveedor | Fecha_Ingreso | Estado");
            foreach (var p in items)
                Console.WriteLine($"{p.Id_Producto} | {p.Nombre} | {p.Descripcion} | {p.Precio} | {p.Stock} | {p.Id_Categoria} | {p.Id_Proveedor} | {p.Fecha_Ingreso:yyyy-MM-dd} | {p.Estado}");
        }


        public async Task AgregarAsync(Producto p)
        {
            // Asegurar campos minimos
            if (p.Fecha_Ingreso == default) p.Fecha_Ingreso = DateTime.Now;
            var creado = await _repo.AddAsync(p);
            Console.WriteLine($"Producto agregado con Id: {creado.Id_Producto}");
        }

        //  Llamada sin descripción (nombre, precioTxt, stock, idCat, idProv, estado)
        public Task AgregarAsync(string nombre, string precioTxt, int stock, int idCategoria, int idProveedor, bool estado)
            => AgregarAsync(nombre, null, precioTxt, stock, idCategoria, idProveedor, estado);

        // Metodo completo con descripcion opcional
        public async Task AgregarAsync(string nombre, string? descripcion, string precioTxt, int stock, int idCategoria, int idProveedor, bool estado)
        {
            if (!decimal.TryParse(precioTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out var precio))
            {
                Console.WriteLine("Precio inválido. Usa formato decimal (ej: 1234.56).");
                return;
            }

            var p = new Producto
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                Stock = stock,
                Id_Categoria = idCategoria,
                Id_Proveedor = idProveedor,
                Fecha_Ingreso = DateTime.Now,
                Estado = estado
            };

            var creado = await _repo.AddAsync(p);
            Console.WriteLine($"Producto agregado con Id: {creado.Id_Producto}");
        }

        public async Task ActualizarAsync(int id, Producto p)
        {
            p.Id_Producto = id;
            var ok = await _repo.UpdateAsync(p);
            Console.WriteLine(ok ? "Producto actualizado." : "No se pudo actualizar.");
        }

        public async Task EliminarAsync(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            Console.WriteLine(ok ? "Producto eliminado." : "No se pudo eliminar.");
        }
    }
}
