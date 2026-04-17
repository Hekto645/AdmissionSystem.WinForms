using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Npgsql;

namespace AdmissionSystem.Data
{
    public static class DbConnectionFactory
    {
        private static readonly string connectionString =
            "Host=localhost;Port=5432;Database=zadanie;Username=postgres;Password=postgres;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}