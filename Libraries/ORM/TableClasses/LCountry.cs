namespace PTD.ORM
{
    public class LCountry
    {
        public int CountryId { get; set; }
        public string CountryFullName { get; set; }
        public string Alpha2 { get; set; }
        public string Alpha3 { get; set; }
        public int? NumericCode { get; set; }
        public string InternetTld { get; set; }
    }
}
