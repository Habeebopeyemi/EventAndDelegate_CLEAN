namespace Domain.Events;

public abstract class SongDomainEvent
{
    public string CurrentSong { get; }
    public string? NextSong { get; }
    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    protected SongDomainEvent(string currentSong, string? nextSong = null)
    {
        CurrentSong = currentSong;
        NextSong = nextSong;
    }
}

public class SongPlayedEvent : SongDomainEvent
{
    public SongPlayedEvent(string song) : base(song) {}
}

public class SongPausedEvent : SongDomainEvent
{
    public SongPausedEvent(string song) : base(song) {}
}

public class SongStoppedEvent : SongDomainEvent
{
    public SongStoppedEvent(string song) : base(song) {}
}

public class SongSkippedEvent : SongDomainEvent
{
    public SongSkippedEvent(string fromSong, string toSong) 
        : base(fromSong, toSong) {}
}