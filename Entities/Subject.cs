namespace ConsoleApp1.Entities
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public List<Teacher> Teachers { get; set; }
    }
}