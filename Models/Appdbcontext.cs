using Microsoft.EntityFrameworkCore;

namespace WebApplication8.Models
{
    public class Appdbcontext : DbContext
    { 
    
       
            public Appdbcontext(DbContextOptions options) : base(options)
            {

            }
            public DbSet<employee> Employees { get; set; }
            public DbSet<Department> departments { get; set; }
        }
    }


