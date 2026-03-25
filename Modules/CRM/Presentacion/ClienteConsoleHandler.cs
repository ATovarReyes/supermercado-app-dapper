using SupermercadoCRUD.Modules.CRM.Dominio;
using SupermercadoCRUD.Modules.CRM.Aplicacion;

namespace SupermercadoCRUD.Modules.CRM.Presentacion
{
    public class ClienteConsoleHandler
    {
        private readonly IClienteRepository _repo;
        public ClienteConsoleHandler(IClienteRepository repo) => _repo = repo;
        // Listar todos los clientes    
        public async Task ListarAsync()
        {
            var items = await _repo.GetAllAsync();
            Console.WriteLine("Id | Nombre | Documento | Telefono | Direccion | Correo | Fecha_Registro | Estado");
            foreach (var c in items)
                Console.WriteLine($"{c.Id_Cliente} | {c.Nombre} | {c.Documento} | {c.Telefono} | {c.Direccion} | {c.Correo} | {c.Fecha_Registro:yyyy-MM-dd} | {c.Estado}");
        }

        public async Task AgregarAsync(Cliente c)
        {
            _ = await _repo.AddAsync(c);
            Console.WriteLine("Cliente agregado.");
        }

        public async Task ActualizarAsync(int id, Cliente c)
        {
            c.Id_Cliente = id;
            var ok = await _repo.UpdateAsync(c);
            Console.WriteLine(ok ? "Cliente actualizado." : "No se pudo actualizar.");
        }

        public async Task EliminarAsync(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            Console.WriteLine(ok ? "Cliente eliminado." : "No se pudo eliminar.");
        }
    }
}
