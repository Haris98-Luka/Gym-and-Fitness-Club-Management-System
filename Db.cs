using System.Data;
using System.Data.SqlClient;

namespace Gym_and_Fitness_Club_Management_System_1
{
    public static class Db
    {
        // CHANGE ONLY THIS LINE: put your own SQL Server name after "Server="
        public static string ConnStr = @"Server=(localdb)\MSSQLLocalDB;Database=GymDB;Trusted_Connection=True;";

        // Runs a SELECT and returns the rows as a table
        public static DataTable Query(string sql)
        {
            DataTable table = new DataTable();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                adapter.Fill(table);
            }
            return table;
        }

        // Runs a SELECT that gives one value (like COUNT or SUM)
        public static object Scalar(string sql)
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                return cmd.ExecuteScalar();
            }
        }

        // Runs INSERT / UPDATE / DELETE. The values go in "parameters" (@name, @age ...)
        public static int Run(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
