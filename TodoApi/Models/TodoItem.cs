namespace TodoApi.Models
{
    public class TodoItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsComplete { get; set; } = false;
        public string? Secret { get; set; }
    }
}
