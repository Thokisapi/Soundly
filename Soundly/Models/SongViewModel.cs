using System.ComponentModel.DataAnnotations;
namespace Soundly.Models;

public class SongViewModel
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string ArtistNames { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Album { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string GenreNames { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateOnly ReleaseDate { get; set; }
}
