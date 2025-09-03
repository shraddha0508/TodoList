using ToDolist.Model;
using Microsoft.EntityFrameworkCore;


namespace ToDolist.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Todotask> Tasks {  get; set; }
    }
}
