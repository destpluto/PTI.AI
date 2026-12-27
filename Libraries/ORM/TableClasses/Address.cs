namespace PTD.ORM
{
    public class Address
    {
        public int AddressId { get; set; }
        public string Address2 { get; set; }
        public string County { get; set; }
        public string PostalCode { get; set; }
        public int? CountryId { get; set; }
    }
}
