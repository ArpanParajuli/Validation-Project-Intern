using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace validator.DTOs
{
    public class CreateStudentDto
    {
        // 1. Personal Info
        [Required]
        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        public string? BirthPlace { get; set; }

        [Required]
        public string Nationality { get; set; } = "Nepali";

        [Required]
        public string CitizenshipNumber { get; set; } = string.Empty;

        [Required]
        public DateTime CitizenshipIssueDate { get; set; } = DateTime.UtcNow;

        public string? CitizenshipIssueDistrict { get; set; }

        [EmailAddress]
        public string? Email { get; set; } = string.Empty;

        public string? AlternateEmail { get; set; }

        [Required]
        public string PrimaryMobile { get; set; } = string.Empty;

        public string? SecondaryMobile { get; set; }

        [Required]
        public string EmergencyContactName { get; set; } = string.Empty;

        [Required]
        public string EmergencyContactRelation { get; set; } = string.Empty;

        [Required]
        public string EmergencyContactNumber { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        public string? BloodGroup { get; set; }

        public string? MaritalStatus { get; set; }

        public string? Religion { get; set; }

        [Required]
        public string Ethnicity { get; set; } = string.Empty;

        public string? DisabilityStatus { get; set; }

        public string? DisabilityType { get; set; }

        public int? DisabilityPercentage { get; set; }

        // 2. Address Details
        [Required]
        public AddressDto PermanentAddress { get; set; } = new AddressDto();

        public AddressDto? TemporaryAddress { get; set; }

        public bool IsTemporarySameAsPermanent { get; set; } = true;

        // 3. Parents & Guardian
        [Required]
        public ParentDto Father { get; set; } = new ParentDto();

        [Required]
        public ParentDto Mother { get; set; } = new ParentDto();

        public GuardianDto? Guardian { get; set; }

        // 4. Academic Details
        [Required]
        public AcademicInfoDto AcademicInfo { get; set; } = new AcademicInfoDto();

        public List<QualificationDto> PreviousQualifications { get; set; } = new List<QualificationDto>();

        // 5. Financial Details
        [Required]
        public FinancialInfoDto FinancialInfo { get; set; } = new FinancialInfoDto();

        // 6. Extracurricular & Other
        public ExtracurricularsDto? Extracurriculars { get; set; }

        // 7. Documents
        public DocumentUploadsDto? Documents { get; set; }

        // 8. Declaration
        [Required]
        public bool DeclarationAccepted { get; set; }

        [Required]
        public DateTime DateOfApplication { get; set; } = DateTime.UtcNow;

        public string? Place { get; set; }
    }

    public class AddressDto
    {
        [Required]
        public string Province { get; set; } = string.Empty;

        [Required]
        public string District { get; set; } = string.Empty;

        [Required]
        public string Municipality { get; set; } = string.Empty;

        [Required]
        public string WardNumber { get; set; } = "0";

        [Required]
        public string Tole { get; set; } = string.Empty;

        [Required]
        public string HouseNumber { get; set; } = string.Empty;
    }

    public class ParentDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Mobile { get; set; } = string.Empty;

        public string? Occupation { get; set; }

        public string? Designation { get; set; }

        public string? Organization { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }

    public class GuardianDto : ParentDto
    {
        [Required]
        public string Relation { get; set; } = string.Empty;
    }

    public class AcademicInfoDto
    {
        [Required]
        public string Faculty { get; set; } = string.Empty;

        [Required]
        public string Program { get; set; } = string.Empty;

        [Required]
        public string Level { get; set; } = string.Empty;

        [Required]
        public string AcademicYear { get; set; } = string.Empty;

        [Required]
        public string Semester { get; set; } = string.Empty;

        [Required]
        public string Section { get; set; } = string.Empty;

        [Required]
        public string AcademicStatus { get; set; } = "Active";

        [Required]
        public string RollNumber { get; set; } = string.Empty;

        [Required]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        public DateTime EnrollDate { get; set; } = DateTime.UtcNow;
    }

    public class QualificationDto
    {
        [Required]
        public string QualificationName { get; set; } = string.Empty;

        [Required]
        public string Board { get; set; } = string.Empty;

        [Required]
        public string Institution { get; set; } = string.Empty;

        [Required]
        public string PassedYear { get; set; } = string.Empty;

        public string? GPA { get; set; }

        public string? MarksheetUrl { get; set; }
    }

    public class FinancialInfoDto
    {
        [Required]
        public string FeeCategory { get; set; } = string.Empty;

        [Required]
        public decimal ScholarshipAmount { get; set; } = 0;

        [Required]
        public string ScholarshipType { get; set; } = string.Empty;

        [Required]
        public string ScholarshipProvider { get; set; } = string.Empty;

        [Required]
        public string AccountHolderName { get; set; } = string.Empty;

        
        public string? BankName { get; set; } = string.Empty;

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        public string Branch { get; set; } = string.Empty;
    }

    public class ExtracurricularsDto
    {
        public List<string>? Interests { get; set; }

        public string? OtherInterest { get; set; }

        public string? Awards { get; set; }

        public string? HostellerOrDayScholar { get; set; }

        public string? TransportationMethod { get; set; }
    }

    public class DocumentUploadsDto
    {
        public string? PhotoUrl { get; set; }

        public string? SignatureUrl { get; set; }

        public string? CitizenshipCopyUrl { get; set; }

        public string? CharacterCertificateUrl { get; set; }
    }
}
