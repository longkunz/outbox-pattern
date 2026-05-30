using Microsoft.EntityFrameworkCore;
using OutboxPattern.Domain.Common;
using OutboxPattern.Domain.Orders;
using OutboxPattern.Infrastructure.Outbox;

namespace OutboxPattern.Infrastructure.Persistence;

public sealed class OutboxDbContext(DbContextOptions<OutboxDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public override int SaveChanges()
    {
        AddOutboxMessages();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AddOutboxMessages();
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.ToTable("orders");
            builder.HasKey(order => order.Id);
            builder.Ignore(order => order.DomainEvents);
            builder.Ignore(order => order.TotalAmount);
            builder.Property(order => order.CustomerName).HasMaxLength(200).IsRequired();
            builder.Property(order => order.ProductName).HasMaxLength(200).IsRequired();
            builder.Property(order => order.UnitPrice).HasPrecision(18, 2);
            builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(32);
            builder.HasIndex(order => order.CreatedOnUtc);
        });

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.ToTable("outbox_messages");
            builder.HasKey(message => message.Id);
            builder.Property(message => message.Type).HasMaxLength(500).IsRequired();
            builder.Property(message => message.Content).HasColumnType("jsonb").IsRequired();
            builder.Property(message => message.Error).HasMaxLength(2_000);
            builder.HasIndex(message => new { message.ProcessedOnUtc, message.OccurredOnUtc });
        });
    }

    private void AddOutboxMessages()
    {
        var entities = ChangeTracker
            .Entries<Entity>()
            .Where(entry => entry.Entity.DomainEvents.Count > 0)
            .Select(entry => entry.Entity)
            .ToList();

        var domainEvents = entities
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        foreach (var domainEvent in domainEvents)
        {
            OutboxMessages.Add(OutboxSerializer.CreateMessage(domainEvent));
        }

        foreach (var entity in entities)
        {
            entity.ClearDomainEvents();
        }
    }
}
