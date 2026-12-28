using Microsoft.EntityFrameworkCore;
using Smart_HR__Human_Resource_System__.Models;

namespace Smart_HR__Human_Resource_System__.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
    }
} 