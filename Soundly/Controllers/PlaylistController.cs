using System.Security.Claims;
using Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Soundly.Models;

namespace Soundly.Controllers;

[Route("playlists")]
[Authorize]
public class PlaylistController : Controller
{
    private readonly PlaylistService _playlistService;

    public PlaylistController(PlaylistService playlistService)
    {
        _playlistService = playlistService;
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new PlaylistViewModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PlaylistViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Forbid();
        }

        _playlistService.CreatePlaylist(model.Name, userId);
        TempData["PlaylistCreated"] = "Playlist created.";
        return RedirectToAction(nameof(Create));
    }
}