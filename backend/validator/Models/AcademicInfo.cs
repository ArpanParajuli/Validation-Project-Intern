namespace validator.Models
{
    public class AcademicInfo
    {
        public int Id { get; set; }

        public string Faculty { get; set; }
        public string Program { get; set; }
        public string Level { get; set; }
        public string AcademicYear { get; set; }
        public string Semester { get; set; }
        public string Section { get; set; }

        public string RollNumber { get; set; }
        public string RegistrationNumber { get; set; }
        public DateTime EnrollDate { get; set; }

        public string AcademicStatus { get; set; }
    }

}
