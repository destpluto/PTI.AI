namespace PTD.ORM
{
    public class LTownship
    {
        public int TownshipId { get; set; }
        public int? TriennialId { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Md5sum { get; set; }
        public string FilePath { get; set; }
    }
}
