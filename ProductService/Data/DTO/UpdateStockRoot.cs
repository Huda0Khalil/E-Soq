using StackExchange.Redis;

namespace ProductService.Data.DTO
{
    public class UpdateStockRoot
    {
        public OrderDto Order { get; set; }
        public bool IsRevert { get; set; } = true;
    }
    public class OrderDto
    {
        public Guid Id { get; set; }
        public List<StockItemDto> Items { get; set; }
    }

    public class StockItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
   
}
