using System;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.Models;

public class TodoContext : DbContext
{
    public TodoContext(DbContextOptions<TodoContext> options)
        : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoItem>().HasData(
            new TodoItem { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Buy groceries", IsComplete = false },
            new TodoItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Walk the dog", IsComplete = true },
            new TodoItem { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Write report", IsComplete = false },
            new TodoItem { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Call Alice", IsComplete = false },
            new TodoItem { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Pay bills", IsComplete = true }
        );
    }
}
