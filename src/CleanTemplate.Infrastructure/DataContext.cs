using CleanTemplate.Domain.Common;
#if (!NoSample)
using CleanTemplate.Domain.Entities;
#endif
using CleanTemplate.Infrastructure.Converters;
using Microsoft.EntityFrameworkCore;

namespace CleanTemplate.Infrastructure;

public sealed class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
#if (!NoSample)
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

#endif
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);

        // Entities create their own ids. Without this, EF Core would treat a new child entity
        // added to a loaded parent as an existing row, because its id is already set.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
            .Where(type => type.ClrType.IsAssignableTo(typeof(BaseEntity)))
            .ToList())
        {
            modelBuilder.Entity(entityType.ClrType).Property(nameof(BaseEntity.Id)).ValueGeneratedNever();
        }
    }
}
