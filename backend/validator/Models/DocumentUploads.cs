namespace validator.Models
{
    public class DocumentUploads
    {
        public int Id { get; set; }

        public string PhotoUrl { get; set; }
        public string SignatureUrl { get; set; }
        public string CitizenshipCopyUrl { get; set; }
        public string? CharacterCertificateUrl { get; set; }
    }

}
