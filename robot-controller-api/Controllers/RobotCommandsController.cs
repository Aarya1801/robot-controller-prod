using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/robot-commands")]
    public class RobotCommandsController : ControllerBase
    {
        private static readonly List<RobotCommand> _commands = new List<RobotCommand>
        {
            new RobotCommand(1, "LEFT", true, DateTime.Now, DateTime.Now, "Turn left"),
            new RobotCommand(2, "RIGHT", true, DateTime.Now, DateTime.Now, "Turn right"),
            new RobotCommand(3, "MOVE", true, DateTime.Now, DateTime.Now, "Move forward"),
            new RobotCommand(4, "PLACE", false, DateTime.Now, DateTime.Now, "Place robot on map"),
            new RobotCommand(5, "REPORT", false, DateTime.Now, DateTime.Now, "Report position")
        };

        [HttpGet()]
        public IEnumerable<RobotCommand> GetAllRobotCommands() => _commands;

        [HttpGet("move")]
        public IEnumerable<RobotCommand> GetMoveCommandsOnly() =>
            _commands.Where(cmd => cmd.IsMoveCommand);

        [HttpGet("{id}", Name = "GetRobotCommand")]
        public IActionResult GetRobotCommandById(int id)
        {
            var command = _commands.FirstOrDefault(c => c.Id == id);
            if (command == null)
                return NotFound();
            return Ok(command);
        }

        [HttpPost()]
        public IActionResult AddRobotCommand([FromBody] RobotCommand newCommand)
        {
            if (newCommand == null)
                return BadRequest();

            if (_commands.Any(c => c.Name.Equals(newCommand.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            int newId = _commands.Any() ? _commands.Max(c => c.Id) + 1 : 1;
            var command = new RobotCommand(
                newId,
                newCommand.Name,
                newCommand.IsMoveCommand,
                DateTime.Now,
                DateTime.Now,
                newCommand.Description
            );
            _commands.Add(command);
            return CreatedAtRoute("GetRobotCommand", new { id = command.Id }, command);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRobotCommand(int id, [FromBody] RobotCommand updatedCommand)
        {
            var command = _commands.FirstOrDefault(c => c.Id == id);
            if (command == null)
                return NotFound();

            if (updatedCommand == null)
                return BadRequest();

            // Check for name conflict (ignore self)
            if (_commands.Any(c => c.Id != id && c.Name.Equals(updatedCommand.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            command.Name = updatedCommand.Name;
            command.Description = updatedCommand.Description;
            command.IsMoveCommand = updatedCommand.IsMoveCommand;
            command.ModifiedDate = DateTime.Now;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRobotCommand(int id)
        {
            var command = _commands.FirstOrDefault(c => c.Id == id);
            if (command == null)
                return NotFound();
            _commands.Remove(command);
            return NoContent();
        }
    }
}
