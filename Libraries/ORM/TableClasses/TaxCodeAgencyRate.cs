namespace PTD.ORM
{
    public class TaxCodeAgencyRate
    {
        public int Id { get; set; }
        public string Taxcode { get; set; }
        public string Agency { get; set; }
        public string AgencyName { get; set; }
        public double? AgencyRate { get; set; }
        public double? TaxcodeRate { get; set; }
    }
}
