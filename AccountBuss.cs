using System.Data;

namespace WinFormsApp1
{
    public class AccountBUS
    {
        AccountDAO dao = new AccountDAO();

        public bool Login(string name, string password)
        {
            DataTable dt = dao.GetAccount(name, password);
            return dt.Rows.Count > 0;
        }

        public bool Register(string name, string password)
        {
            if (dao.AccountExists(name))
                return false;

            int result = dao.InsertAccount(name, password);
            return result > 0;
        }

        public bool ChangePassword(string name, string newPassword)
        {
            int result = dao.UpdatePassword(name, newPassword);
            return result > 0;
        }

        public int DeleteInactiveAccounts()
        {
            return dao.DeleteInactiveAccounts();
        }
    }
}
