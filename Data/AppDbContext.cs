using Microsoft.EntityFrameworkCore;
using QuestionnaireApi.Models;

namespace QuestionnaireApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
    }
}
