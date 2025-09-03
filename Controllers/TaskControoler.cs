using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ToDolist.Data;
using ToDolist.Model;

namespace ToDolist.Controllers
{
    [ApiController]
    [Route("api/controller")]
    public class TaskControoler : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskControoler(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Todotask>>> GetTasks()
        {
            return await _context.Tasks.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<Todotask>>> GetTask(int id)
        {
            var task= await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return  Ok(task);
        }
        [HttpPost]
        public async Task<ActionResult<IEnumerable<Todotask>>> PostTask( Todotask task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        [HttpPut]
        public async Task<ActionResult<IEnumerable<Todotask>>> UpdateTask( int id,Todotask task)
        {
            if(id!=task.Id) return BadRequest();
            _context.Entry(task).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete]
        public async Task<ActionResult<IEnumerable<Todotask>>> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
