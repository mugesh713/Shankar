using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Services
{
    public class ApplicationDbContext : DbContext
    {
        // Add <ApplicationDbContext> to the options parameter
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }

        internal void SaveChnages()
        {
            throw new NotImplementedException();
        }
    }
}