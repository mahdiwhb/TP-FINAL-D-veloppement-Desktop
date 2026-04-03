namespace GestionnaireLivresWPF.Data
{
    using Models;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SQLite;
    using System.IO;

    public class LivreRepository
    {
        private readonly string _connectionString;

        public LivreRepository(string dbPath = "livres.db")
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
            InitialiserBase();
        }

        public void InitialiserBase()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS livres (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        titre TEXT NOT NULL,
                        auteur TEXT NOT NULL,
                        annee INTEGER,
                        genre TEXT NOT NULL DEFAULT 'Autre',
                        lu INTEGER NOT NULL DEFAULT 0
                    )";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Livre> GetAll()
        {
            var livres = new List<Livre>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT id, titre, auteur, annee, genre, lu FROM livres ORDER BY titre";
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            livres.Add(new Livre
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Titre = reader["titre"].ToString() ?? "",
                                Auteur = reader["auteur"].ToString() ?? "",
                                Annee = Convert.ToInt32(reader["annee"]),
                                Genre = reader["genre"].ToString() ?? "Autre",
                                Lu = Convert.ToBoolean(Convert.ToInt32(reader["lu"]))
                            });
                        }
                    }
                }
            }
            return livres;
        }

        public List<Livre> GetByRecherche(string terme)
        {
            var livres = new List<Livre>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT id, titre, auteur, annee, genre, lu FROM livres
                    WHERE titre LIKE @terme OR auteur LIKE @terme
                    ORDER BY titre";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@terme", $"%{terme}%");
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            livres.Add(new Livre
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Titre = reader["titre"].ToString() ?? "",
                                Auteur = reader["auteur"].ToString() ?? "",
                                Annee = Convert.ToInt32(reader["annee"]),
                                Genre = reader["genre"].ToString() ?? "Autre",
                                Lu = Convert.ToBoolean(Convert.ToInt32(reader["lu"]))
                            });
                        }
                    }
                }
            }
            return livres;
        }

        public void Add(Livre livre)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                    INSERT INTO livres (titre, auteur, annee, genre, lu)
                    VALUES (@titre, @auteur, @annee, @genre, @lu)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@titre", livre.Titre);
                    command.Parameters.AddWithValue("@auteur", livre.Auteur);
                    command.Parameters.AddWithValue("@annee", livre.Annee);
                    command.Parameters.AddWithValue("@genre", livre.Genre);
                    command.Parameters.AddWithValue("@lu", livre.Lu ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Livre livre)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                    UPDATE livres
                    SET titre = @titre, auteur = @auteur, annee = @annee, genre = @genre, lu = @lu
                    WHERE id = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@titre", livre.Titre);
                    command.Parameters.AddWithValue("@auteur", livre.Auteur);
                    command.Parameters.AddWithValue("@annee", livre.Annee);
                    command.Parameters.AddWithValue("@genre", livre.Genre);
                    command.Parameters.AddWithValue("@lu", livre.Lu ? 1 : 0);
                    command.Parameters.AddWithValue("@id", livre.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM livres WHERE id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void ExportToCSV(string filePath)
        {
            var livres = GetAll();
            using (var writer = new System.IO.StreamWriter(filePath))
            {
                writer.WriteLine("Titre;Auteur;Annee;Genre;Lu");
                foreach (var livre in livres)
                {
                    writer.WriteLine($"{livre.Titre};{livre.Auteur};{livre.Annee};{livre.Genre};{(livre.Lu ? "true" : "false")}");
                }
            }
        }
    }
}
