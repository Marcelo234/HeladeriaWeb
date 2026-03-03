using Microsoft.EntityFrameworkCore;
using HeladeriaWeb.Models;

namespace HeladeriaWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Aquí puedes agregar DbSet para tus entidades, por ejemplo:
        public DbSet<Helado> Helados { get; set; }

    }
}
