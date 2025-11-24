
namespace validator.Models
{
    public class GuardianInfo
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
        public string? Occupation { get; set; }
        public string Mobile { get; set; } = string.Empty;
        public string? Email { get; set; }

        public Student? Student { get; set; }
    }
}