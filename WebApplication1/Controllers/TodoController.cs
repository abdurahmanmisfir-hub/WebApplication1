using System.Runtime.InteropServices.Marshalling;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoServices _todoServices;
        public TodoController(TodoServices todoServices)
        {
            _todoServices = todoServices;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_todoServices.GetAll());

        }
        [HttpPost]
        public IActionResult Create(TodoItemDto dto)
        {
            _todoServices.Add(dto);
            return Ok("good!");
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] TodoItemDto todoItemDto)
        {
            return Ok($"{id}");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok($"{id}");
        }
    }
}
