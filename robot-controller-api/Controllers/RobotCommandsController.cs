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
        [HttpGet()]
        public ActionResult<IEnumerable<RobotCommand>> GetAllRobotCommands()
        {
            return Ok(Persistence.RobotCommandDataAccess.GetRobotCommands());
        }

        [HttpGet("move")]
        public ActionResult<IEnumerable<RobotCommand>> GetMoveCommandsOnly()
        {
            var all = Persistence.RobotCommandDataAccess.GetRobotCommands();
            return Ok(all.Where(cmd => cmd.IsMoveCommand));
        }

        [HttpGet("{id}", Name = "GetRobotCommand")]
        public IActionResult GetRobotCommandById(int id)
        {
            var command = Persistence.RobotCommandDataAccess.GetRobotCommandById(id);
            if (command == null)
                return NotFound();
            return Ok(command);
        }

        [HttpPost()]
        public IActionResult AddRobotCommand([FromBody] RobotCommand newCommand)
        {
            if (newCommand == null)
                return BadRequest();

            // Check for name conflict
            var all = Persistence.RobotCommandDataAccess.GetRobotCommands();
            if (all.Any(c => c.Name.Equals(newCommand.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            newCommand.CreatedDate = DateTime.Now;
            newCommand.ModifiedDate = DateTime.Now;
            int newId = Persistence.RobotCommandDataAccess.AddRobotCommand(newCommand);
            var created = Persistence.RobotCommandDataAccess.GetRobotCommandById(newId);
            return CreatedAtRoute("GetRobotCommand", new { id = newId }, created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRobotCommand(int id, [FromBody] RobotCommand updatedCommand)
        {
            if (updatedCommand == null)
                return BadRequest();

            var existing = Persistence.RobotCommandDataAccess.GetRobotCommandById(id);
            if (existing == null)
                return NotFound();

            // Check for name conflict (ignore self)
            var all = Persistence.RobotCommandDataAccess.GetRobotCommands();
            if (all.Any(c => c.Id != id && c.Name.Equals(updatedCommand.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            updatedCommand.Id = id;
            updatedCommand.CreatedDate = existing.CreatedDate;
            updatedCommand.ModifiedDate = DateTime.Now;
            bool updated = Persistence.RobotCommandDataAccess.UpdateRobotCommand(id, updatedCommand);
            if (!updated)
                return StatusCode(500);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRobotCommand(int id)
        {
            var existing = Persistence.RobotCommandDataAccess.GetRobotCommandById(id);
            if (existing == null)
                return NotFound();
            bool deleted = Persistence.RobotCommandDataAccess.DeleteRobotCommand(id);
            if (!deleted)
                return StatusCode(500);
            return NoContent();
        }
    }
}
