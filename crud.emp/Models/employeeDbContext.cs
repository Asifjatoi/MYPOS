using Microsoft.EntityFrameworkCore;

namespace crud.emp.Models
{
    public class employeeDbContext:DbContext
    {
        public employeeDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<employee> employees { get; set; }

    }
}
