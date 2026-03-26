namespace ConfigAPI.Data
{
    using ConfigAPI.Models;
    using Microsoft.EntityFrameworkCore;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FieldConfig> FieldConfigs { get; set; }
    }
}