using System.ComponentModel.DataAnnotations;

namespace Soundly.Models;

public class PlaylistViewModel
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
}
