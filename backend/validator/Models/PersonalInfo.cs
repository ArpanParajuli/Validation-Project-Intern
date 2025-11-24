public class PersonalInfo
{
    public int Id { get; set; }

    public string? ImageUrl { get; set; }

    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }

    public DateTime DateOfBirth { get; set; }
    public string? BirthPlace { get; set; }

    public string Nationality { get; set; } = "Nepali";

    public string? CitizenshipNumber { get; set; }
    public DateTime CitizenshipIssueDate { get; set; }
    public string? CitizenshipIssueDistrict { get; set; }

    public string? Email { get; set; }
    public string? AlternateEmail { get; set; }

    public string? PrimaryMobile { get; set; }
    public string? SecondaryMobile { get; set; }

    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactRelation { get; set; }
    public string? EmergencyContactNumber { get; set; }

    public string? Gender { get; set; }
    public string? BloodGroup { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Religion { get; set; }
    public string? Ethnicity { get; set; }

    public string? DisabilityStatus { get; set; }
    public string? DisabilityType { get; set; }
    public int? DisabilityPercentage { get; set; }
}
