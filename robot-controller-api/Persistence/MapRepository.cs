using Npgsql;
using System.Collections.Generic;
using System.Linq;
using robot_controller_api;

namespace robot_controller_api.Persistence
{
    public class MapRepository : IMapDataAccess, IRepository
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=aarya;Database=sit331";
        private IRepository _repo => this;

        public List<Map> GetMaps()
        {
            return _repo.ExecuteReader<Map>("SELECT * FROM map");
        }

        public Map? GetMapById(int id)
        {
            var result = _repo.ExecuteReader<Map>("SELECT * FROM map WHERE id=@id", new NpgsqlParameter[] { new("id", id) });
            return result.FirstOrDefault();
        }

        public int AddMap(Map map)
        {
            var sql = "INSERT INTO map (columns, rows, name, description) VALUES (@columns, @rows, @name, @description) RETURNING id";
            var parameters = new NpgsqlParameter[] {
                new("columns", map.Columns),
                new("rows", map.Rows),
                new("name", map.Name),
                new("description", (object?)map.Description ?? System.DBNull.Value)
            };
            var result = _repo.ExecuteReader<Map>(sql, parameters);
            return result.FirstOrDefault()?.Id ?? 0;
        }

        public bool UpdateMap(int id, Map map)
        {
            var sql = "UPDATE map SET columns=@columns, rows=@rows, name=@name, description=@description WHERE id=@id RETURNING *";
            var parameters = new NpgsqlParameter[] {
                new("id", id),
                new("columns", map.Columns),
                new("rows", map.Rows),
                new("name", map.Name),
                new("description", (object?)map.Description ?? System.DBNull.Value)
            };
            var result = _repo.ExecuteReader<Map>(sql, parameters);
            return result.Any();
        }

        public bool DeleteMap(int id)
        {
            var sql = "DELETE FROM map WHERE id=@id RETURNING id";
            var parameters = new NpgsqlParameter[] { new("id", id) };
            var result = _repo.ExecuteReader<Map>(sql, parameters);
            return result.Any();
        }

        public List<T> ExecuteReader<T>(string sqlCommand, NpgsqlParameter[] dbParams = null) where T : class, new()
        {
            var entities = new List<T>();
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(sqlCommand, conn);
            if (dbParams is not null)
            {
                cmd.Parameters.AddRange(dbParams.Where(x => x.Value is not null).ToArray());
            }
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var entity = new T();
                dr.MapTo(entity);
                entities.Add(entity);
            }
            return entities;
        }
    }
}
