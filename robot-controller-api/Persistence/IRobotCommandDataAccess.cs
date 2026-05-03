using System.Collections.Generic;
namespace robot_controller_api.Persistence
{
    public interface IRobotCommandDataAccess
    {
        List<RobotCommand> GetRobotCommands();
        RobotCommand? GetRobotCommandById(int id);
        int AddRobotCommand(RobotCommand command);
        bool UpdateRobotCommand(int id, RobotCommand command);
        bool DeleteRobotCommand(int id);
    }
}