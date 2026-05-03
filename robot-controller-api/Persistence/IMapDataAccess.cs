using System.Collections.Generic;
namespace robot_controller_api.Persistence
{
    public interface IMapDataAccess
    {
        List<Map> GetMaps();
        Map? GetMapById(int id);
        int AddMap(Map map);
        bool UpdateMap(int id, Map map);
        bool DeleteMap(int id);
    }
}