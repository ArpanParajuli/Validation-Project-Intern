

namespace validator.Models
{
   public class Student
    {
        public int Id { get; set; }
        public int PersonalInfoId { get; set; }
        public PersonalInfo? PersonalInfo { get; set; }
        public int? PermanentAddressId { get; set; }
        public Address? PermanentAddress { get; set; }
        public int? TemporaryAddressId { get; set; }
        public Address? TemporaryAddress { get; set; }
        public int? FatherId { get; set; }
        public ParentInfo? Father { get; set; }
        public int? MotherId { get; set; }
        public ParentInfo? Mother { get; set; }
        public int? GuardianId { get; set; }
        public GuardianInfo? Guardian { get; set; }
        public int? AcademicInfoId { get; set; }
        public AcademicInfo? AcademicInfo { get; set; }
        public int? FinancialInfoId { get; set; }
        public FinancialInfo? FinancialInfo { get; set; }
        public int? ExtracurricularsId { get; set; }
        public Extracurriculars? Extracurriculars { get; set; }
        public int? DocumentUploadsId { get; set; }
        public DocumentUploads? DocumentUploads { get; set; }
        public List<Qualification> Qualifications { get; set; } = new();
        public List<Award> Awards { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}