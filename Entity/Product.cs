using System;
namespace Kursovaia.Entity
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public void DecreaseStock(int quantity)
        {
            if (Stock >= quantity)
            {
                Stock -= quantity;
            }
        }
    }

}
