namespace PTD.ORM
{
    public class Property
    {
        public int PropertyID { get; set; }
        public string Pin { get; set; }
        public string HouseNumber { get; set; }
        public string StreetDirection { get; set; }
        public string StreetName { get; set; }
        public string StreetDesignation { get; set; }
        public string Apartment { get; set; }
        public string City { get; set; }
        public int? StateID { get; set; }
        public string ZipCode { get; set; }
        public int? CountyID { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string ImageFile { get; set; }
        public int? ClassID { get; set; }
        public int TownID { get; set; }
        public int? NeighborhoodID { get; set; }
        public double? Volume { get; set; }
        public string AptDesc { get; set; }
        public string TaxCode { get; set; }
        public string ResType { get; set; }
        public bool? IndLandmark { get; set; }
        public bool? IndMulti { get; set; }
        public bool? IndProrate { get; set; }
        public bool? IndPartial { get; set; }
        public bool? IndBoard { get; set; }
        public double? HomeImpYear { get; set; }
        public bool? IndOpenSpace { get; set; }
        public bool? IndUnique { get; set; }
        public string BldgUse { get; set; }
        public bool? IndDivision { get; set; }
        public double? DivisionYear { get; set; }
        public string DivisionTrans { get; set; }
        public int? AppealCount { get; set; }
        public string CommUnits { get; set; }
        public int? ConstructionID { get; set; }
        public int? FullBaths { get; set; }
        public int? HalfBaths { get; set; }
        public int? BasementID { get; set; }
        public int? AtticID { get; set; }
        public bool? IndCentralAir { get; set; }
        public int? Fireplaces { get; set; }
        public int? Age { get; set; }
        public double? BuildingSF { get; set; }
        public double? LandSF { get; set; }
        public string TotalCommBuildingSF { get; set; }
        public string TotalUnits { get; set; }
        public bool? IndDeleted { get; set; }
        public int? ResstypeID { get; set; }
        public int? BldgUseID { get; set; }
        public int? GaragetypeID { get; set; }
        public string GooglePlaceID { get; set; }
    }
}
