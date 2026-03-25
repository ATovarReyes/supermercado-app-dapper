using SupermercadoCRUD.Modules.Inventory.Dominio;
using SupermercadoCRUD.Modules.Inventory.Aplicacion;

namespace SupermercadoCRUD.Modules.Inventory.Presentacion
{
    public class CategoriaConsoleHandler
    {
        private readonly ICategoriaRepository _repo;
        public CategoriaConsoleHandler(ICategoriaRepository repo) => _repo = repo;
        // Listar todas las categorías
        public async Task ListarAsync()
        {
            var items = await _repo.GetAllAsync();
            Console.WriteLine("Id | Nombre | Descripcion | Estado");
            foreach (var c in items)
                Console.WriteLine($"{c.Id_Categoria} | {c.Nombre} | {c.Descripcion} | {c.Estado}");
        }

        public async Task AgregarAsync(Categoria c)
        {
            _ = await _repo.AddAsync(c);
            Console.WriteLine("Categoría agregada.");
        }

        public async Task ActualizarAsync(int id, Categoria c)
        {
            c.Id_Categoria = id;
            var ok = await _repo.UpdateAsync(c);
            Console.WriteLine(ok ? "Categoría actualizada." : "No se pudo actualizar.");
        }

        public async Task EliminarAsync(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            Console.WriteLine(ok ? "Categoría eliminada." : "No se pudo eliminar.");
        }
    }
}
