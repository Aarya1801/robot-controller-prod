using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/maps")]
    public class MapsController : ControllerBase
    {
        [HttpGet()]
        public ActionResult<IEnumerable<Map>> GetAllMaps()
        {
            return Ok(Persistence.MapDataAccess.GetMaps());
        }

        [HttpGet("square")]
        public ActionResult<IEnumerable<Map>> GetSquareMaps()
        {
            var all = Persistence.MapDataAccess.GetMaps();
            return Ok(all.Where(map => map.Columns == map.Rows));
        }

        [HttpGet("{id}", Name = "GetMap")]
        public IActionResult GetMapById(int id)
        {
            var map = Persistence.MapDataAccess.GetMapById(id);
            if (map == null)
                return NotFound();
            return Ok(map);
        }

        [HttpPost()]
        public IActionResult AddMap([FromBody] Map newMap)
        {
            if (newMap == null)
                return BadRequest();


            // Check for duplicate by name (case-insensitive)
            var all = Persistence.MapDataAccess.GetMaps();
            if (all.Any(m => m.Name != null && m.Name.Equals(newMap.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            int newId = Persistence.MapDataAccess.AddMap(newMap);
            var created = Persistence.MapDataAccess.GetMapById(newId);
            return CreatedAtRoute("GetMap", new { id = newId }, created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMap(int id, [FromBody] Map updatedMap)
        {
            if (updatedMap == null)
                return BadRequest();

            var existing = Persistence.MapDataAccess.GetMapById(id);
            if (existing == null)
                return NotFound();


            // Check for duplicate by name (ignore self, case-insensitive)
            var all = Persistence.MapDataAccess.GetMaps();
            if (all.Any(m => m.Id != id && m.Name != null && m.Name.Equals(updatedMap.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            updatedMap.Id = id;
            bool updated = Persistence.MapDataAccess.UpdateMap(id, updatedMap);
            if (!updated)
                return StatusCode(500);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMap(int id)
        {
            var existing = Persistence.MapDataAccess.GetMapById(id);
            if (existing == null)
                return NotFound();
            bool deleted = Persistence.MapDataAccess.DeleteMap(id);
            if (!deleted)
                return StatusCode(500);
            return NoContent();
        }

        [HttpGet("{id}/{x}-{y}")]
        public IActionResult CheckCoordinate(int id, int x, int y)
        {
            if (x < 0 || y < 0)
                return BadRequest();

            var map = Persistence.MapDataAccess.GetMapById(id);
            if (map == null)
                return NotFound();

            bool isOnMap = x < map.Columns && y < map.Rows;
            return Ok(isOnMap);
        }
    }
}
