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
        /// <summary>
        /// Gets all robot commands.
        /// </summary>
        /// <returns>List of all robot commands.</returns>
        [HttpGet()]
        public ActionResult<IEnumerable<RobotCommand>> GetAllRobotCommands()
        {
            return Ok(Persistence.RobotCommandDataAccess.GetRobotCommands());
        }

        /// <summary>
        /// Gets only move commands.
        /// </summary>
        /// <returns>List of move commands.</returns>
        [HttpGet("move")]
        public ActionResult<IEnumerable<RobotCommand>> GetMoveCommandsOnly()
        {
            var all = Persistence.RobotCommandDataAccess.GetRobotCommands();
            return Ok(all.Where(cmd => cmd.IsMoveCommand));
        }

        /// <summary>
        /// Gets a robot command by its ID.
        /// </summary>
        /// <param name="id">The ID of the robot command.</param>
        /// <returns>The robot command with the specified ID.</returns>
        /// <response code="404">If the robot command is not found.</response>
        [HttpGet("{id}", Name = "GetRobotCommand")]
        public IActionResult GetRobotCommandById(int id)
        {
            var command = Persistence.RobotCommandDataAccess.GetRobotCommandById(id);
            if (command == null)
                return NotFound();
            return Ok(command);
        }

        /// <summary>
        /// Creates a new robot command.
        /// </summary>
        /// <param name="newCommand">A new robot command from the HTTP request.</param>
        /// <returns>The newly created robot command.</returns>
        /// <remarks>
        /// Sample request:
        ///
        /// POST /api/robot-commands
        /// {
        ///   "name": "DANCE",
        ///   "isMoveCommand": true,
        ///   "description": "Salsa on the Moon"
        /// }
        /// </remarks>
        /// <response code="201">Returns the newly created robot command</response>
        /// <response code="400">If the robot command is null</response>
        /// <response code="409">If a robot command with the same name already exists.</response>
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

        /// <summary>
        /// Updates an existing robot command.
        /// </summary>
        /// <param name="id">The ID of the robot command to update.</param>
        /// <param name="updatedCommand">The updated robot command object.</param>
        /// <response code="204">If the update is successful.</response>
        /// <response code="400">If the request body is invalid.</response>
        /// <response code="404">If the robot command is not found.</response>
        /// <response code="409">If a robot command with the same name already exists.</response>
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

        /// <summary>
        /// Deletes a robot command by its ID.
        /// </summary>
        /// <param name="id">The ID of the robot command to delete.</param>
        /// <response code="204">If the deletion is successful.</response>
        /// <response code="404">If the robot command is not found.</response>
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
