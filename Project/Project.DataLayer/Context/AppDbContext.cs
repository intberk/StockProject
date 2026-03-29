using Microsoft.EntityFrameworkCore;
using Project.EntityLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataLayer.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<StockEntry> StockEntries => Set<StockEntry>();
        public DbSet<StockExit> StockExits => Set<StockExit>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Product konfigürasyonu
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Brand).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Model).IsRequired().HasMaxLength(100);
                entity.Property(p => p.CurrentStock).HasDefaultValue(0);
            });

            // StockEntry konfigürasyonu
            modelBuilder.Entity<StockEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.Notes).HasMaxLength(300);

                entity.HasOne(e => e.Product)
                      .WithMany(p => p.StockEntries)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // StockExit konfigürasyonu
            modelBuilder.Entity<StockExit>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.ExitType).IsRequired();
                entity.Property(e => e.Description).IsRequired().HasMaxLength(500);

                entity.HasOne(e => e.Product)
                      .WithMany(p => p.StockExits)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed Data
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Paracetamol 500mg",
                    Brand = "Abdi İbrahim",
                    Model = "Tablet",
                    ManufactureDate = new DateTime(2023, 1, 1),
                    ExpiryDate = new DateTime(2025, 12, 31),
                    CurrentStock = 0,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 2,
                    Name = "Vitamin C 1000mg",
                    Brand = "Bayer",
                    Model = "Efervesan",
                    ManufactureDate = new DateTime(2023, 6, 1),
                    ExpiryDate = new DateTime(2026, 6, 30),
                    CurrentStock = 0,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
