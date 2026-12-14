namespace Core.Models;

public class Genre
{
    public string Name { get; set; }
    
    public Genre(string name)
    {
        Name = name;
    }
}