using System.Collections.ObjectModel;

namespace Core.Models;

public abstract class SongCollection
{
    private readonly List<Song> _songs = [];
    private readonly ReadOnlyCollection<Song> _songsView;

    public int UserId { get; }
    public IReadOnlyList<Song> Songs => _songsView;

    protected SongCollection(int userId)
    {
        UserId = userId;
        _songsView = _songs.AsReadOnly();
    }

    public virtual void AddSong(Song song)
    {
        ArgumentNullException.ThrowIfNull(song);
        _songs.Add(song);
    }

    protected void AddSongs(IEnumerable<Song> songs)
    {
        ArgumentNullException.ThrowIfNull(songs);

        foreach (var song in songs)
            AddSong(song);
    }
}
