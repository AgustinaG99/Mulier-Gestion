using Microsoft.EntityFrameworkCore;
using Mulier.Web.Models;

namespace Mulier.Web.Data;

public class MulierDbContext : DbContext
{
    public MulierDbContext(DbContextOptions<MulierDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
}