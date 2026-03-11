using Microsoft.EntityFrameworkCore;
using ProjectManagement.Models.Entities;

namespace ProjectManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) 
        {
            
        }

        public DbSet<Product>Products { get; set; }
    }
}
