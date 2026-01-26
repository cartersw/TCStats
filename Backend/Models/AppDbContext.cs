using System;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
       
    }

    public DbSet<Sample> Samples { get; set;}
    public DbSet<Skin> Skins { get; set;}
    public DbSet<SkinCollection> SkinCollections {get; set;}
    public DbSet<Rarity> Rarities {get; set;}


}
