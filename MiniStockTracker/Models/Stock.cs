namespace MiniStockTracker.Models
{
    public class Stock
    {
        public string Symbol { get; set; }
        public int Quantity { get; set; }
        public decimal TotalInvested { get; set; }

        public decimal AverageBuyPrice => Quantity == 0 ? 0 : TotalInvested / Quantity;
    }
}
