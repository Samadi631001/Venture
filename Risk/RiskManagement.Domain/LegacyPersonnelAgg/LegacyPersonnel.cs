namespace RiskManagement.Domain.LegacyPersonnelAgg;

public sealed class LegacyPersonnel : IArchiveRecord
{
    public int Id { get; set; }
    public int? PersonelNo { get; set; }
    public string? Fname { get; set; }
    public string? Lname { get; set; }
    public string? FatherName { get; set; }
    public string? BirthDate { get; set; }
    public string? MeliCode { get; set; }
    public int? FKPEmployKind { get; set; }
    public int? FKCompanyID { get; set; }
    public int? FKOfficeID { get; set; }
    public int? FKMadrakType { get; set; }
    public bool? Active { get; set; }
    public int? Vahed { get; set; }
    public int? FKPostID { get; set; }
    public string? Tel1 { get; set; }
    public string? Tel2 { get; set; }
    public string? AdressOther { get; set; }
    public int? FKGroup { get; set; }
}
