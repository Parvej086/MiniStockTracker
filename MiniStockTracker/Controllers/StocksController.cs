using Microsoft.AspNetCore.Mvc;
using MiniStockTracker.Models;

namespace MiniStockTracker.Controllers
{
    [ApiController]
    [Route("api/stocks")]
    public class StocksController : ControllerBase
    {
        // In-memory storage for stocks
        private static readonly List<Stock> Stocks = new();

        // Model representing a stock holding
        public class Stock
        {
            public string Symbol { get; set; }
            public int Quantity { get; set; }
            public decimal TotalInvested { get; set; }  // sum of price * quantity

            public decimal AveragePrice => Quantity == 0 ? 0 : TotalInvested / Quantity;
        }

        // POST /api/stocks
        // Add a stock purchase (symbol, quantity, price)
        [HttpPost]
        public IActionResult AddStock([FromBody] StockPurchase purchase)
        {
            if (purchase == null || string.IsNullOrWhiteSpace(purchase.Symbol) || purchase.Quantity <= 0 || purchase.Price <= 0)
            {
                return BadRequest("Invalid stock purchase data.");
            }

            var existingStock = Stocks.FirstOrDefault(s => s.Symbol.ToUpper() == purchase.Symbol.ToUpper());
            if (existingStock == null)
            {
                Stocks.Add(new Stock
                {
                    Symbol = purchase.Symbol.ToUpper(),
                    Quantity = purchase.Quantity,
                    TotalInvested = purchase.Quantity * purchase.Price
                });
            }
            else
            {
                existingStock.TotalInvested += purchase.Quantity * purchase.Price;
                existingStock.Quantity += purchase.Quantity;
            }

            return Ok();
        }

        // PUT /api/stocks/{symbol}
        // Update quantity only for a stock symbol
        [HttpPut("{symbol}")]
        public IActionResult UpdateQuantity(string symbol, [FromBody] QuantityUpdate update)
        {
            if (update == null || update.Quantity < 0)
            {
                return BadRequest("Invalid quantity update.");
            }

            var stock = Stocks.FirstOrDefault(s => s.Symbol.ToUpper() == symbol.ToUpper());
            if (stock == null)
            {
                return NotFound($"Stock with symbol '{symbol}' not found.");
            }

            // When quantity changes, adjust total invested to keep average price constant
            if (update.Quantity == 0)
            {
                // If quantity zero, remove the stock from list
                Stocks.Remove(stock);
            }
            else
            {
                var avgPrice = stock.AveragePrice;
                stock.Quantity = update.Quantity;
                stock.TotalInvested = avgPrice * update.Quantity;
            }

            return Ok();
        }

        // GET /api/stocks
        // Return all stocks with computed fields
        [HttpGet]
        public IActionResult GetStocks()
        {
            var result = Stocks.Select(s => new
            {
                s.Symbol,
                s.Quantity,
                AveragePrice = decimal.Round(s.AveragePrice, 2),
                TotalInvested = decimal.Round(s.TotalInvested, 2)
            }).ToList();

            return Ok(result);
        }

        // GET /api/portfolio/value
        // Return total portfolio value using mock prices
        [HttpGet("/api/portfolio/value")]
        public IActionResult GetPortfolioValue()
        {
            decimal totalValue = Stocks.Sum(s => s.Quantity * GetMockMarketPrice(s.Symbol));
            return Ok(decimal.Round(totalValue, 2));
        }

        // Mock market prices
        private decimal GetMockMarketPrice(string symbol)
        {
            return symbol.ToUpper() switch
            {
                "AAPL" => 180m,
                "MSFT" => 320m,
                "GOOG" => 2700m,
                _ => 100m
            };
        }
    }

    // DTO classes you already have
    public class StockPurchase
    {
        public string Symbol { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class QuantityUpdate
    {
        public int Quantity { get; set; }
    }
}