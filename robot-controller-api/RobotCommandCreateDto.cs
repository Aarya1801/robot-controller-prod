namespace robot_controller_api
{
    public class RobotCommandCreateDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsMoveCommand { get; set; }
    }
}
