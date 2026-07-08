using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain;

namespace TechnicalTest.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Product> Products { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<EventLog> EventLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}