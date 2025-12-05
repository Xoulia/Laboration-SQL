using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace Laboration_SQL
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.WriteLine("Välkommen till inloggningssidan!");

                Console.WriteLine("Välj ett val");
                Console.WriteLine("1. Registrera dig");
                Console.WriteLine("2. Logga in");
                Console.WriteLine("3. Avsluta");
                Console.Write("Ange ditt val ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    SignUp();
                }

                else if (choice == "2")
                {
                    LogIn();
                }
                else if (choice == "3")
                {
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine("Ogiltigt val. Försök igen.");
                }

            }
        }


        static void SignUp()
        {
            Console.Write("Ange användarnamn: ");
            string username = Console.ReadLine();
            Console.Write("Ange lösenord: ");
            string password = Console.ReadLine();
            User newUser = new User
            {
                id = Guid.NewGuid().ToString(),
                Username = username,
                Password = password
            };
            userData.AddUser(newUser);
            Console.WriteLine("Registrering lyckades!");
        }

        static void LogIn()
        {
            Console.Write("Ange användarnamn: ");
            string username = Console.ReadLine();
            Console.Write("Ange lösenord: ");
            string password = Console.ReadLine();
            User existingUser = userData.GetUser(username);
            if (existingUser != null && existingUser.Password == password)
            {
                Console.WriteLine("Inloggning lyckades!");
            }
            else
            {
                Console.WriteLine("Ogiltigt användarnamn eller lösenord.");
            }
        }
        public class User
        {
            public required string id { get; set; }
            public required string Username { get; set; }
            public required string Password { get; set; }
        }

        public static class userData
        {
            public static void AddUser(User user)
            {
                // Kod för att lägga till användare i databasen
                string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO UserL (id, Username, Password) VALUES (@id, @Username, @Password)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", user.id);
                        command.Parameters.AddWithValue("@Username", user.Username);
                        command.Parameters.AddWithValue("@Password", user.Password);
                        command.ExecuteNonQuery();
                    }
                }
            }

            public static User GetUser(string username)
            {

                // Kod för att hämta användare från databasen
                string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT id, Username, Password FROM UserL WHERE Username = @Username";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    id = reader["id"].ToString()!,
                                    Username = reader["Username"].ToString()!,
                                    Password = reader["Password"].ToString()!
                                };
                            }
                        }
                    }
                }
                return null;
            }

            public static void RemoveUser(string username)
            {
                // Kod för att ta bort användare från databasen
                string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM UserL WHERE Username = @Username";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            Console.WriteLine("Användare borttagen.");
                        }

                        else
                        {
                            Console.WriteLine("Användare hittades inte.");
                        }
                    }
                }
            }

            public static void UpdateUser(User user)
            {
                // Kod för att uppdatera användare i databasen
                string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE UserL SET Password = @Password WHERE Username = @Username";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Password", user.Password);
                        command.Parameters.AddWithValue("@Username", user.Username);

                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            Console.WriteLine("Användare uppdaterad.");
                        }
                        else
                        {
                            Console.WriteLine("Användare hittades inte.");
                        }
                    }
                }
            }

        }
    }
}
