using System;
using System.Data;
using System.Data.SqlClient;

namespace FootballManager
{
    public class PlayersRepository
    {
        // Метод за извличане, който поддържа филтри
        public DataTable GetPlayers(int? clubId = null, string position = null, string searchName = null)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                // Базовата заявка
                string sql = @"
                    SELECT p.PlayerId, p.FirstName, p.LastName, p.Position, 
                           c.Name as ClubName, p.Nationality, p.BirthDate, p.KitNumber, p.IsActive, p.CurrentClubId
                    FROM Players p
                    LEFT JOIN Clubs c ON p.CurrentClubId = c.ClubId
                    WHERE 1=1 "; // 1=1 ни помага лесно да лепим AND след това

                // Добавяме условия, само ако има филтър
                if (clubId.HasValue && clubId.Value > 0)
                    sql += " AND p.CurrentClubId = @cid";

                if (!string.IsNullOrEmpty(position) && position != "Всички")
                    sql += " AND p.Position = @pos";

                if (!string.IsNullOrEmpty(searchName))
                    sql += " AND (p.FirstName LIKE @name OR p.LastName LIKE @name)";

                sql += " ORDER BY p.LastName";

                SqlCommand cmd = new SqlCommand(sql, conn);

                // Закачаме параметрите
                if (clubId.HasValue && clubId.Value > 0)
                    cmd.Parameters.AddWithValue("@cid", clubId.Value);
                if (!string.IsNullOrEmpty(position) && position != "Всички")
                    cmd.Parameters.AddWithValue("@pos", position);
                if (!string.IsNullOrEmpty(searchName))
                    cmd.Parameters.AddWithValue("@name", "%" + searchName + "%"); // Търси съвпадение навсякъде в името

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void AddPlayer(Player p)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql = "INSERT INTO Players (FirstName, LastName, Position, Nationality, BirthDate, CurrentClubId, KitNumber, IsActive) VALUES (@fn, @ln, @pos, @nat, @bd, @cid, @kit, @act)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SetPlayerParameters(cmd, p);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePlayer(Player p)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql = "UPDATE Players SET FirstName=@fn, LastName=@ln, Position=@pos, Nationality=@nat, BirthDate=@bd, CurrentClubId=@cid, KitNumber=@kit, IsActive=@act WHERE PlayerId=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", p.PlayerId);
                SetPlayerParameters(cmd, p);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePlayer(int playerId)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Players WHERE PlayerId=@id", conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                cmd.ExecuteNonQuery();
            }
        }

        // Помощен метод, за да не пишем параметрите 2 пъти (DRY принцип)
        private void SetPlayerParameters(SqlCommand cmd, Player p)
        {
            cmd.Parameters.AddWithValue("@fn", p.FirstName);
            cmd.Parameters.AddWithValue("@ln", p.LastName);
            cmd.Parameters.AddWithValue("@pos", p.Position);
            cmd.Parameters.AddWithValue("@nat", string.IsNullOrEmpty(p.Nationality) ? (object)DBNull.Value : p.Nationality);
            cmd.Parameters.AddWithValue("@bd", p.BirthDate.HasValue ? (object)p.BirthDate.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@cid", p.CurrentClubId.HasValue ? (object)p.CurrentClubId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@kit", p.KitNumber.HasValue ? (object)p.KitNumber.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@act", p.IsActive);
        }
    }
}