using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient; // Assurez-vous d'avoir installé le package NuGet MySql.Data ou MySqlConnector
using System.Windows.Forms;

public class DBManager
{
	private MySqlConnection connection;
	private string connectionString;

	// Constructeur pour configurer la connexion
	public DBManager(string server, string port, string database, string username, string password)
	{
		connectionString = $"Server={server};Port={port};Database={database};Uid={username};Pwd={password};";
        connection = new MySqlConnection(connectionString);
	}

	// Fonction pour se connecter à la base de données
	public void Connect()
	{
		try
		{
			if (connection.State == ConnectionState.Closed)
			{
				connection.Open();
				Console.WriteLine("Connexion à la base de données réussie.");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Erreur lors de la connexion : {ex.Message}");
		}
	}

	// Optionnel : Fonction pour se déconnecter
	public void Disconnect()
	{
		if (connection != null && connection.State == ConnectionState.Open)
		{
			connection.Close();
			Console.WriteLine("Déconnexion réussie.");
		}
	}

	public bool TestConnection()
	{
		try
		{
			if (connection.State == ConnectionState.Closed)
			{
				connection.Open();
				Console.WriteLine("Connexion à la base de données réussie.");
				connection.Close();
				return true;
            }
		}
		catch (Exception ex)
		{
            MessageBox.Show(ex.Message, "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
		}
		return false;
    }

	private void EnsureOpen()
	{
		if (connection.State != ConnectionState.Open)
		{
			connection.Open();
		}
	}

	private bool CloseIfOpen(bool wasOpen)
	{
		if (!wasOpen && connection.State == ConnectionState.Open)
		{
			connection.Close();
			return true;
		}
		return false;
	}

	private static int GetInt32(IDataRecord r, string name) => r.GetInt32(r.GetOrdinal(name));
	private static int? GetNullableInt32(IDataRecord r, string name)
	{
		int i = r.GetOrdinal(name);
		return r.IsDBNull(i) ? null : r.GetInt32(i);
	}

	private static bool GetBool(IDataRecord r, string name)
	{
		int i = r.GetOrdinal(name);
		object v = r.GetValue(i);
		if (v is bool b) return b;
		if (v is sbyte sb) return sb != 0;
		if (v is byte by) return by != 0;
		return Convert.ToInt32(v) != 0;
	}

	private static string GetStringNullable(IDataRecord r, string name)
	{
		int i = r.GetOrdinal(name);
		return r.IsDBNull(i) ? null : r.GetString(i);
	}

	public List<Aisle> GetAisles()
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM aisle ORDER BY Id";
			using var reader = cmd.ExecuteReader();
			var result = new List<Aisle>();
			while (reader.Read())
			{
				result.Add(new Aisle(GetInt32(reader, "Id"), reader.GetString(reader.GetOrdinal("Name"))));
			}
			return result;
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public Aisle GetAisleById(int id)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM aisle WHERE Id = @id";
			cmd.Parameters.AddWithValue("@id", id);
			using var reader = cmd.ExecuteReader();
			if (!reader.Read()) return null;
			return new Aisle(GetInt32(reader, "Id"), reader.GetString(reader.GetOrdinal("Name")));
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public List<Author> GetAuthors()
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM author ORDER BY Id";
			using var reader = cmd.ExecuteReader();
			var result = new List<Author>();
			while (reader.Read())
			{
				result.Add(new Author(GetInt32(reader, "Id"), reader.GetString(reader.GetOrdinal("Name"))));
			}
			return result;
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public Author GetAuthorById(int id)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM author WHERE Id = @id";
			cmd.Parameters.AddWithValue("@id", id);
			using var reader = cmd.ExecuteReader();
			if (!reader.Read()) return null;
			return new Author(GetInt32(reader, "Id"), reader.GetString(reader.GetOrdinal("Name")));
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public List<Genre> GetGenres()
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM type ORDER BY Id";
			using var reader = cmd.ExecuteReader();
			var result = new List<Genre>();
			while (reader.Read())
			{
				result.Add(new Genre(GetInt32(reader, "Id"), reader.GetString(reader.GetOrdinal("Name"))));
			}
			return result;
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public Genre GetGenreById(int id)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM type WHERE Id = @id";
			cmd.Parameters.AddWithValue("@id", id);
			using var reader = cmd.ExecuteReader();
			if (!reader.Read()) return null;
			return new Genre(GetInt32(reader, "Id"), reader.GetString(reader.GetOrdinal("Name")));
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public List<Shelf> GetShelves()
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT s.Id, s.Aisle, s.Number, a.Name AS AisleName FROM shelf s INNER JOIN aisle a ON a.Id = s.Aisle ORDER BY s.Id";
			using var reader = cmd.ExecuteReader();
			var result = new List<Shelf>();
			while (reader.Read())
			{
				var aisle = new Aisle(GetInt32(reader, "Aisle"), reader.GetString(reader.GetOrdinal("AisleName")));
				result.Add(new Shelf(GetInt32(reader, "Id"), aisle, GetInt32(reader, "Number")));
			}
			return result;
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public Shelf GetShelfById(int id)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT s.Id, s.Aisle, s.Number, a.Name AS AisleName FROM shelf s INNER JOIN aisle a ON a.Id = s.Aisle WHERE s.Id = @id";
			cmd.Parameters.AddWithValue("@id", id);
			using var reader = cmd.ExecuteReader();
			if (!reader.Read()) return null;
			var aisle = new Aisle(GetInt32(reader, "Aisle"), reader.GetString(reader.GetOrdinal("AisleName")));
			return new Shelf(GetInt32(reader, "Id"), aisle, GetInt32(reader, "Number"));
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public List<Book> GetBooks()
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText =
				"SELECT b.Id, b.Title, b.ISBN, b.PublishYear, b.Available, b.CoverURL, " +
				"a.Id AS AuthorId, a.Name AS AuthorName, " +
				"t.Id AS TypeId, t.Name AS TypeName, " +
				"s.Id AS ShelfId, s.Number AS ShelfNumber, s.Aisle AS ShelfAisleId, al.Name AS ShelfAisleName " +
				"FROM book b " +
				"INNER JOIN author a ON a.Id = b.Author " +
				"INNER JOIN type t ON t.Id = b.Type " +
				"LEFT JOIN shelf s ON s.Id = b.Shelf " +
				"LEFT JOIN aisle al ON al.Id = s.Aisle " +
				"ORDER BY b.Id";
			using var reader = cmd.ExecuteReader();
			var result = new List<Book>();
			while (reader.Read())
			{
				var author = new Author(GetInt32(reader, "AuthorId"), reader.GetString(reader.GetOrdinal("AuthorName")));
				var genre = new Genre(GetInt32(reader, "TypeId"), reader.GetString(reader.GetOrdinal("TypeName")));
				Shelf shelf = null;
				int? shelfId = GetNullableInt32(reader, "ShelfId");
				if (shelfId.HasValue)
				{
					var aisle = new Aisle(GetInt32(reader, "ShelfAisleId"), reader.GetString(reader.GetOrdinal("ShelfAisleName")));
					shelf = new Shelf(shelfId.Value, aisle, GetInt32(reader, "ShelfNumber"));
				}

				result.Add(new Book(
					GetInt32(reader, "Id"),
					reader.GetString(reader.GetOrdinal("Title")),
					author,
					reader.GetString(reader.GetOrdinal("ISBN")),
					GetInt32(reader, "PublishYear"),
					genre,
					shelf,
					GetBool(reader, "Available"),
					GetStringNullable(reader, "CoverURL")));
			}
			return result;
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public Book GetBookById(int id)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText =
				"SELECT b.Id, b.Title, b.ISBN, b.PublishYear, b.Available, b.CoverURL, " +
				"a.Id AS AuthorId, a.Name AS AuthorName, " +
				"t.Id AS TypeId, t.Name AS TypeName, " +
				"s.Id AS ShelfId, s.Number AS ShelfNumber, s.Aisle AS ShelfAisleId, al.Name AS ShelfAisleName " +
				"FROM book b " +
				"INNER JOIN author a ON a.Id = b.Author " +
				"INNER JOIN type t ON t.Id = b.Type " +
				"LEFT JOIN shelf s ON s.Id = b.Shelf " +
				"LEFT JOIN aisle al ON al.Id = s.Aisle " +
				"WHERE b.Id = @id";
			cmd.Parameters.AddWithValue("@id", id);
			using var reader = cmd.ExecuteReader();
			if (!reader.Read()) return null;

			var author = new Author(GetInt32(reader, "AuthorId"), reader.GetString(reader.GetOrdinal("AuthorName")));
			var genre = new Genre(GetInt32(reader, "TypeId"), reader.GetString(reader.GetOrdinal("TypeName")));
			Shelf shelf = null;
			int? shelfId = GetNullableInt32(reader, "ShelfId");
			if (shelfId.HasValue)
			{
				var aisle = new Aisle(GetInt32(reader, "ShelfAisleId"), reader.GetString(reader.GetOrdinal("ShelfAisleName")));
				shelf = new Shelf(shelfId.Value, aisle, GetInt32(reader, "ShelfNumber"));
			}

			return new Book(
				GetInt32(reader, "Id"),
				reader.GetString(reader.GetOrdinal("Title")),
				author,
				reader.GetString(reader.GetOrdinal("ISBN")),
				GetInt32(reader, "PublishYear"),
				genre,
				shelf,
				GetBool(reader, "Available"),
				GetStringNullable(reader, "CoverURL"));
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public void UpdateBook(Book book)
	{
		if (book == null) throw new ArgumentNullException(nameof(book));

		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText =
				"UPDATE book SET Title=@title, ISBN=@isbn, PublishYear=@year, Available=@available, CoverURL=@cover, " +
				"Author=@authorId, Type=@typeId, Shelf=@shelfId " +
				"WHERE Id=@id";

			cmd.Parameters.AddWithValue("@id", book.Id);
			cmd.Parameters.AddWithValue("@title", book.Name ?? string.Empty);
			cmd.Parameters.AddWithValue("@isbn", book.Isbn ?? string.Empty);
			cmd.Parameters.AddWithValue("@year", book.PublishYear);
			cmd.Parameters.AddWithValue("@available", book.Available ? 1 : 0);
			cmd.Parameters.AddWithValue("@cover", (object?)book.CoverURL ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@authorId", book.Author?.Id ?? (object)DBNull.Value);
			cmd.Parameters.AddWithValue("@typeId", book.Genre?.Id ?? (object)DBNull.Value);
			cmd.Parameters.AddWithValue("@shelfId", book.Shelf?.Id ?? (object)DBNull.Value);

			cmd.ExecuteNonQuery();
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public void DeleteBook(int id)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "DELETE FROM book WHERE Id = @id";
			cmd.Parameters.AddWithValue("@id", id);
			cmd.ExecuteNonQuery();
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public int InsertAuthor(string authorName)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "INSERT INTO author (Name) VALUES (@name); SELECT LAST_INSERT_ID();";
			cmd.Parameters.AddWithValue("@name", authorName);
			return Convert.ToInt32(cmd.ExecuteScalar());
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public int InsertGenre(string genreName)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "INSERT INTO type (Name) VALUES (@name); SELECT LAST_INSERT_ID();";
			cmd.Parameters.AddWithValue("@name", genreName);
			return Convert.ToInt32(cmd.ExecuteScalar());
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

	public int InsertAisle(string aisleName)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText = "INSERT INTO aisle (Name) VALUES (@name); SELECT LAST_INSERT_ID();";
			cmd.Parameters.AddWithValue("@name", aisleName);
			return Convert.ToInt32(cmd.ExecuteScalar());
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}

   public void InsertBook(string title, int authorId, int genreId, string isbn, int publishYear, int? shelfId, string? coverUrl)
	{
		bool wasOpen = connection.State == ConnectionState.Open;
		try
		{
			EnsureOpen();
			using var cmd = connection.CreateCommand();
			cmd.CommandText =
				"INSERT INTO book (Title, Author, ISBN, PublishYear, Type, Shelf, Available, CoverURL) " +
				"VALUES (@title, @author, @isbn, @year, @type, @shelf, @available, @cover);";
			cmd.Parameters.AddWithValue("@title", title);
			cmd.Parameters.AddWithValue("@author", authorId);
         cmd.Parameters.AddWithValue("@isbn", isbn ?? string.Empty);
			cmd.Parameters.AddWithValue("@year", publishYear);
			cmd.Parameters.AddWithValue("@type", genreId);
			cmd.Parameters.AddWithValue("@shelf", shelfId.HasValue ? shelfId.Value : (object)DBNull.Value);
			cmd.Parameters.AddWithValue("@available", 1);
            cmd.Parameters.AddWithValue("@cover", string.IsNullOrWhiteSpace(coverUrl) ? (object)DBNull.Value : coverUrl);
			cmd.ExecuteNonQuery();
		}
		finally
		{
			CloseIfOpen(wasOpen);
		}
	}
}
