using Microsoft.EntityFrameworkCore;
using Trivia.API.Models;

namespace Trivia.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();
}