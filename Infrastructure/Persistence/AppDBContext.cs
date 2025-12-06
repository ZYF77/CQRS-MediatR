using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDBContext(DbContextOptions options) : DbContext(options)
{
    // public DbSet<User>  Users { get; set; }
    public DbSet<User> Users => Set<User>();
}
