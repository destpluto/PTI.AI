namespace PTD.ORM
{
    public class Document
    {
        public int DocumentId { get; set; }
        public int? DocumentTypeId { get; set; }
        public string DocumentPath { get; set; }
        public string DocumentTitle { get; set; }
        public bool? IndActive { get; set; }
    }
}
