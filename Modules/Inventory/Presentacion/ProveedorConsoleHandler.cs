using SupermercadoCRUD.Modules.Inventory.Dominio;
using SupermercadoCRUD.Modules.Inventory.Aplicacion;

namespace SupermercadoCRUD.Modules.Inventory.Presentacion
{
    public class ProveedorConsoleHandler
    {
        private readonly IProveedorRepository _repo;
        public ProveedorConsoleHandler(IProveedorRepository repo) => _repo = repo;
        // Listar todos los proveedores 
        public async Task ListarAsync()
        {
            var items = await _repo.GetAllAsync();
            Console.WriteLine("Id | Nombre | Contacto | Telefono | Correo | Direccion | Estado");
            foreach (var p in items)
                Console.WriteLine($"{p.Id_Proveedor} | {p.Nombre} | {p.Contacto} | {p.Telefono} | {p.Correo} | {p.Direccion} | {p.Estado}");
        }
        

        public async Task AgregarAsync(Proveedor p)
        {
            _ = await _repo.AddAsync(p);
            Console.WriteLine("Proveedor agregado.");
        }

        public async Task ActualizarAsync(int id, Proveedor p)
        {
            p.Id_Proveedor = id;

            await _repo.UpdateAsync(p);
            Console.WriteLine("Proveedor actualizado.");
        }

        public async Task EliminarAsync(int id)
        {
            
            await _repo.DeleteAsync(id);
            Console.WriteLine("Proveedor eliminado.");
        }
    }
}
