using Microsoft.EntityFrameworkCore;
using ClassFlow.Models;

namespace ClassFlow.Data
{
    public static class ModelBuilderExtensions
    {
        public static void ConfigureUserRoleConversion(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationUser>()
                .Property(u => u.Role)
                .HasConversion<string>();
        }
    }
}