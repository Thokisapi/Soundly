using System.ComponentModel.DataAnnotations;
namespace Core.Models;
public sealed class Song
{
    public int Id { get; }
    public string Title { get; }
    public IReadOnlyList<Artist> Artists { get; }
    public IReadOnlyList<Genre> Genres { get; }
    public string Album { get; }
    public DateOnly ReleaseDate { get; }

    //A song without an id, used when creating a new song
    public Song(string title, IEnumerable<Artist> artists, string album, IEnumerable<Genre> genres, DateOnly releaseDate) : this(0, title, artists, genres, album, releaseDate)
    {
    }
    //A song with an id, used when retrieving a song from the database
    public Song(
        int id,
        string title,
        IEnumerable<Artist> artists,
        IEnumerable<Genre> genres,
        string album,
        DateOnly releaseDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(artists);
        ArgumentNullException.ThrowIfNull(genres);
        ArgumentNullException.ThrowIfNull(album);

        var artistList = artists.ToList();
        if (artistList.Count == 0)
            throw new ArgumentException("A song needs at least one artist.", nameof(artists));

        var genreList = genres.ToList();
        if (genreList.Count == 0)
            throw new ArgumentException("A song needs at least one genre.", nameof(genres));

        Id = id;
        Title = title;
        Artists = artistList.AsReadOnly();
        Genres = genreList.AsReadOnly();
        Album = album ?? string.Empty;
        ReleaseDate = releaseDate;
    }
}
