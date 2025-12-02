using MediatR;
using Domain.Events;

namespace Core.Notifications;

public class SongEventNotification : INotification
{
    public SongDomainEvent DomainEvent { get; }

    public SongEventNotification(SongDomainEvent evt)
    {
        DomainEvent = evt;
    }
}