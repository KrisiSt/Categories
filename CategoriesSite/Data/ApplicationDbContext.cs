using Microsoft.EntityFrameworkCore;
using CategoriesSite.Models;

namespace CategoriesSite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
    }
}
