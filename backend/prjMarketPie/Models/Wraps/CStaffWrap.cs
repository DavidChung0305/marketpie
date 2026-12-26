using prjMarketPie.Models;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models.Wraps
{
    public class CStaffWrap
    {
        private Staff _staff;
        public Staff staff 
        {
            get { return _staff; }
            set { _staff = value; }
        }
        public CStaffWrap()
        {
            _staff = new Staff();
        }
        [Key]
        public int StaffId
        {
            get { return _staff.StaffId; }
            set { _staff.StaffId = value; }
        }

        public int AccountId
        {
            get { return _staff.AccountId; }
            set { _staff.AccountId = value; }
        }

        public int RoleId
        {
            get { return _staff.RoleId; }
            set { _staff.RoleId = value; }
        }

        public string StaffName
        {
            get { return _staff.StaffName; }
            set { _staff.StaffName = value; }
        }

        public string Phone
        {
            get { return _staff.Phone; }
            set { _staff.Phone = value; }
        }

        public DateOnly Birth
        {
            get { return _staff.Birth; }
            set { _staff.Birth = value; }
        }

        public DateTime CreatedTime
        {
            get { return _staff.CreatedTime; }
            set { _staff.CreatedTime = value; }
        }
    }
}
