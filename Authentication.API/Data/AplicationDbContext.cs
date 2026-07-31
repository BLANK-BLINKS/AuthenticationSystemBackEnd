using Authentication.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Authentication.API.Data
{
    public class AplicationDbContext : IdentityDbContext<AplicationUser>
    {
        public AplicationDbContext(DbContextOptions<AplicationDbContext>
            options) : base(options) { }

        protected override void OnModelCreating (ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AplicationUser>(entity =>
            {
                entity.Property( e =>
                e.NombreCompleto).HasMaxLength(200).IsRequired();

                entity.Property(e =>
                e.RefreshToken).HasMaxLength(500);
            });
        }
    }
}
