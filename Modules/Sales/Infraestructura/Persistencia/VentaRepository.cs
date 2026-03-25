using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.Sales.Aplicacion;
using SupermercadoCRUD.Modules.Sales.Dominio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.Sales.Infraestructura.Persistencia
{
    public class VentaRepositorio : IVentaRepository
    {

        public async Task<IReadOnlyList<Venta>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_venta     AS Id_Venta,
                    fecha_venta  AS Fecha_Venta,
                    id_cliente   AS Id_Cliente,
                    id_empleado  AS Id_Empleado,
                    total        AS Total,
                    metodo_pago  AS Metodo_Pago,
                    estado       AS Estado
                FROM Venta;";
            var items = await c.QueryAsync<Venta>(sql);
            return items.ToList();
        }


        public async Task<Venta?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_venta     AS Id_Venta,
                        fecha_venta  AS FechaVenta,
                        id_cliente   AS IdCliente,
                        id_empleado  AS IdEmpleado,
                        total        AS Total,
                        metodo_pago  AS MetodoPago,
                        estado       AS Estado
                FROM Venta WHERE id_venta=@Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Venta>(sql, new { Id = id });
        }

        public async Task<Venta> AddAsync(Venta entity)
        {
            const string sql = @"
                INSERT INTO Venta (fecha_venta, id_cliente, id_empleado, total, metodo_pago, estado)
                VALUES (@FechaVenta, @IdCliente, @IdEmpleado, @Total, @MetodoPago, @Estado);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var id = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Venta = (int)id;
            return entity;
        }

        public async Task<bool> UpdateAsync(Venta entity)
        {
            const string sql = @"
                UPDATE Venta
                SET fecha_venta=@FechaVenta, id_cliente=@IdCliente, id_empleado=@IdEmpleado,
                    total=@Total, metodo_pago=@MetodoPago, estado=@Estado
                WHERE id_venta=@Id_Venta;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Venta WHERE id_venta=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Venta WHERE id_venta=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Venta;");
        }

        public Task<IEnumerable<Venta>> FindAsync(System.Func<Venta, bool> predicate)
            => Task.FromResult<IEnumerable<Venta>>(System.Array.Empty<Venta>());
    }
}

