using EventEase.Models;

namespace EventEase.Services;

public sealed class InMemoryEventCatalogService : IEventCatalogService
{
    private static readonly IReadOnlyList<EventItem> Events =
    [
        new()
        {
            Id = 1,
            Name = "Cumbre de Innovacion Empresarial",
            Date = new DateOnly(2026, 4, 18),
            Location = "Centro de Convenciones Agora, Bogota"
        },
        new()
        {
            Id = 2,
            Name = "Gala de Reconocimiento Anual",
            Date = new DateOnly(2026, 5, 7),
            Location = "Club El Nogal, Bogota"
        },
        new()
        {
            Id = 3,
            Name = "Foro de Liderazgo Comercial",
            Date = new DateOnly(2026, 5, 21),
            Location = "Hotel Dann Carlton, Medellin"
        },
        new()
        {
            Id = 4,
            Name = "Encuentro de Bienestar Corporativo",
            Date = new DateOnly(2026, 6, 12),
            Location = "Parque Museo El Chico, Bogota"
        },
        new()
        {
            Id = 5,
            Name = "Lanzamiento Social de Marca",
            Date = new DateOnly(2026, 7, 2),
            Location = "Bodega 39, Cartagena"
        }
    ];

    public Task<IReadOnlyList<EventItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Events);
    }

    public Task<EventItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var matchingEvent = Events.FirstOrDefault(eventItem => eventItem.Id == id);
        return Task.FromResult(matchingEvent);
    }
}
