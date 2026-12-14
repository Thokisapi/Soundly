namespace Core.Models;

public class Album
{
    private string Title { get; set; }
    private Artist Artist { get; set; }    
    private DateOnly ReleaseDate { get; set; }
    
    public Album(string title, Artist artist, DateOnly releaseDate)
    {
        Title = title;
        Artist = artist;
        ReleaseDate = releaseDate;
    }
}