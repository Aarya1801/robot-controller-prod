namespace robot_controller_api
{
    public class MapCreateDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Columns { get; set; }
        public int Rows { get; set; }
    }
}
