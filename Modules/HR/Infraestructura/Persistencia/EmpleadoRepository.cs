using Dapper;
using SupermercadoCRUD.Infraestructura;
using SupermercadoCRUD.Modules.HR.Aplicacion;
using SupermercadoCRUD.Modules.HR.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermercadoCRUD.Modules.HR.Infraestructura.Persistencia
{
    public class EmpleadoRepository : IEmpleadoRepository
    {

        public async Task<IReadOnlyList<Empleado>> GetAllAsync()
        {
            using var c = SqliteConnectionFactory.CreateOpenConnection();
            const string sql = @"
                SELECT id_empleado        AS Id_Empleado,
                    nombre             AS Nombre,
                    documento          AS Documento,
                    cargo              AS Cargo,
                    telefono           AS Telefono,
                    correo             AS Correo,
                    fecha_contratacion AS Fecha_Contratacion,
                    salario            AS Salario,
                    estado             AS Estado
                FROM Empleado;";
            var items = await c.QueryAsync<Empleado>(sql);
            return items.ToList();
        }


        public async Task<Empleado?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT  id_empleado       AS Id_Empleado,
                        nombre            AS Nombre,
                        documento         AS Documento,
                        cargo             AS Cargo,
                        telefono          AS Telefono,
                        correo            AS Correo,
                        fecha_contratacion AS FechaContratacion,
                        salario           AS Salario,
                        estado            AS Estado
                FROM Empleado
                WHERE id_empleado=@Id;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.QueryFirstOrDefaultAsync<Empleado>(sql, new { Id = id });
        }

        public async Task<Empleado> AddAsync(Empleado entity)
        {
            const string sql = @"
                INSERT INTO Empleado (nombre, documento, cargo, telefono, correo, fecha_contratacion, salario, estado)
                VALUES (@Nombre, @Documento, @Cargo, @Telefono, @Correo, @FechaContratacion, @Salario, @Estado);
                SELECT last_insert_rowid();";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var newId = await cn.ExecuteScalarAsync<long>(sql, entity);
            entity.Id_Empleado = (int)newId;
            return entity;
        }

        public async Task<bool> UpdateAsync(Empleado entity)
        {
            const string sql = @"
                UPDATE Empleado
                SET nombre=@Nombre, documento=@Documento, cargo=@Cargo, telefono=@Telefono, correo=@Correo,
                    fecha_contratacion=@FechaContratacion, salario=@Salario, estado=@Estado
                WHERE id_empleado=@Id_Empleado;";
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var rows = await cn.ExecuteAsync("DELETE FROM Empleado WHERE id_empleado=@Id;", new { Id = id });
            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            var v = await cn.ExecuteScalarAsync<int?>("SELECT 1 FROM Empleado WHERE id_empleado=@Id;", new { Id = id });
            return v.HasValue;
        }

        public async Task<int> CountAsync()
        {
            using var cn = SqliteConnectionFactory.CreateOpenConnection();
            return await cn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Empleado;");
        }

        public Task<IEnumerable<Empleado>> FindAsync(Func<Empleado, bool> predicate)
            => Task.FromResult<IEnumerable<Empleado>>(Array.Empty<Empleado>());
    }
}

