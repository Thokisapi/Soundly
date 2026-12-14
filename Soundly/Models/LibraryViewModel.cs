using Core.Models;

namespace Soundly.Models;

public sealed class LibraryViewModel
{
    public IReadOnlyList<Song> Songs { get; }
    public IReadOnlyList<Playlist> Playlists { get; }

    public LibraryViewModel(IReadOnlyList<Song> songs, IReadOnlyList<Playlist> playlists)
    {
        Songs = songs;
        Playlists = playlists;
    }
}
