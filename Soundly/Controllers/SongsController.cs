using Core.Services;
using Microsoft.AspNetCore.Mvc;
using Soundly.Models;
using Microsoft.AspNetCore.Authorization;

namespace Soundly.Controllers;

[Route("songs")]
public class SongsController : Controller
{
    private readonly SongService _songService;

    public SongsController(SongService songService)
    {
        _songService = songService;
    }

    [HttpGet("create")]
    [Authorize(Roles = "admin")]
    public IActionResult Create()

    {
        return View(new SongViewModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public IActionResult Create(SongViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _songService.CreateSong(
            model.Title,
            model.ArtistNames,
            model.Album,
            model.GenreNames,
            model.ReleaseDate);

        return RedirectToAction(nameof(Create));
    }

    [Authorize(Roles = "admin")]
    [HttpPost("")]
    public IActionResult CreateSong(SongViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var songId = _songService.CreateSong(
            model.Title,
            model.ArtistNames,
            model.Album,
            model.GenreNames,
            model.ReleaseDate);

        return Ok(new
        {
            Id = songId
        });
    }

}
