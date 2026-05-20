using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using robot_controller_api.Models;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/robot-commands")]
    public class RobotCommandsController : ControllerBase
    {
        private readonly Persistence.IRobotCommandDataAccess _robotCommandDataAccess;

        public RobotCommandsController(Persistence.IRobotCommandDataAccess robotCommandDataAccess)
        {
            _robotCommandDataAccess = robotCommandDataAccess;
        }
        /// <summary>
        /// Gets all robot commands.
        /// </summary>
        /// <returns>List of all robot commands.</returns>
        [HttpGet()]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "UserOnly")]
        public ActionResult<IEnumerable<RobotCommand>> GetAllRobotCommands()
        {
            return Ok(_robotCommandDataAccess.GetRobotCommands());
        }

        /// <summary>
        /// Gets only move commands.
        /// </summary>
        /// <returns>List of move commands.</returns>
        [HttpGet("move")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "UserOnly")]
        public ActionResult<IEnumerable<RobotCommand>> GetMoveCommandsOnly()
        {
            var all = _robotCommandDataAccess.GetRobotCommands();
            return Ok(all.Where(cmd => cmd.IsMoveCommand));
        }

        /// <summary>
        /// Gets a robot command by its ID.
        /// </summary>
        /// <param name="id">The ID of the robot command.</param>
        /// <returns>The robot command with the specified ID.</returns>
        /// <response code="404">If the robot command is not found.</response>
        [HttpGet("{id}", Name = "GetRobotCommand")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "UserOnly")]
        public IActionResult GetRobotCommandById(int id)
        {
            var command = _robotCommandDataAccess.GetRobotCommandById(id);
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
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "AdminOnly")]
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
        public IActionResult AddRobotCommand([FromBody] RobotCommandCreateDto newCommandDto)
        {
            if (newCommandDto == null)
                return BadRequest();

            // Check for name conflict
            var all = _robotCommandDataAccess.GetRobotCommands();
            if (all.Any(c => c.Name.Equals(newCommandDto.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            var newCommand = new RobotCommand
            {
                Name = newCommandDto.Name,
                Description = newCommandDto.Description,
                IsMoveCommand = newCommandDto.IsMoveCommand,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };
            int newId = _robotCommandDataAccess.AddRobotCommand(newCommand);
            var created = _robotCommandDataAccess.GetRobotCommandById(newId);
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

            var existing = _robotCommandDataAccess.GetRobotCommandById(id);
            if (existing == null)
                return NotFound();

            // Check for name conflict (ignore self)
            var all = _robotCommandDataAccess.GetRobotCommands();
            if (all.Any(c => c.Id != id && c.Name.Equals(updatedCommand.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            updatedCommand.Id = id;
            updatedCommand.CreatedDate = existing.CreatedDate;
            updatedCommand.ModifiedDate = DateTime.Now;
            bool updated = _robotCommandDataAccess.UpdateRobotCommand(id, updatedCommand);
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
            var deleted = _robotCommandDataAccess.DeleteRobotCommand(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
