using System.Security.Claims;
using Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Soundly.Models;

namespace Soundly.Controllers;

public class HomeController : Controller
{
    private readonly SongService _songService;
    private readonly PlaylistService _playlistService;

    public HomeController(SongService songService, PlaylistService playlistService)
    {
        _songService = songService;
        _playlistService = playlistService;
    }

    [Authorize]
    public IActionResult Index()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Forbid();
        }

        var songs = _songService.GetSongs();
        var playlists = _playlistService.GetUserPlaylists(userId);

        return View(new LibraryViewModel(songs, playlists));
    }
}
