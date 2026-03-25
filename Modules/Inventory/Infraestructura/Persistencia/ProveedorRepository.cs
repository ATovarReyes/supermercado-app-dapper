using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.Inventory.Aplicacion;
using SupermercadoCRUD.Modules.Inventory.Dominio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.Inventory.Infraestructura.Persistencia
{
    public class ProveedorRepository : IProveedorRepository
    {

        public async Task<IReadOnlyList<Proveedor>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_proveedor AS Id_Proveedor,
                    nombre       AS Nombre,
                    contacto     AS Contacto,
                    telefono     AS Telefono,
                    correo       AS Correo,
                    direccion    AS Direccion,
                    estado       AS Estado
                FROM Proveedor;";
            var items = await c.QueryAsync<Proveedor>(sql);
            return items.ToList();
        }


        public async Task<Proveedor?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_proveedor AS Id_Proveedor,
                        nombre       AS Nombre,
                        contacto     AS Contacto,
                        telefono     AS Telefono,
                        correo       AS Correo,
                        direccion    AS Direccion,
                        estado       AS Estado
                FROM Proveedor WHERE id_proveedor=@Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Proveedor>(sql, new { Id = id });
        }

        public async Task<Proveedor> AddAsync(Proveedor entity)
        {
            const string sql = @"
                INSERT INTO Proveedor (nombre, contacto, telefono, correo, direccion, estado)
                VALUES (@Nombre, @Contacto, @Telefono, @Correo, @Direccion, @Estado);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var id = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Proveedor = (int)id;
            return entity;
        }

        public async Task<bool> UpdateAsync(Proveedor entity)
        {
            const string sql = @"
                UPDATE Proveedor
                SET nombre=@Nombre, contacto=@Contacto, telefono=@Telefono, correo=@Correo, direccion=@Direccion, estado=@Estado
                WHERE id_proveedor=@Id_Proveedor;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Proveedor WHERE id_proveedor=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Proveedor WHERE id_proveedor=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Proveedor;");
        }

        public Task<IEnumerable<Proveedor>> FindAsync(System.Func<Proveedor, bool> predicate)
            => Task.FromResult<IEnumerable<Proveedor>>(System.Array.Empty<Proveedor>());
    }
}

