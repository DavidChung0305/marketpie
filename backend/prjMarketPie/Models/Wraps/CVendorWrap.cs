using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models.Wraps
{
    public class CVendorWrap
    {
        private Vendor _vendor;
        public Vendor vendor
        {
            get { return _vendor; }
            set { _vendor = value; }
        }
        public CVendorWrap()
        { 
            _vendor = new Vendor();
        }
        [Key]
        public int VendorId
        {
            get { return _vendor.VendorId; }
            set { _vendor.VendorId = value; }
        }

        public int AccountId
        {
            get { return _vendor.AccountId; }
            set { _vendor.AccountId = value; }
        }

        public int RoleId
        {
            get { return _vendor.RoleId; }
            set { _vendor.RoleId = value; }
        }

        public string VendorName
        {
            get { return _vendor.VendorName; }
            set { _vendor.VendorName = value; }
        }

        public string ContactName
        {
            get { return _vendor.ContactName; }
            set { _vendor.ContactName = value; }
        }

        public string ContactPhone
        {
            get { return _vendor.ContactPhone; }
            set { _vendor.ContactPhone = value; }
        }

        public string Email
        {
            get { return _vendor.Email; }
            set { _vendor.Email = value; }
        }

        public string? Description
        {
            get { return _vendor.Description; }
            set { _vendor.Description = value; }
        }

        public string? LogoImage
        {
            get { return _vendor.LogoImage; }
            set { _vendor.LogoImage = value; }
        }

        public string? VendorWeb
        {
            get { return _vendor.VendorWeb; }
            set { _vendor.VendorWeb = value; }
        }

        public string? TaxId
        {
            get { return _vendor.TaxId; }
            set { _vendor.TaxId = value; }
        }

        public DateTime CreatedTime
        {
            get { return _vendor.CreatedTime; }
            set { _vendor.CreatedTime = value; }
        }

        [DisplayName("攤位主要分類")]
        public int? CategoryId
        {
            get { return _vendor.CategoryId; }
            set { _vendor.CategoryId = value; }
        }
    }
}
