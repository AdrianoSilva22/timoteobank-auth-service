using Microsoft.EntityFrameworkCore;
using TimoteoBank.AuthService.API.Entities;

namespace TimoteoBank.AuthService.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<UserEntity> Users { get; set; }
    }
}