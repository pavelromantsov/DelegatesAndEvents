namespace DelegatesAndEvents
{
    public class Product
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockCount { get; set; }

        public override string ToString() =>
            $"{Title} (цена: {Price:F2}, остаток: {StockCount})";
    }
}
