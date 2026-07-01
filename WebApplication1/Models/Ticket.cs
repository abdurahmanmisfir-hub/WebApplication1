namespace WebApplication1.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Open";
        public string Priority { get; set; } = "Low";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
