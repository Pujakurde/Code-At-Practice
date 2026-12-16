using MySqlConnector;
using System;
using System.Data;

namespace ADONetDemo
{
    internal class Program
    {
        private static readonly string constr = "server=localhost;uid=root;pwd=Success@1234#;database=bookdb;";

        public static void DisplayData()
        {
            using (MySqlConnection con = new MySqlConnection(constr))
            {
                string query = "SELECT bookid, title, price FROM bookdb.books;";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Book List ---");
                        while (dr.Read())
                        {
                            Console.WriteLine($"BookID: {dr.GetInt32("bookid")} | Book Name: {dr.GetString("title")} | Price: {dr.GetDecimal("price")}");
                        }
                    }
                }
            }
        }

        public static void InsertData()
        {
            Console.Write("Enter Book Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Book Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("Invalid price entered.");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(constr))
            {
                string query = "INSERT INTO bookdb.books (title, price) VALUES (@title, @price);";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@price", price);
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine(rowsAffected > 0 ? "Book inserted successfully!" : "Insert failed.");
                }
            }
        }

        public static void UpdateData()
        {
            Console.Write("Enter Book ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Invalid Book ID.");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(constr))
            {
                string query = "UPDATE bookdb.books SET price = @price WHERE bookid = @bookid;";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@price", 300);
                    cmd.Parameters.AddWithValue("@bookid", bookId);
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine(rowsAffected > 0 ? "Book price updated successfully!" : "Book ID not found.");
                }
            }
        }

        public static void DeleteData()
        {
            Console.Write("Enter Book ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Invalid Book ID.");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(constr))
            {
                string query = "DELETE FROM bookdb.books WHERE bookid = @bookid;";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@bookid", bookId);
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine(rowsAffected > 0 ? "Book deleted successfully!" : "Book ID not found.");
                }
            }
        }

        static void Main(string[] args)
        {
            int ch;
            do
            {
                Console.WriteLine("\n==== Book Management System =====");
                Console.WriteLine("1. Display Books");
                Console.WriteLine("2. Insert Books");
                Console.WriteLine("3. Update Book Price");
                Console.WriteLine("4. Delete Books");
                Console.WriteLine("5. Exit");
                Console.Write("\nEnter your Choice: ");

                if (!int.TryParse(Console.ReadLine(), out ch))
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                    continue;
                }

                switch (ch)
                {
                    case 1: DisplayData(); break;
                    case 2: InsertData(); break;
                    case 3: UpdateData(); break;
                    case 4: DeleteData(); break;
                    case 5: Console.WriteLine("Exiting..."); break;
                    default: Console.WriteLine("Invalid choice! Please select 1-5."); break;
                }
            } while (ch != 5);
        }
    }
}
