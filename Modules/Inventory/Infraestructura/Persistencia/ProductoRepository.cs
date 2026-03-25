using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.Inventory.Aplicacion;
using SupermercadoCRUD.Modules.Inventory.Dominio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.Inventory.Infraestructura.Persistencia
{
    public class ProductoRepository : IProductoRepository
    {

       public async Task<IReadOnlyList<Producto>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_producto   AS Id_Producto,
                    nombre        AS Nombre,
                    descripcion   AS Descripcion,
                    precio        AS Precio,
                    stock         AS Stock,
                    id_categoria  AS Id_Categoria,
                    id_proveedor  AS Id_Proveedor,
                    fecha_ingreso AS Fecha_Ingreso,
                    estado        AS Estado
                FROM Producto;";
            var items = await c.QueryAsync<Producto>(sql);
            return items.ToList();
        }


        public async Task<Producto?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_producto   AS Id_Producto,
                        nombre        AS Nombre,
                        descripcion   AS Descripcion,
                        precio        AS Precio,
                        stock         AS Stock,
                        id_categoria  AS IdCategoria,
                        id_proveedor  AS IdProveedor,
                        fecha_ingreso AS FechaIngreso,
                        estado        AS Estado
                FROM Producto WHERE id_producto=@Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Producto>(sql, new { Id = id });
        }

        public async Task<Producto> AddAsync(Producto entity)
        {
            const string sql = @"
                INSERT INTO Producto (nombre, descripcion, precio, stock, id_categoria, id_proveedor, fecha_ingreso, estado)
                VALUES (@Nombre, @Descripcion, @Precio, @Stock, @IdCategoria, @IdProveedor, @FechaIngreso, @Estado);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var id = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Producto = (int)id;
            return entity;
        }

        public async Task<bool> UpdateAsync(Producto entity)
        {
            const string sql = @"
                UPDATE Producto
                SET nombre=@Nombre, descripcion=@Descripcion, precio=@Precio, stock=@Stock,
                    id_categoria=@IdCategoria, id_proveedor=@IdProveedor, fecha_ingreso=@FechaIngreso, estado=@Estado
                WHERE id_producto=@Id_Producto;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Producto WHERE id_producto=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Producto WHERE id_producto=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Producto;");
        }

        public Task<IEnumerable<Producto>> FindAsync(System.Func<Producto, bool> predicate)
            => Task.FromResult<IEnumerable<Producto>>(System.Array.Empty<Producto>());
    }
}
