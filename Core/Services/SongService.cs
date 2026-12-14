using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class SongService
{
    private readonly ISongRepository _songRepository;

    public SongService(ISongRepository songRepository)
    {
        _songRepository = songRepository;
        
    }

    public int CreateSong(
        string title,
        string artistNames,
        string album,
        string genreNames,
        DateOnly releaseDate)
    {
        var artists = artistNames
            .Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(name => new Artist(name))
            .ToList();

        var genres = genreNames
            .Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(name => new Genre(name))
            .ToList();

        var song = new Song(
            title,
            artists,
            album,
            genres,
            releaseDate);

        return _songRepository.CreateSong(song);
    }

    public IReadOnlyList<Song> GetSongs()
    {
        return _songRepository.GetSongs();
    }
}