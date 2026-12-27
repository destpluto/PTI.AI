namespace PTD.ORM
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceAmount { get; set; }
        public string DiscountCodeId { get; set; }
    }
}
