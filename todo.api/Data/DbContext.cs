using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using todo.api.Entities;

namespace todo.api.Data;

public class DbContext(DbContextOptions options) : IdentityDbContext<User>(options)
{
    public DbSet<TodoItem> TodoItems { get; set; }
}
