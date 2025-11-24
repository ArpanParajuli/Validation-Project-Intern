namespace validator.Models
{
    public class Extracurriculars
    {
        public int Id { get; set; }

        public List<string> Interests { get; set; }
        public bool IsHosteller { get; set; }
        public string TransportationMethod { get; set; }
    }

}
