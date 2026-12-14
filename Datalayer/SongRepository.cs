using Core.Models;
using Core.Interfaces;
using MySql.Data.MySqlClient;

namespace Datalayer;

public class SongRepository : ISongRepository
{
    private readonly string _connectionString;

    public SongRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int CreateSong(Song song)
    {
        const string sql = """
                           INSERT INTO song (title, album, release_date)
                           VALUES (@title, @album, @releaseDate);
                           """;

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            int songId;
            using (var command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@title", song.Title);
                command.Parameters.AddWithValue("@album", song.Album);
                command.Parameters.AddWithValue("@releaseDate", song.ReleaseDate.ToDateTime(TimeOnly.MinValue));
                command.ExecuteNonQuery();
                songId = Convert.ToInt32(command.LastInsertedId);
            }

            foreach (var artist in song.Artists)
            {
                var artistId = GetOrCreateArtistId(connection, transaction, artist.Name);

                using var linkCommand = new MySqlCommand(
                    "INSERT INTO song_artist (song_id, artist_id) VALUES (@songId, @artistId);",
                    connection,
                    transaction);
                linkCommand.Parameters.AddWithValue("@songId", songId);
                linkCommand.Parameters.AddWithValue("@artistId", artistId);
                linkCommand.ExecuteNonQuery();
            }

            foreach (var genre in song.Genres)
            {
                var genreId = GetOrCreateGenreId(connection, transaction, genre.Name);

                using var linkCommand = new MySqlCommand(
                    "INSERT INTO song_genre (song_id, genre_id) VALUES (@songId, @genreId);",
                    connection,
                    transaction);
                linkCommand.Parameters.AddWithValue("@songId", songId);
                linkCommand.Parameters.AddWithValue("@genreId", genreId);
                linkCommand.ExecuteNonQuery();
            }

            transaction.Commit();
            return songId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<Song> GetSongs()
    {
        const string sql = """
                           SELECT s.id, s.title, s.album, s.release_date,
                                  a.id AS artist_id, a.name AS artist_name,
                                  g.id AS genre_id, g.name AS genre_name
                           FROM song AS s
                           INNER JOIN song_artist AS sa ON sa.song_id = s.id
                           INNER JOIN artist AS a ON a.id = sa.artist_id
                           INNER JOIN song_genre AS sg ON sg.song_id = s.id
                           INNER JOIN genre AS g ON g.id = sg.genre_id
                           ORDER BY s.id DESC, a.name, g.name;
                           """;
        var songDetails = new Dictionary<int, (string Title, string Album, DateOnly ReleaseDate)>();
        var artistsBySongId = new Dictionary<int, List<Artist>>();
        var artistIdsBySongId = new Dictionary<int, HashSet<int>>();
        var genresBySongId = new Dictionary<int, List<Genre>>();
        var genreIdsBySongId = new Dictionary<int, HashSet<int>>();

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var idOrdinal = reader.GetOrdinal("id");
        var titleOrdinal = reader.GetOrdinal("title");
        var albumOrdinal = reader.GetOrdinal("album");
        var releaseDateOrdinal = reader.GetOrdinal("release_date");
        var artistIdOrdinal = reader.GetOrdinal("artist_id");
        var artistNameOrdinal = reader.GetOrdinal("artist_name");
        var genreIdOrdinal = reader.GetOrdinal("genre_id");
        var genreNameOrdinal = reader.GetOrdinal("genre_name");

        while (reader.Read())
        {
            var songId = reader.GetInt32(idOrdinal);
            if (!songDetails.ContainsKey(songId))
            {
                songDetails.Add(songId, (
                    reader.GetString(titleOrdinal),
                    reader.GetString(albumOrdinal),
                    DateOnly.FromDateTime(reader.GetDateTime(releaseDateOrdinal))));
                artistsBySongId.Add(songId, new List<Artist>());
                artistIdsBySongId.Add(songId, new HashSet<int>());
                genresBySongId.Add(songId, new List<Genre>());
                genreIdsBySongId.Add(songId, new HashSet<int>());
            }

            var artistId = reader.GetInt32(artistIdOrdinal);
            if (artistIdsBySongId[songId].Add(artistId))
            {
                artistsBySongId[songId].Add(new Artist(reader.GetString(artistNameOrdinal)));
            }

            var genreId = reader.GetInt32(genreIdOrdinal);
            if (genreIdsBySongId[songId].Add(genreId))
            {
                genresBySongId[songId].Add(new Genre(reader.GetString(genreNameOrdinal)));
            }
        }

        return songDetails.Select(pair =>
        {
            var details = pair.Value;
            return new Song(
                pair.Key,
                details.Title,
                artistsBySongId[pair.Key],
                genresBySongId[pair.Key],
                details.Album,
                details.ReleaseDate);
        }).ToList();
    }

    private static int GetOrCreateArtistId(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string artistName)
    {
        const string selectSql = "SELECT id FROM artist WHERE name = @name LIMIT 1;";

        using var selectCommand = new MySqlCommand(selectSql, connection, transaction);
        selectCommand.Parameters.AddWithValue("@name", artistName);
        var existingId = selectCommand.ExecuteScalar();

        if (existingId is not null and not DBNull)
        {
            return Convert.ToInt32(existingId);
        }

        const string insertSql = "INSERT INTO artist (name) VALUES (@name);";
        using var insertCommand = new MySqlCommand(insertSql, connection, transaction);
        insertCommand.Parameters.AddWithValue("@name", artistName);
        insertCommand.ExecuteNonQuery();

        return Convert.ToInt32(insertCommand.LastInsertedId);
    }

    private static int GetOrCreateGenreId(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string genreName)
    {
        const string selectSql = "SELECT id FROM genre WHERE name = @name LIMIT 1;";

        using var selectCommand = new MySqlCommand(selectSql, connection, transaction);
        selectCommand.Parameters.AddWithValue("@name", genreName);
        var existingId = selectCommand.ExecuteScalar();

        if (existingId is not null and not DBNull)
        {
            return Convert.ToInt32(existingId);
        }

        const string insertSql = "INSERT INTO genre (name) VALUES (@name);";
        using var insertCommand = new MySqlCommand(insertSql, connection, transaction);
        insertCommand.Parameters.AddWithValue("@name", genreName);
        insertCommand.ExecuteNonQuery();

        return Convert.ToInt32(insertCommand.LastInsertedId);
    }

    public int DeleteSong(int id)
    {
        const string sql = """
                           DELETE FROM song
                           WHERE id = @id;
                           """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var result = command.ExecuteNonQuery();
        Console.WriteLine($"{result}");

        return Convert.ToInt32(result);
    }

    public int UpdateSong(Song song)
    {
        throw new NotImplementedException();
    }
}