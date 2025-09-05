using ProductService.Data.DTO;

namespace ProductService.Services.BackgroundServices
{
    public interface IStockResultPublisherService
    {
        void PublishStockResult(StockUpdateResultMessage message);

    }
}
