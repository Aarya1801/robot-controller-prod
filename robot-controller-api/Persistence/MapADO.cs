using Npgsql;
using System.Collections.Generic;
using System;
using robot_controller_api;

namespace robot_controller_api.Persistence
{
    public class MapADO : IMapDataAccess
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=aarya;Database=sit331";

        public List<Map> GetMaps()
        {
            var maps = new List<Map>();
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, columns, rows, '' AS name, NULL AS description, NOW() AS createddate, NOW() AS modifieddate FROM map", conn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var map = new Map
                {
                    Id = dr.GetInt32(0),
                    Columns = dr.GetInt32(1),
                    Rows = dr.GetInt32(2),
                    Name = dr.GetString(3),
                    Description = dr.IsDBNull(4) ? null : dr.GetString(4),
                    CreatedDate = dr.GetDateTime(5),
                    ModifiedDate = dr.GetDateTime(6)
                };
                maps.Add(map);
            }
            return maps;
        }

        public Map? GetMapById(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, columns, rows, '' AS name, NULL AS description, NOW() AS createddate, NOW() AS modifieddate FROM map WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Map
                {
                    Id = dr.GetInt32(0),
                    Columns = dr.GetInt32(1),
                    Rows = dr.GetInt32(2),
                    Name = dr.GetString(3),
                    Description = dr.IsDBNull(4) ? null : dr.GetString(4),
                    CreatedDate = dr.GetDateTime(5),
                    ModifiedDate = dr.GetDateTime(6)
                };
            }
            return null;
        }

        public int AddMap(Map map)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"INSERT INTO map (columns, rows) VALUES (@columns, @rows) RETURNING id", conn);
            cmd.Parameters.AddWithValue("@columns", map.Columns);
            cmd.Parameters.AddWithValue("@rows", map.Rows);
            return (int)cmd.ExecuteScalar();
        }

        public bool UpdateMap(int id, Map map)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"UPDATE map SET columns = @columns, rows = @rows WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@columns", map.Columns);
            cmd.Parameters.AddWithValue("@rows", map.Rows);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteMap(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM map WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
