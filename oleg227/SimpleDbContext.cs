using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using tests.Models;

namespace tests.Data
{
    using Microsoft.EntityFrameworkCore;
    using System.Runtime.Remoting.Contexts;

    public class SimpleDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Используем LocalDB (есть в Windows по умолчанию)
            optionsBuilder.UseSqlServer(
                @"Server=localhost\SQLEXPRESS;Database=LibraryDB;Trusted_Connection=True;"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Простая конфигурация без сложных индексов
            modelBuilder.Entity<Book>()
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Reader>()
                .Property(r => r.FullName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired();
        }
    }
}
