namespace validator.Models
{
    public class Qualification
    {
        public int Id { get; set; }

        public string QualificationName { get; set; }
        public string Board { get; set; }
        public string Institution { get; set; }
        public string PassedYear { get; set; }
        public string GPA { get; set; }

        public string MarksheetUrl { get; set; }

        // Relationship
        public int StudentId { get; set; }
    }

}
