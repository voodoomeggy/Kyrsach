namespace Kursovaia.Services.DTO
{
    public class PurchaseDetailsDtos
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public double ProductPrice { get; set; }
        public string ProductDescription { get; set; } = string.Empty;
    }
}