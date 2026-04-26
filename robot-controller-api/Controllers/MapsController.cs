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
        private static readonly List<Map> _maps = new List<Map>
        {
            new Map(1, 5, 5, "MOON", DateTime.Now, DateTime.Now, "Moon base map"),
            new Map(2, 6, 6, "DEAKIN", DateTime.Now, DateTime.Now, "Deakin campus map"),
            new Map(3, 5, 7, "BURWOOD", DateTime.Now, DateTime.Now, "Burwood area map")
        };

        [HttpGet()]
        public IEnumerable<Map> GetAllMaps() => _maps;

        [HttpGet("square")]
        public IEnumerable<Map> GetSquareMaps() =>
            _maps.Where(map => map.Columns == map.Rows);

        [HttpGet("{id}", Name = "GetMap")]
        public IActionResult GetMapById(int id)
        {
            var map = _maps.FirstOrDefault(m => m.Id == id);
            if (map == null)
                return NotFound();
            return Ok(map);
        }

        [HttpPost()]
        public IActionResult AddMap([FromBody] Map newMap)
        {
            if (newMap == null)
                return BadRequest();

            if (_maps.Any(m => m.Name.Equals(newMap.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            int newId = _maps.Any() ? _maps.Max(m => m.Id) + 1 : 1;
            var map = new Map(
                newId,
                newMap.Columns,
                newMap.Rows,
                newMap.Name,
                DateTime.Now,
                DateTime.Now,
                newMap.Description
            );
            _maps.Add(map);
            return CreatedAtRoute("GetMap", new { id = map.Id }, map);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMap(int id, [FromBody] Map updatedMap)
        {
            var map = _maps.FirstOrDefault(m => m.Id == id);
            if (map == null)
                return NotFound();

            if (updatedMap == null)
                return BadRequest();

            // Check for name conflict (ignore self)
            if (_maps.Any(m => m.Id != id && m.Name.Equals(updatedMap.Name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            map.Name = updatedMap.Name;
            map.Description = updatedMap.Description;
            map.Columns = updatedMap.Columns;
            map.Rows = updatedMap.Rows;
            map.ModifiedDate = DateTime.Now;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMap(int id)
        {
            var map = _maps.FirstOrDefault(m => m.Id == id);
            if (map == null)
                return NotFound();
            _maps.Remove(map);
            return NoContent();
        }

        [HttpGet("{id}/{x}-{y}")]
        public IActionResult CheckCoordinate(int id, int x, int y)
        {
            if (x < 0 || y < 0)
                return BadRequest();

            var map = _maps.FirstOrDefault(m => m.Id == id);
            if (map == null)
                return NotFound();

            bool isOnMap = x < map.Columns && y < map.Rows;
            return Ok(isOnMap);
        }
    }
}
