using Npgsql;

namespace EquipmentRepair.Data
{
    public class DbConnection
    {
        private readonly string connectionString =
            "Host=localhost;Port=5432;Database=equipment_repair_db;Username=postgres;Password=12345";

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}