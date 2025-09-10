using Microsoft.EntityFrameworkCore;
using SecondTask.Models;

namespace SecondTask.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UploadedFile> UploadedFiles { get; set; }
        public DbSet<AccountRecord> AccountRecords { get; set; }
    }
}