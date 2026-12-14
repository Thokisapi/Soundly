namespace Core.Models;

public class Playlist
{
    public int Id {get; set;}
    public string Name {get; set;} 
    public int UserId {get; set;}
    public int SongId {get; set;}

    public Playlist(int id, string name, int userId, IEnumerable<Artist> artists, IEnumerable<Song> songs, string album, Genre genre, DateOnly releaseDate)
    {
         
    }
}