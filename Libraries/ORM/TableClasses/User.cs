namespace PTD.ORM
{
    public class User
    {
        public int ID { get; set; }
        public string Salutation { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte? Gender { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int? FirmID { get; set; }
        public int? UserTypeID { get; set; }
        public string JobTitle { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string HomePhone { get; set; }
        public string MobilePhone { get; set; }
        public string Fax { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? IndActive { get; set; }
        public string ResetGuid { get; set; }
        public DateTime? ResetCreated { get; set; }
    }
}
