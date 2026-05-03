using Npgsql;
using System.Collections.Generic;
using System.Linq;
using robot_controller_api;

namespace robot_controller_api.Persistence
{
    public class RobotCommandRepository : IRobotCommandDataAccess, IRepository
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=aarya;Database=sit331";
        private IRepository _repo => this;

        public List<RobotCommand> GetRobotCommands()
        {
            return _repo.ExecuteReader<RobotCommand>("SELECT * FROM robotcommand");
        }

        public RobotCommand? GetRobotCommandById(int id)
        {
            var result = _repo.ExecuteReader<RobotCommand>("SELECT * FROM robotcommand WHERE id=@id", new NpgsqlParameter[] { new("id", id) });
            return result.FirstOrDefault();
        }

        public int AddRobotCommand(RobotCommand command)
        {
            var sql = "INSERT INTO robotcommand (\"Name\", description, ismovecommand, createddate, modifieddate) VALUES (@name, @description, @ismovecommand, @createddate, @modifieddate) RETURNING id";
            var parameters = new NpgsqlParameter[] {
                new("name", command.Name),
                new("description", (object?)command.Description ?? System.DBNull.Value),
                new("ismovecommand", command.IsMoveCommand),
                new("createddate", command.CreatedDate),
                new("modifieddate", command.ModifiedDate)
            };
            var result = _repo.ExecuteReader<RobotCommand>(sql, parameters);
            return result.FirstOrDefault()?.Id ?? 0;
        }

        public bool UpdateRobotCommand(int id, RobotCommand command)
        {
            var sql = "UPDATE robotcommand SET \"Name\"=@name, description=@description, ismovecommand=@ismovecommand, createddate=@createddate, modifieddate=@modifieddate WHERE id=@id RETURNING *";
            var parameters = new NpgsqlParameter[] {
                new("id", id),
                new("name", command.Name),
                new("description", (object?)command.Description ?? System.DBNull.Value),
                new("ismovecommand", command.IsMoveCommand),
                new("createddate", command.CreatedDate),
                new("modifieddate", command.ModifiedDate)
            };
            var result = _repo.ExecuteReader<RobotCommand>(sql, parameters);
            return result.Any();
        }

        public bool DeleteRobotCommand(int id)
        {
            var sql = "DELETE FROM robotcommand WHERE id=@id RETURNING id";
            var parameters = new NpgsqlParameter[] { new("id", id) };
            var result = _repo.ExecuteReader<RobotCommand>(sql, parameters);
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
