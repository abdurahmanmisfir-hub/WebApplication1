using WebApplication1.Models;
using WebApplication1.Data;
using WebApplication1.DTOs;
using Microsoft.JSInterop.Infrastructure;


namespace WebApplication1.Services
{
    public class TodoServices
    {
        private readonly AppDbContext _context;
        
        public TodoServices(AppDbContext context)
        {
            _context = context;
        }
        public List<TodoItem> GetAll()
        { 
            return _context.TodoItems.ToList();
        }
        public void Add(TodoItemDto dto)
        {
            var newItem = new TodoItem
            {
               
                Name = dto.Name,
                Gender = dto.Gender,
                Age = dto.Age,
                RequestType = dto.RequestType,
            };
            _context.TodoItems.Add(newItem);
            _context.SaveChanges();
        }
    }
}
