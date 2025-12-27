using UserAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace UserAPI
{
    public class UserDb : DbContext
    {
        public UserDb(DbContextOptions<UserDb> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RoleAccess> RoleAccesss => Set<RoleAccess>();
        public DbSet<Access> Accesses => Set<Access>();
    }
}