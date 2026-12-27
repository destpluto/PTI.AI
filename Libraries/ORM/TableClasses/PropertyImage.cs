namespace PTD.ORM
{
    public class PropertyImage
    {
        public int ImageId { get; set; }
        public string RelPath { get; set; }
        public string AbsPath { get; set; }
        public int? Priority { get; set; }
        public int? SourceId { get; set; }
        public bool? IndActive { get; set; }
    }
}
