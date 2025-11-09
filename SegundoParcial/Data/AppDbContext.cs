using Microsoft.EntityFrameworkCore;
using SegundoParcial.Models;

namespace SegundoParcial.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Participante> Participantes { get; set; }
    }
}