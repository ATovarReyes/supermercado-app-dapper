using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.Inventory.Aplicacion;
using SupermercadoCRUD.Modules.Inventory.Dominio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.Inventory.Infraestructura.Persistencia
{
    public class CategoriaRepository : ICategoriaRepository
    {

        public async Task<IReadOnlyList<Categoria>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_categoria  AS Id_Categoria,
                    nombre        AS Nombre,
                    descripcion   AS Descripcion,
                    estado        AS Estado
                FROM Categoria;";
            var items = await c.QueryAsync<Categoria>(sql);
            return items.ToList();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_categoria AS Id_Categoria,
                        nombre       AS Nombre,
                        descripcion  AS Descripcion,
                        estado       AS Estado
                FROM Categoria WHERE id_categoria=@Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Categoria>(sql, new { Id = id });
        }

        public async Task<Categoria> AddAsync(Categoria entity)
        {
            const string sql = @"
                INSERT INTO Categoria (nombre, descripcion, estado)
                VALUES (@Nombre, @Descripcion, @Estado);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var id = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Categoria = (int)id;
            return entity;
        }

        public async Task<bool> UpdateAsync(Categoria entity)
        {
            const string sql = @"
                UPDATE Categoria
                SET nombre=@Nombre, descripcion=@Descripcion, estado=@Estado
                WHERE id_categoria=@Id_Categoria;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Categoria WHERE id_categoria=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Categoria WHERE id_categoria=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Categoria;");
        }

        public Task<IEnumerable<Categoria>> FindAsync(System.Func<Categoria, bool> predicate)
            => Task.FromResult<IEnumerable<Categoria>>(System.Array.Empty<Categoria>());
    }
}

