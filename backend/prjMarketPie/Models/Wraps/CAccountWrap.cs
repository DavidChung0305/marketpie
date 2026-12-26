using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models.Wraps
{
    public class CAccountWrap
    {
        private Account _account;
        public Account account 
        { 
            get { return _account; } 
            set { _account = value; } 
        }
        public CAccountWrap()
        { 
            _account = new Account();
        }
        [Key]
        public int AccountId 
        {
            get { return _account.AccountId; }
            set { _account.AccountId = value; }
        }

        public string AccountEmail
        {
            get { return _account.AccountEmail; }
            set { _account.AccountEmail = value; }
        }

        public string Password
        {
            get { return _account.Password; }
            set { _account.Password = value; }
        }

        public int Status
        {
            get { return _account.Status; }
            set { _account.Status = value; }
        }

        public DateTime CreatedTime
        {
            get { return _account.CreatedTime; }
            set { _account.CreatedTime = value; }
        }

        public DateTime? LastLogIn
        {
            get { return _account.LastLogIn; }
            set { _account.LastLogIn = value; }
        }
    }
}
