namespace validator.Models
{
    public class FinancialInfo
    {
        public int Id { get; set; }

        public string FeeCategory { get; set; }

        // If scholarship
        public string? ScholarshipType { get; set; }
        public string? ScholarshipProvider { get; set; }
        public decimal? ScholarshipAmount { get; set; }

        // Bank
        public string? AccountHolderName { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? Branch { get; set; }
    }

}
