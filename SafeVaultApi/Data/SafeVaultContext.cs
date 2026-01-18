using Microsoft.EntityFrameworkCore;
using SafeVaultApi.Models;

namespace SafeVaultApi.Data
{
    public class SafeVaultContext : DbContext
    {
        public SafeVaultContext(DbContextOptions<SafeVaultContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
