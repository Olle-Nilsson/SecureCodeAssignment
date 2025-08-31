using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using todo.api.Entities;
using todo.api.ViewModels;

namespace todo.api.Controllers
{
    [EnableRateLimiting("fixed")]
    [Authorize(Roles = "User,Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController(Data.DbContext context) : ControllerBase
    {
        private readonly Data.DbContext _context = context;
        private readonly HtmlSanitizer _htlmSanitizer = new();

        [HttpGet]
        public async Task<ActionResult> ListTodoItems()
        {
            try
            {
                var todoItems = await _context.TodoItems.ToListAsync();
                return Ok(new { success = true, data = todoItems });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { success = false, error = e.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> FindTodoItems(string id)
        {
            try
            {
                var todoItem = await _context.TodoItems.FindAsync(_htlmSanitizer.Sanitize(id));

                if (todoItem is null) return NotFound();

                return Ok(new { success = true, data = todoItem });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { success = false, error = e.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTodoItem(string id, [FromBody] TodoItemPostViewModel model)
        {
            try
            {
                var todoItem = await _context.TodoItems.FindAsync(_htlmSanitizer.Sanitize(id));

                if (todoItem is null) return NotFound();

                if (!ModelState.IsValid) return ValidationProblem();

                model.Value = _htlmSanitizer.Sanitize(model.Value);

                ModelState.Clear();

                TryValidateModel(model);

                if (!ModelState.IsValid) return ValidationProblem();

                todoItem.Value = model.Value;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception e)
            {
                return StatusCode(500, new { success = false, error = e.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult> AddTodoItem([FromBody] TodoItemPostViewModel model)
        {
            try
            {
                if (!ModelState.IsValid) return ValidationProblem();

                model.Value = _htlmSanitizer.Sanitize(model.Value);

                ModelState.Clear();

                TryValidateModel(model);

                if (!ModelState.IsValid) return ValidationProblem();

                var todoItem = new TodoItem
                {
                    Value = model.Value
                };

                _context.TodoItems.Add(todoItem);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(FindTodoItems), new { id = todoItem.Id });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { success = false, error = e.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTodoItem(string id)
        {
            try
            {
                var todoItem = await _context.TodoItems.FindAsync(_htlmSanitizer.Sanitize(id));

                if (todoItem is null) return NotFound();

                _context.TodoItems.Remove(todoItem);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception e)
            {
                return StatusCode(500, new { success = false, error = e.Message });
            }
        }
    }
}
