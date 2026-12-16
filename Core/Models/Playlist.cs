namespace Core.Models;

public sealed class Playlist : SongCollection
{
    public int Id { get; }
    public string Name { get; }
    public int SongId => Songs.FirstOrDefault()?.Id ?? 0;
    
    public Playlist(int id, string name, int userId, IEnumerable<Song>? songs = null) : base(userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Id = id;
        Name = name;

        if (songs is not null)
            AddSongs(songs);
    }
}