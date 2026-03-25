using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.CRM.Aplicacion;
using SupermercadoCRUD.Modules.CRM.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.CRM.Infraestructura.Persistencia
{
    public class ClienteRepository : IClienteRepository
    {


        public async Task<IReadOnlyList<Cliente>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_cliente     AS Id_Cliente,
                    nombre         AS Nombre,
                    documento      AS Documento,
                    telefono       AS Telefono,
                    direccion      AS Direccion,
                    correo         AS Correo,
                    fecha_registro AS Fecha_Registro,
                    estado         AS Estado
                FROM Cliente;";
            var items = await c.QueryAsync<Cliente>(sql);
            return items.ToList();
        }


        public async Task<Cliente?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_cliente   AS Id_Cliente,
                        nombre       AS Nombre,
                        documento    AS Documento,
                        telefono     AS Telefono,
                        direccion    AS Direccion,
                        correo       AS Correo,
                        fecha_registro AS FechaRegistro,
                        estado       AS Estado
                FROM Cliente
                WHERE id_cliente = @Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Cliente>(sql, new { Id = id });
        }

        public async Task<Cliente> AddAsync(Cliente entity)
        {
            const string sql = @"
                INSERT INTO Cliente (nombre, documento, telefono, direccion, correo, fecha_registro, estado)
                VALUES (@Nombre, @Documento, @Telefono, @Direccion, @Correo, @FechaRegistro, @Estado);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var newId = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Cliente = (int)newId;
            return entity;
        }

        public async Task<bool> UpdateAsync(Cliente entity)
        {
            const string sql = @"
                UPDATE Cliente
                SET nombre=@Nombre, documento=@Documento, telefono=@Telefono,
                    direccion=@Direccion, correo=@Correo, fecha_registro=@FechaRegistro, estado=@Estado
                WHERE id_cliente=@Id_Cliente;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Cliente WHERE id_cliente=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Cliente WHERE id_cliente=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Cliente;");
        }

        public Task<IEnumerable<Cliente>> FindAsync(Func<Cliente, bool> predicate)
            => Task.FromResult<IEnumerable<Cliente>>(Array.Empty<Cliente>());
    }
}


