using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models.Wraps
{
    public class COrganizerWrap
    {
        private Organizer _organizer;
        public Organizer organizer 
        { 
            get { return _organizer; } 
            set { _organizer = value; } 
        }
        public COrganizerWrap()
        {
            _organizer = new Organizer();
        }
        [Key]
        public int OrganizerId
        {
            get { return _organizer.OrganizerId; }
            set { _organizer.OrganizerId = value; }
        }

        public int AccountId
        {
            get { return _organizer.AccountId; }
            set { _organizer.AccountId = value; }
        }

        public int RoleId
        {
            get { return _organizer.RoleId; }
            set { _organizer.RoleId = value; }
        }

        public string OrganizerName
        {
            get { return _organizer.OrganizerName; }
            set { _organizer.OrganizerName = value; }
        }

        public string ContactName
        {
            get { return _organizer.ContactName; }
            set { _organizer.ContactName = value; }
        }

        public string ContactPhone
        {
            get { return _organizer.ContactPhone; }
            set { _organizer.ContactPhone = value; }
        }

        public string Email
        {
            get { return _organizer.Email; }
            set { _organizer.Email = value; }
        }

        public string? Description
        {
            get { return _organizer.Description; }
            set { _organizer.Description = value; }
        }

        public string? LogoImage
        {
            get { return _organizer.LogoImage; }
            set { _organizer.LogoImage = value; }
        }

        public string? OrganizerWeb
        {
            get { return _organizer.OrganizerWeb; }
            set { _organizer.OrganizerWeb = value; }
        }

        public string? TaxId
        {
            get { return _organizer.TaxId; }
            set { _organizer.TaxId = value; }
        }

        public DateTime CreatedTime
        {
            get { return _organizer.CreatedTime; }
            set { _organizer.CreatedTime = value; }
        }
    }
}
