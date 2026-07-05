namespace InventoryManager.Web.Models
{
    public class Product
    {
        // The Id property acts as the Primary Key in our SQL database
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SKU {  get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public int CategoryID { get; set; }
        public Category? Category { get; set; }
    }
}
