using Equipment_Rental.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using System.Security.Cryptography;
using System.Text;

namespace Equipment_Rental.Data
{
    public class EquipmentRentalDbContext : DbContext
    {
        public EquipmentRentalDbContext(DbContextOptions<EquipmentRentalDbContext> options) : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<EquipmentRequest> EquipmentRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EquipmentRequest>()
                .HasOne(ri => ri.Request)
                .WithMany(r => r.EquipmentRequests)
                .HasForeignKey(ri => ri.RentalRequestId);

            modelBuilder.Entity<EquipmentRequest>()
                .HasOne(ri => ri.Equipment)
                .WithMany(e => e.EquipmentRequests)
                .HasForeignKey(ri => ri.EquipmentItemId);

            // Seed roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" }
            );

            // Seed a default admin account (password: admin123)
            var hasher = new PasswordHasher<Account>();
            Account adminAcc = new Account
            {
                Id = 1,
                Username = "admin",
                FirstName = "System",
                LastName = "Admin",
                RoleId = 1
            };
            adminAcc.PasswordHash = hasher.HashPassword(adminAcc, "admin123");
            modelBuilder.Entity<Account>().HasData(
                adminAcc
            );
        }
    }
}
