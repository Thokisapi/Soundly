using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class PlaylistService
{
    private readonly IPlaylistRepository _playlistRepository;

    public PlaylistService(IPlaylistRepository playlistRepository)
    {
        _playlistRepository = playlistRepository;
    }
    public List<Playlist> GetUserPlaylists(int userId)
    {
        return _playlistRepository.GetUserPlaylists(userId);
    }
    public int CreatePlaylist(string name, int userId)
    {
        var playlist = new Playlist(0, name, userId);
        return _playlistRepository.CreatePlaylist(playlist);
    }
}