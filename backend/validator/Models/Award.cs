namespace validator.Models
{
    public class Award
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string IssuingOrganization { get; set; }
        public string YearReceived { get; set; }

        public int StudentId { get; set; }
    }

}
