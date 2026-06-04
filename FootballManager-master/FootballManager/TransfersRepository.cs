using System;
using System.Data;
using System.Data.SqlClient;

namespace FootballManager
{
    public class TransfersRepository
    {
        // Извличане на историята с опция за филтриране по клуб (Изискване по задание)
        public DataTable GetTransferHistory(int? filterClubId = null)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql = @"
                    SELECT t.TransferDate as 'Дата',
                           CONCAT(p.FirstName, ' ', p.LastName) as 'Играч',
                           c1.Name as 'От',
                           c2.Name as 'Към',
                           t.TransferFee as 'Цена'
                    FROM Transfers t
                    JOIN Players p ON t.PlayerId = p.PlayerId
                    LEFT JOIN Clubs c1 ON t.FromClubId = c1.ClubId
                    JOIN Clubs c2 ON t.ToClubId = c2.ClubId
                    WHERE 1=1";

                if (filterClubId.HasValue && filterClubId.Value > 0)
                {
                    sql += " AND (t.FromClubId = @clubId OR t.ToClubId = @clubId)";
                }

                sql += " ORDER BY t.TransferDate DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                if (filterClubId.HasValue && filterClubId.Value > 0)
                {
                    cmd.Parameters.AddWithValue("@clubId", filterClubId.Value);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Изпълнение на трансфер в АТОМАРНА ТРАНЗАКЦИЯ (Изнасяме твоята супер логика тук)
        public void ExecuteTransfer(Transfer transfer)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // 1. Запис в Историята (Transfers)
                    SqlCommand cmdInsert = conn.CreateCommand();
                    cmdInsert.Transaction = transaction;
                    cmdInsert.CommandText = @"INSERT INTO Transfers (PlayerId, FromClubId, ToClubId, TransferFee, TransferDate) 
                                             VALUES (@pid, @from, @to, @fee, @date)";

                    cmdInsert.Parameters.AddWithValue("@pid", transfer.PlayerId);
                    cmdInsert.Parameters.AddWithValue("@from", transfer.FromClubId.HasValue ? (object)transfer.FromClubId.Value : DBNull.Value);
                    cmdInsert.Parameters.AddWithValue("@to", transfer.ToClubId);
                    cmdInsert.Parameters.AddWithValue("@fee", transfer.TransferFee);
                    cmdInsert.Parameters.AddWithValue("@date", transfer.TransferDate);
                    cmdInsert.ExecuteNonQuery();

                    // 2. Обновяване на текущия клуб на Играча (Players)
                    SqlCommand cmdUpdate = conn.CreateCommand();
                    cmdUpdate.Transaction = transaction;
                    cmdUpdate.CommandText = "UPDATE Players SET CurrentClubId = @newClub WHERE PlayerId = @pid2";

                    cmdUpdate.Parameters.AddWithValue("@newClub", transfer.ToClubId);
                    cmdUpdate.Parameters.AddWithValue("@pid2", transfer.PlayerId);
                    cmdUpdate.ExecuteNonQuery();

                    // Ако всичко е минало успешно - commit-ваме
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback(); // При грешка връщаме всичко обратно
                    throw; // Препращаме грешката нагоре към UI слоя, за да я покаже в MessageBox
                }
            }
        }
    }
}