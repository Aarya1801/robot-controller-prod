using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using robot_controller_api.Models;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/maps")]
    public class MapsController : ControllerBase
    {
        private readonly Persistence.IMapDataAccess _mapDataAccess;

        public MapsController(Persistence.IMapDataAccess mapDataAccess)
        {
            _mapDataAccess = mapDataAccess;
        }
        /// <summary>
        /// Gets all maps.
        /// </summary>
        /// <returns>List of all maps.</returns>
        [HttpGet()]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "UserOnly")]
        public ActionResult<IEnumerable<Map>> GetAllMaps()
        {
            return Ok(_mapDataAccess.GetMaps());
        }

        /// <summary>
        /// Gets all square maps (where columns == rows).
        /// </summary>
        /// <returns>List of square maps.</returns>
        [HttpGet("square")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "UserOnly")]
        public ActionResult<IEnumerable<Map>> GetSquareMaps()
        {
            var all = _mapDataAccess.GetMaps();
            return Ok(all.Where(map => map.Columns == map.Rows));
        }

        /// <summary>
        /// Gets a map by its ID.
        /// </summary>
        /// <param name="id">The ID of the map.</param>
        /// <returns>The map with the specified ID.</returns>
        /// <response code="404">If the map is not found.</response>
        [HttpGet("{id}", Name = "GetMap")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "UserOnly")]
        public IActionResult GetMapById(int id)
        {
            var map = _mapDataAccess.GetMapById(id);
            if (map == null)
                return NotFound();
            return Ok(map);
        }

        /// <summary>
        /// Creates a new map.
        /// </summary>
        /// <param name="newMap">A new map from the HTTP request.</param>
        /// <returns>The newly created map.</returns>
        /// <remarks>
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "AdminOnly")]
        /// Sample request:
        ///
        /// POST /api/maps
        /// {
        ///   "name": "MoonBase",
        ///   "columns": 5,
        ///   "rows": 5
        /// }
        /// </remarks>
        /// <response code="201">Returns the newly created map</response>
        /// <response code="400">If the map is null</response>
        /// <response code="409">If a map with the same name already exists.</response>
        [HttpPost()]
        public IActionResult AddMap([FromBody] MapCreateDto newMapDto)
        {
            if (newMapDto == null)
                return BadRequest();

            // Check for duplicate by name (case-insensitive)
            var all = _mapDataAccess.GetMaps();
            if (all.Any(m => m.Name != null && m.Name.Equals(newMapDto.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            var newMap = new Map
            {
                Name = newMapDto.Name,
                Description = newMapDto.Description,
                Columns = newMapDto.Columns,
                Rows = newMapDto.Rows
            };
            int newId = _mapDataAccess.AddMap(newMap);
            var created = _mapDataAccess.GetMapById(newId);
            return CreatedAtRoute("GetMap", new { id = newId }, created);
        }

        /// <summary>
        /// Updates an existing map.
        /// </summary>
        /// <param name="id">The ID of the map to update.</param>
        /// <param name="updatedMap">The updated map object.</param>
        /// <response code="204">If the update is successful.</response>
        /// <response code="400">If the request body is invalid.</response>
        /// <response code="404">If the map is not found.</response>
        /// <response code="409">If a map with the same name already exists.</response>
        [HttpPut("{id}")]
        public IActionResult UpdateMap(int id, [FromBody] Map updatedMap)
        {
            if (updatedMap == null)
                return BadRequest();

            var existing = _mapDataAccess.GetMapById(id);
            if (existing == null)
                return NotFound();

            // Check for duplicate by name (ignore self, case-insensitive)
            var all = _mapDataAccess.GetMaps();
            if (all.Any(m => m.Id != id && m.Name != null && m.Name.Equals(updatedMap.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            updatedMap.Id = id;
            bool updated = _mapDataAccess.UpdateMap(id, updatedMap);
            if (!updated)
                return StatusCode(500);
            return NoContent();
        }

        /// <summary>
        /// Deletes a map by its ID.
        /// </summary>
        /// <param name="id">The ID of the map to delete.</param>
        /// <response code="204">If the deletion is successful.</response>
        /// <response code="404">If the map is not found.</response>
        [HttpDelete("{id}")]
        public IActionResult DeleteMap(int id)
        {
            var existing = _mapDataAccess.GetMapById(id);
            if (existing == null)
                return NotFound();
            bool deleted = _mapDataAccess.DeleteMap(id);
            if (!deleted)
                return StatusCode(500);
            return NoContent();
        }

        /// <summary>
        /// Checks if a coordinate is on the map.
        /// </summary>
        /// <param name="id">The ID of the map.</param>
        /// <param name="x">The X coordinate.</param>
        /// <param name="y">The Y coordinate.</param>
        /// <returns>True if the coordinate is on the map, otherwise false.</returns>
        /// <response code="400">If the coordinates are invalid.</response>
        /// <response code="404">If the map is not found.</response>
        [HttpGet("{id}/{x}-{y}")]
        public IActionResult CheckCoordinate(int id, int x, int y)
        {
            if (x < 0 || y < 0)
                return BadRequest();

            var map = _mapDataAccess.GetMapById(id);
            if (map == null)
                return NotFound();

            bool isOnMap = x < map.Columns && y < map.Rows;
            return Ok(isOnMap);
        }
    }
}
