namespace PTD.ORM
{
    public class LDocumentType
    {
        public int DocumentTypeId { get; set; }
        public string DocumentType { get; set; }
        public bool? IndGenerated { get; set; }
        public bool? IndTemplate { get; set; }
        public bool? IndGlobal { get; set; }
        public bool? IndActive { get; set; }
    }
}
