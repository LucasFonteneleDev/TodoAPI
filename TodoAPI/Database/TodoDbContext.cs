using Microsoft.EntityFrameworkCore;
using TodoAPI.Entity;

namespace TodoAPI.Database
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Anotacao> Anotacao { get; set; }
    }
}
