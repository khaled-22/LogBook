using LogBook.Models;
using Microsoft.EntityFrameworkCore;

namespace LogBook.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }


        // Creating the table of type LogKeeper
        public DbSet<LogKeeper> LogKeepers { get; set; }

    }
}
