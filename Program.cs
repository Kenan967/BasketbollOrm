
using BasketbollOrm.Models;
using Microsoft.Data.SqlClient;

namespace BasketbollOrm
{
    public class Program
    {
        static string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Ball_Db;Trusted_Connection=True";
        public static List<Player> GetPlayers()
        {
            List<Player> players = new List<Player>();
            using (var connection = new SqlConnection(ConnectionString))
            {
                var data = connection.Query<Player>("SELECT * FROM Players");
                players = data.ToList();
                return players;
            }
        }

        public static int GetPlayerCount()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                return connection.ExecuteScalar<int>("SELECT  COUNT(*) FROM Players");
            }
        }

        public static int GetMinScore()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                return connection.ExecuteScalar<int>("SELECT  MIN(Score) FROM Players");
            }
        }

        public static int GetMaxScore()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                return connection.ExecuteScalar<int>("SELECT  MAX(SCORE) FROM Players");
            }
        }

        public static double GetAvgScore()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                return connection.ExecuteScalar<double>("SELECT  AVG(Score) FROM Players");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine($"Players Count : {GetPlayerCount()}");
            Console.WriteLine($"Min Score : {GetMinScore()}");
            Console.WriteLine($"Max Score : {GetMaxScore()}");
            Console.WriteLine($"Avarage Score : {GetAvgScore()}");
        }
    }
}