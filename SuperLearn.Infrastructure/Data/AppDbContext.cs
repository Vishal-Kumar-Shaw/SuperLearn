using Microsoft.EntityFrameworkCore;
using SuperLearn.Domain.Entities;

namespace SuperLearn.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
     public AppDbContext(DbContextOptions<AppDbContext> options) 
    : base(options) 
    { 
    }

      public DbSet<Student> Students { get; set;  }
    } 
}