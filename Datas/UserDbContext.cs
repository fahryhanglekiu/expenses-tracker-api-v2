using System;
using ExpensesTrackerAPIV2.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpensesTrackerAPIV2.Datas;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users => Set<User>();
}
