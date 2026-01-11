using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentalcarManagementSystem.Models;

namespace RentalcarManagementSystem.Services
{
    public class ApplicationDbContext : IdentityDbContext<SysUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<SysUser> SysUsers { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}
