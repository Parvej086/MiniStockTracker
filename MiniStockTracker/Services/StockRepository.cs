using MiniStockTracker.Models;

namespace MiniStockTracker.Services
{

    public class StockRepository
    {
        private readonly List<Stock> _stocks = new();

        public IEnumerable<Stock> GetAll() => _stocks;

        public Stock? GetBySymbol(string symbol)
            => _stocks.FirstOrDefault(s => s.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase));

        public void AddOrUpdate(string symbol, int quantity, decimal price)
        {
            var stock = GetBySymbol(symbol);
            if (stock == null)
            {
                _stocks.Add(new Stock
                {
                    Symbol = symbol,
                    Quantity = quantity,
                    TotalInvested = price * quantity
                });
            }
            else
            {
                stock.TotalInvested += price * quantity;
                stock.Quantity += quantity;
            }
        }

        public void UpdateQuantity(string symbol, int quantity)
        {
            var stock = GetBySymbol(symbol);
            if (stock != null)
            {
                stock.Quantity = quantity;
            }
        }

        public decimal GetMockMarketPrice(string symbol)
        {
            return symbol switch
            {
                "AAPL" => 180,
                "MSFT" => 320,
                "GOOG" => 2700,
                _ => 100
            };
        }

        public decimal GetPortfolioValue()
        {
            return _stocks.Sum(s => s.Quantity * GetMockMarketPrice(s.Symbol));
        }
    }
}