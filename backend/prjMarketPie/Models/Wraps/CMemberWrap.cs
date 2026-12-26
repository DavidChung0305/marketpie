using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models.Wraps
{
    public class CMemberWrap
    {
        private Member _member;
        public Member member
        {
            get { return _member; }
            set { _member = value; }
        }
        public CMemberWrap()
        {
            _member = new Member();
        }
        [Key]
        public int MemberId
        {
            get { return _member.MemberId; }
            set { _member.MemberId = value; }
        }

        public int AccountId
        {
            get { return _member.AccountId; }
            set { _member.AccountId = value; }
        }

        public int RoleId
        {
            get { return _member.RoleId; }
            set { _member.RoleId = value; }
        }

        public string Name
        {
            get { return _member.Name; }
            set { _member.Name = value; }
        }

        public string? NickName
        {
            get { return _member.NickName; }
            set { _member.NickName = value; }
        }

        public string? Phone
        {
            get { return _member.Phone; }
            set { _member.Phone = value; }
        }

        public string? ProfileImage
        {
            get { return _member.ProfileImage; }
            set { _member.ProfileImage = value; }
        }

        public DateTime CreatedTime
        {
            get { return _member.CreatedTime; }
            set { _member.CreatedTime = value; }
        }
    }
}
