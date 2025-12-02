using MediatR;
using Core.Notifications;

namespace Core.Handlers;

public class SongLogHandler : INotificationHandler<SongEventNotification>
{
    public Task Handle(SongEventNotification notification, CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;

        Console.WriteLine($"[LOG] Event: {evt.GetType().Name} | Song: {evt.CurrentSong} | Next: {evt.NextSong ?? "-"} | Time: {evt.OccurredOn}");
        
        return Task.CompletedTask;
    }
}