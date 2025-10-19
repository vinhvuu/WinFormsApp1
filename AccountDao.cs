using MySql.Data.MySqlClient;
using System.Data;

namespace WinFormsApp1
{
    public class AccountDAO
    {
        public DataTable GetAllAccounts()
        {
            string sql = "SELECT * FROM Account";
            return DataHelper.ExecuteQuery(sql);
        }

        public bool AccountExists(string name)
        {
            string sql = "SELECT * FROM Account WHERE AccountName = @name";
            DataTable dt = DataHelper.ExecuteQuery(sql, new MySqlParameter("@name", name));
            return dt.Rows.Count > 0;
        }

        public int InsertAccount(string name, string password)
        {
            string sql = "INSERT INTO Account (AccountName, Password, Active) VALUES (@name, @pass, TRUE)";
            return DataHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@name", name),
                new MySqlParameter("@pass", password));
        }

        public int UpdatePassword(string name, string newPass)
        {
            string sql = "UPDATE Account SET Password = @newPass WHERE AccountName = @name";
            return DataHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@name", name),
                new MySqlParameter("@newPass", newPass));
        }

        public int DeleteInactiveAccounts()
        {
            string sql = "DELETE FROM Account WHERE Active = FALSE";
            return DataHelper.ExecuteNonQuery(sql);
        }

        public DataTable GetAccount(string name, string password)
        {
            string sql = "SELECT * FROM Account WHERE AccountName = @name AND Password = @pass AND Active = TRUE";
            return DataHelper.ExecuteQuery(sql,
                new MySqlParameter("@name", name),
                new MySqlParameter("@pass", password));
        }
    }
}
