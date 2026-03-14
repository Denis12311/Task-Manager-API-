using System;
using Microsoft.EntityFrameworkCore;
using TaskApiWeb.Models;

namespace TaskApiWeb.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
