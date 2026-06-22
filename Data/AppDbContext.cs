using Microsoft.EntityFrameworkCore;
using CvAnalyzer.Api.Models;

namespace CvAnalyzer.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // C'est cette ligne qui va créer la table "Cvs" dans PostgreSQL
        public DbSet<Cv> Cvs { get; set; }
    }
}