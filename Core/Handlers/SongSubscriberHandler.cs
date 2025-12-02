using MediatR;
using Core.Notifications;
using Domain.Events;

namespace Core.Handlers;

public class SongSubscriberHandler : INotificationHandler<SongEventNotification>
{
    private readonly string _subscriberName;

    public SongSubscriberHandler()
    {
        _subscriberName = "DefaultSubscriber"; // could be injected per user
    }

    public Task Handle(SongEventNotification notification, CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;

        switch (evt)
        {
            case SongPlayedEvent:
                Console.WriteLine($"{_subscriberName} → Playing: {evt.CurrentSong}");
                break;

            case SongPausedEvent:
                Console.WriteLine($"{_subscriberName} → Paused: {evt.CurrentSong}");
                break;

            case SongStoppedEvent:
                Console.WriteLine($"{_subscriberName} → Stopped: {evt.CurrentSong}");
                break;

            case SongSkippedEvent:
                Console.WriteLine($"{_subscriberName} → Skipped: {evt.CurrentSong} → {evt.NextSong}");
                break;
        }

        return Task.CompletedTask;
    }
}