namespace GroceryApi.Services;

public interface IOrderService
{
    Task<OrderServiceResult<CreateOrderResponse>> PlaceOrderAsync(CreateOrderRequest request);
}
