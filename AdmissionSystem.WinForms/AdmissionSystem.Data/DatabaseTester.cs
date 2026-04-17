using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace AdmissionSystem.Data
{
    public static class DatabaseTester
    {
        public static bool CanConnect()
        {
            try
            {
                using var connection = DbConnectionFactory.GetConnection();
                connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}