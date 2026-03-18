using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<JsonRecord> JsonRecords { get; set; }
        public DbSet<StringifyRecord> StringifyRecords { get; set; }    
        public DbSet<DifferentCheckerRecord> DifferentCheckerRecords { get; set; }
        public DbSet<MarkdownRecord> MarkdownRecords { get; set; }
        public DbSet<User> Users { get; set; }
    }
}