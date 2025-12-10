namespace TaskMVC.Models
{
    public class TaskCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreateAt { get; set; }

        public IEnumerable<AppTask> appTasks { get; set; } = new HashSet<AppTask>();
    }
}
