using IT03Backend.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace IT03Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<IT03Document> IT03Documents => Set<IT03Document>();
}
