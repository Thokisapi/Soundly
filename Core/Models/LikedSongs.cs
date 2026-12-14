namespace Core.Models;

public sealed class LikedSongs : SongCollection
{
    public LikedSongs(int userId, IEnumerable<Song>? songs = null) : base(userId)
    {
        if (songs is not null)
            AddSongs(songs);
    }

    public override void AddSong(Song song)
    {
        ArgumentNullException.ThrowIfNull(song);

        if (Songs.Any(existing => existing.Id == song.Id))
            return;

        base.AddSong(song);
    }
}
