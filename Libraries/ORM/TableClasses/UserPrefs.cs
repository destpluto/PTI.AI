namespace PTD.ORM
{
    public class UserPrefs
    {
        public int UserId { get; set; }
        public string ImageFile { get; set; }
        public bool? IndOptOut { get; set; }
        public bool? IndDoNotContact { get; set; }
        public int? PrimaryContactMethod { get; set; }
    }
}
