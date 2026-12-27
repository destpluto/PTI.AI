namespace PTD.ORM
{
    public class SessionTrack
    {
        public int PageId { get; set; }
        public string SessionId { get; set; }
        public string PageVisit { get; set; }
        public bool? IndFormSubmission { get; set; }
        public DateTime? PageLoadTime { get; set; }
        public string Querystring { get; set; }
        public string Formdata { get; set; }
    }
}
