using Giulipesca.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Giulipesca.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Odontologo> Odontologos => Set<Odontologo>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<Pago> Pagos => Set<Pago>();
    }
}