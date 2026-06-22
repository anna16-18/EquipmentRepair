using System.Data;
using Npgsql;

namespace EquipmentRepair.Data
{
    public class DatabaseHelper
    {
        private readonly DbConnection db = new DbConnection();

        public DataTable ExecuteQuery(string query)
        {
            DataTable table = new DataTable();

            using (NpgsqlConnection connection = db.GetConnection())
            {
                connection.Open();

                using (NpgsqlDataAdapter adapter =
                       new NpgsqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public void ExecuteNonQuery(string query)
        {
            using (NpgsqlConnection connection = db.GetConnection())
            {
                connection.Open();

                using (NpgsqlCommand command =
                       new NpgsqlCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}