using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using robot_controller_api.Models;

namespace robot_controller_api.Persistence
{
    public class RobotCommandEF : IRobotCommandDataAccess
    {
        private readonly RobotContext _context;

        public RobotCommandEF(RobotContext context)
        {
            _context = context;
        }

        public List<RobotCommand> GetRobotCommands()
        {
            return _context.RobotCommands.ToList();
        }

        public RobotCommand? GetRobotCommandById(int id)
        {
            return _context.RobotCommands.FirstOrDefault(rc => rc.Id == id);
        }

        public int AddRobotCommand(RobotCommand command)
        {
            _context.RobotCommands.Add(command);
            _context.SaveChanges();
            return command.Id;
        }

        public bool UpdateRobotCommand(int id, RobotCommand command)
        {
            var existing = _context.RobotCommands.FirstOrDefault(rc => rc.Id == id);
            if (existing == null) return false;
            existing.Name = command.Name;
            existing.Description = command.Description;
            existing.IsMoveCommand = command.IsMoveCommand;
            existing.CreatedDate = command.CreatedDate;
            existing.ModifiedDate = command.ModifiedDate;
            _context.SaveChanges();
            return true;
        }

        public bool DeleteRobotCommand(int id)
        {
            var command = _context.RobotCommands.FirstOrDefault(rc => rc.Id == id);
            if (command == null) return false;
            _context.RobotCommands.Remove(command);
            _context.SaveChanges();
            return true;
        }
    }
}
