using EventEase.Models;

namespace EventEase.Services;

public interface IEventCatalogService
{
    Task<IReadOnlyList<EventItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<EventItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
