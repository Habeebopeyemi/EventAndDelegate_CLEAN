namespace Domain.Entities;

using Events;

public class MusicPlayer
{
    private readonly List<SongDomainEvent> _events = new();
    public IReadOnlyList<SongDomainEvent> DomainEvents => _events.AsReadOnly();

    private void AddEvent(SongDomainEvent evt) => _events.Add(evt);

    public void Play(string title)
    {
        AddEvent(new SongPlayedEvent(title));
    }

    public void Pause(string title)
    {
        AddEvent(new SongPausedEvent(title));
    }

    public void Stop(string title)
    {
        AddEvent(new SongStoppedEvent(title));
    }

    public void Skip(string title, string nextTitle)
    {
        AddEvent(new SongSkippedEvent(title, nextTitle));
    }

    public void ClearEvents() => _events.Clear();
}