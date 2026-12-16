using Core.Interfaces;
using Core.Models;
using MySql.Data.MySqlClient;

namespace Datalayer;

public class PlaylistRepository : IPlaylistRepository
{
    private readonly string _connectionString;
    
    public PlaylistRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int CreatePlaylist(Playlist playlist)
    {
        const string sql = """
                           insert into playlist (name, user_id)
                           values (@name, @userId);
                           """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", playlist.Name);
        command.Parameters.AddWithValue("@userId", playlist.UserId);
        command.ExecuteNonQuery();
        return Convert.ToInt32(command.LastInsertedId);
    }
    public int DeletePlaylist(int id)
    {
        const string sql = """
                           delete from playlist where id = @id;
                           """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        return (int)command.ExecuteScalar();
    }
    public int addSongToPlaylist(int playlistId, int songId)
    {
        const string sql = """
                           insert into playlist_songs (playlist_id, song_id)
                            values (@playlistId, @songId);
                           """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@playlistId", playlistId);
        command.Parameters.AddWithValue("@songId", songId);
        return (int)command.ExecuteScalar();
    }
    public List<Playlist> GetUserPlaylists(int userId)
    {
        const string sql = """
                           select id, name from playlist where user_id = @userId;
                           """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userId", userId);
        using var reader = command.ExecuteReader();
        var playlists = new List<Playlist>();
        while (reader.Read())
        {
            var id = reader.GetInt32("id");
            var name = reader.GetString("name");
            playlists.Add(new Playlist(id, name, userId));
        }
        return playlists;
    }
}