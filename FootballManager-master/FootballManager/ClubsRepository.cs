using System;
using System.Data;
using System.Data.SqlClient;

namespace FootballManager
{
    public class ClubsRepository
    {
        // Взимане на всички клубове
        public DataTable GetAllClubs()
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Clubs", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Добавяне на нов клуб
        public void AddClub(Club club)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Clubs (Name, City, Stadium, FoundedYear) VALUES (@n, @c, @s, @y)", conn);
                cmd.Parameters.AddWithValue("@n", club.Name);
                cmd.Parameters.AddWithValue("@c", club.City);
                cmd.Parameters.AddWithValue("@s", club.Stadium);
                cmd.Parameters.AddWithValue("@y", club.FoundedYear.HasValue ? (object)club.FoundedYear.Value : DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        // Редактиране на клуб
        public void UpdateClub(Club club)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Clubs SET Name=@n, City=@c, Stadium=@s, FoundedYear=@y WHERE ClubId=@id", conn);
                cmd.Parameters.AddWithValue("@id", club.ClubId);
                cmd.Parameters.AddWithValue("@n", club.Name);
                cmd.Parameters.AddWithValue("@c", club.City);
                cmd.Parameters.AddWithValue("@s", club.Stadium);
                cmd.Parameters.AddWithValue("@y", club.FoundedYear.HasValue ? (object)club.FoundedYear.Value : DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        // Изтриване на клуб
        public void DeleteClub(int clubId)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Clubs WHERE ClubId = @id", conn);
                cmd.Parameters.AddWithValue("@id", clubId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}