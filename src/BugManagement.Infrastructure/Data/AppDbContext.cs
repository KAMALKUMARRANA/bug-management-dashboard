using BugManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Infrastructure.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bug> Bugs => Set<Bug>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bug>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Description)
                      .IsRequired();

                entity.Property(e => e.ReportedBy)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.AssignedTo)
                      .HasMaxLength(100);

                // Store enum as int column (default) — readable and efficient
                entity.Property(e => e.Status)
                      .HasConversion<int>();

                // Index on Status for fast dashboard queries
                entity.HasIndex(e => e.Status);
            });
        }
    }
}
