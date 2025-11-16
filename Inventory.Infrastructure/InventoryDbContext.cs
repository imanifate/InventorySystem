using Inventory.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure
{
    public class InventoryDbContext: DbContext
    {
      
            public DbSet<Iteme> Itemes => Set<Iteme>();
            public DbSet<Ordere> Orderes => Set<Ordere>();

            public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
                : base(options) { }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Iteme>()
                    .Property(p => p.RowVersion)
                    .IsRowVersion();
            }
        
    }
}
