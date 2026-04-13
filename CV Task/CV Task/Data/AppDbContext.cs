using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CV_Task.Models;
using Microsoft.EntityFrameworkCore;

namespace CV_Task.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<DocumentModel> Documents { get; set; }
        public DbSet<DocumentItem> DocumentItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=cv_task_database.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Stworzenie Relacji Jeden:Wielu
            modelBuilder.Entity<DocumentModel>()
                .HasMany(d => d.Items)
                .WithOne(i => i.Document)
                .HasForeignKey(i => i.DocumentId);
        }
    }
}
