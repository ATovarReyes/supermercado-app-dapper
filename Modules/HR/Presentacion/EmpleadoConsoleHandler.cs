using SupermercadoCRUD.Modules.HR.Dominio;
using SupermercadoCRUD.Modules.HR.Aplicacion;

namespace SupermercadoCRUD.Modules.HR.Presentacion
{
    public class EmpleadoConsoleHandler
    {
        private readonly IEmpleadoRepository _repo;
        public EmpleadoConsoleHandler(IEmpleadoRepository repo) => _repo = repo;

        public async Task ListarAsync()
        {
            var items = await _repo.GetAllAsync();
            Console.WriteLine("Id | Nombre | Documento | Cargo | Telefono | Correo | Fecha_Contratacion | Salario | Estado");
            foreach (var e in items)
                Console.WriteLine($"{e.Id_Empleado} | {e.Nombre} | {e.Documento} | {e.Cargo} | {e.Telefono} | {e.Correo} | {e.Fecha_Contratacion:yyyy-MM-dd} | {e.Salario} | {e.Estado}");
        }

        public async Task AgregarAsync(Empleado e)
        {
            _ = await _repo.AddAsync(e);
            Console.WriteLine("Empleado agregado.");
        }

        public async Task ActualizarAsync(int id, Empleado e)
        {
            e.Id_Empleado = id; // el id va en la entidad
            var ok = await _repo.UpdateAsync(e);
            Console.WriteLine(ok ? "Empleado actualizado." : "No se pudo actualizar.");
        }

        public async Task EliminarAsync(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            Console.WriteLine(ok ? "Empleado eliminado." : "No se pudo eliminar.");
        }
    }
}
