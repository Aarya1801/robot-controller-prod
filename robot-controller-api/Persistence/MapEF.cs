using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using robot_controller_api.Models;

namespace robot_controller_api.Persistence
{
    public class MapEF : IMapDataAccess
    {
        private readonly RobotContext _context;

        public MapEF(RobotContext context)
        {
            _context = context;
        }

        public List<Map> GetMaps()
        {
            return _context.Maps.ToList();
        }

        public Map? GetMapById(int id)
        {
            return _context.Maps.FirstOrDefault(m => m.Id == id);
        }

        public int AddMap(Map map)
        {
            _context.Maps.Add(map);
            _context.SaveChanges();
            return map.Id;
        }

        public bool UpdateMap(int id, Map map)
        {
            var existing = _context.Maps.FirstOrDefault(m => m.Id == id);
            if (existing == null) return false;
            existing.Columns = map.Columns;
            existing.Rows = map.Rows;
            existing.Name = map.Name;
            existing.Description = map.Description;
            existing.CreatedDate = map.CreatedDate;
            existing.ModifiedDate = map.ModifiedDate;
            _context.SaveChanges();
            return true;
        }

        public bool DeleteMap(int id)
        {
            var map = _context.Maps.FirstOrDefault(m => m.Id == id);
            if (map == null) return false;
            _context.Maps.Remove(map);
            _context.SaveChanges();
            return true;
        }
    }
}
