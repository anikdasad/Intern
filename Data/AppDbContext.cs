using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Models;
using System;

namespace Bash.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Question>()
                .HasMany(q => q.Answers)
                .WithOne(a => a.Question)
                .HasForeignKey(a => a.QuestionId);

            // Seed initial data 
            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, Title = "What is ASP.NET Core MVC?", Body = "I'm starting out, can someone explain the core components and flow of an MVC application?", PostedBy = "NewDev", PostedDate = DateTime.Now.AddDays(-5) },
                new Question { Id = 2, Title = "EF Core Include() not working with projection?", Body = "I'm trying to select specific fields but also Include related data. The Include seems to be ignored. Any ideas?", PostedBy = "ProCoder", PostedDate = DateTime.Now.AddDays(-2) }
            );

            modelBuilder.Entity<Answer>().HasData(
                new Answer { Id = 1, QuestionId = 1, Body = "MVC stands for Model-View-Controller. It's a design pattern that separates application concerns.", PostedBy = "ExpertGuru", PostedDate = DateTime.Now.AddDays(-4) }
            );
        }
    }
}