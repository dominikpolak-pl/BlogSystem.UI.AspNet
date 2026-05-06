using BlogSystem.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogSystem.Database
{
    public class Db : IdentityDbContext<ApplicationUser>
    {
        private readonly string _connectionString = //@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Studia\Sem6\Aplikacje www\LABY\LAB03\BlogSystem.UI.AspNet\BlogSystem.Database\Database.mdf"";Integrated Security=True";
            ConnectionStringProvider.GetConnectionString(
                "Database.mdf",
                @"BlogSystem.Database"
                );
        public Db() { }
        public Db(DbContextOptions<Db> options) : base(options) { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Post> Posts { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseSqlServer(_connectionString);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure the relationships and constraints
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(a => a.Author)
                .WithOne(a => a.ApplicationUser)
                .HasForeignKey<Author>(a => a.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Author>()
                .HasIndex(a => a.ApplicationUserId)
                .IsUnique();
        }
    }

    public static class ConnectionStringProvider
    {
        public static string GetConnectionString(string databaseFileName, string projectFolder)
        {
            // Get the base directory of the application
            string baseFolder = AppDomain.CurrentDomain.BaseDirectory;
            string localPath = Path.Combine(baseFolder, databaseFileName);

            if (File.Exists(localPath)) { 
                return BuildConnectionString(localPath);
            }

            string projectPath = Path.GetFullPath(Path.Combine(baseFolder, "..", "..", "..", "..", projectFolder, databaseFileName));

            if (File.Exists(projectPath))
            {
                return BuildConnectionString(projectPath);
            }

            throw new FileNotFoundException($"Database file '{databaseFileName}' not found in either '{localPath}' or '{projectPath}'.");

        }

        private static string BuildConnectionString(string filePath)
        {
            return $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={filePath};Integrated Security=True";
        }
    }
}