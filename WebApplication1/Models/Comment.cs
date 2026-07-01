namespace WebApplication1.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }
    }
}
