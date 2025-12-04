namespace Kursovaia.Services.DTO
{
    public class UserStatisticsDtos
    {
        public string Username { get; set; } = string.Empty;
        public double Balance { get; set; }
        public int TotalPurchases { get; set; }
        public double TotalSpent { get; set; }
        public DateTime? LastPurchaseDate { get; set; }
    }
}
