using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MissionAssignment6.Models.Scaffolded;

public partial class JoelHiltonContext : DbContext
{
    public JoelHiltonContext(DbContextOptions<JoelHiltonContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasOne(d => d.Category).WithMany(p => p.Movies).HasForeignKey(d => d.CategoryId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
