using Npgsql;
using System.Collections.Generic;
using System;
using robot_controller_api;

namespace robot_controller_api.Persistence
{
    public class RobotCommandADO : IRobotCommandDataAccess
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=aarya;Database=sit331";

        public List<RobotCommand> GetRobotCommands()
        {
            var robotCommands = new List<RobotCommand>();
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, \"Name\", description, ismovecommand, createddate, modifieddate FROM robotcommand", conn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var robotCommand = new RobotCommand
                {
                    Id = dr.GetInt32(0),
                    Name = dr.GetString(1),
                    Description = dr.IsDBNull(2) ? null : dr.GetString(2),
                    IsMoveCommand = dr.GetBoolean(3),
                    CreatedDate = dr.GetDateTime(4),
                    ModifiedDate = dr.GetDateTime(5)
                };
                robotCommands.Add(robotCommand);
            }
            return robotCommands;
        }

        public RobotCommand? GetRobotCommandById(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, \"Name\", description, ismovecommand, createddate, modifieddate FROM robotcommand WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new RobotCommand
                {
                    Id = dr.GetInt32(0),
                    Name = dr.GetString(1),
                    Description = dr.IsDBNull(2) ? null : dr.GetString(2),
                    IsMoveCommand = dr.GetBoolean(3),
                    CreatedDate = dr.GetDateTime(4),
                    ModifiedDate = dr.GetDateTime(5)
                };
            }
            return null;
        }

        public int AddRobotCommand(RobotCommand command)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO robotcommand (\"Name\", description, ismovecommand, createddate, modifieddate) VALUES (@name, @description, @ismovecommand, @createddate, @modifieddate) RETURNING id", conn);
            cmd.Parameters.AddWithValue("@name", command.Name);
            cmd.Parameters.AddWithValue("@description", (object?)command.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ismovecommand", command.IsMoveCommand);
            cmd.Parameters.AddWithValue("@createddate", command.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", command.ModifiedDate);
            return (int)cmd.ExecuteScalar();
        }

        public bool UpdateRobotCommand(int id, RobotCommand command)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE robotcommand SET \"Name\" = @name, description = @description, ismovecommand = @ismovecommand, createddate = @createddate, modifieddate = @modifieddate WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", command.Name);
            cmd.Parameters.AddWithValue("@description", (object?)command.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ismovecommand", command.IsMoveCommand);
            cmd.Parameters.AddWithValue("@createddate", command.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", command.ModifiedDate);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteRobotCommand(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM robotcommand WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
