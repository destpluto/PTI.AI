namespace PTD.ORM
{
    public class Appeal
    {
        public int AppealId { get; set; }
        public int? Year { get; set; }
        public int? StatusId { get; set; }
        public double? RequestedAmount { get; set; }
        public string DocketNumber { get; set; }
        public double? ResultAmount { get; set; }
        public string ResultDetermination { get; set; }
        public int? ResultId { get; set; }
        public int? ReasonId { get; set; }
        public string PinResult { get; set; }
        public DateTime? ResultDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? UserId { get; set; }
    }
}
