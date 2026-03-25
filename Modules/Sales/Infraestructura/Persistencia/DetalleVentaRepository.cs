using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.Sales.Aplicacion;
using SupermercadoCRUD.Modules.Sales.Dominio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.Sales.Infraestructura.Persistencia
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {


        public async Task<IReadOnlyList<Detalle_Venta>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_detalle      AS Id_Detalle,
                    id_venta        AS Id_Venta,
                    id_producto     AS Id_Producto,
                    cantidad        AS Cantidad,
                    precio_unitario AS Precio_Unitario,
                    subtotal        AS Subtotal
                FROM Detalle_Venta;";
            var items = await c.QueryAsync<Detalle_Venta>(sql);
            return items.ToList();
        }


        public async Task<Detalle_Venta?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_detalle      AS Id_Detalle,
                        id_venta        AS IdVenta,
                        id_producto     AS IdProducto,
                        cantidad        AS Cantidad,
                        precio_unitario AS PrecioUnitario,
                        subtotal        AS Subtotal
                FROM Detalle_Venta WHERE id_detalle=@Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Detalle_Venta>(sql, new { Id = id });
        }

        public async Task<Detalle_Venta> AddAsync(Detalle_Venta entity)
        {
            const string sql = @"
                INSERT INTO Detalle_Venta (id_venta, id_producto, cantidad, precio_unitario, subtotal)
                VALUES (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario, @Subtotal);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var id = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Detalle = (int)id;
            return entity;
        }

        public async Task<bool> UpdateAsync(Detalle_Venta entity)
        {
            const string sql = @"
                UPDATE Detalle_Venta
                SET id_venta=@IdVenta, id_producto=@IdProducto, cantidad=@Cantidad,
                    precio_unitario=@PrecioUnitario, subtotal=@Subtotal
                WHERE id_detalle=@Id_Detalle;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Detalle_Venta WHERE id_detalle=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Detalle_Venta WHERE id_detalle=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Detalle_Venta;");
        }

        public Task<IEnumerable<Detalle_Venta>> FindAsync(System.Func<Detalle_Venta, bool> predicate)
            => Task.FromResult<IEnumerable<Detalle_Venta>>(System.Array.Empty<Detalle_Venta>());
    }
}

