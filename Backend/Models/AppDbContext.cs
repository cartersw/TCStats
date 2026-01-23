using System;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
       
    }

    public DbSet<Sample> Samples { get; set; }
    public DbSet<Skin> Skins => Set<Skin>();
    public DbSet<SkinCollection> SkinCollections => Set<SkinCollection>();
    public DbSet<Rarity> Rarities => Set<Rarity>();


}
