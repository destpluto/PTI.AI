namespace PTD.ORM
{
    public class PropertySale
    {
        public int SaleId { get; set; }
        public int? DeedCodeId { get; set; }
        public double? DeedType { get; set; }
        public string SaleName { get; set; }
        public DateTime? SaleDate { get; set; }
        public double? SaleAmount { get; set; }
    }
}
