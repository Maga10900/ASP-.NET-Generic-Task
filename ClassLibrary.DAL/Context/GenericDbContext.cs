using ClassLibrary.Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
namespace ClassLibrary.DAL.Context;

public class GenericDbContext:DbContext
{
    public GenericDbContext(DbContextOptions<GenericDbContext> options) : base(options)
    {
        
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}
