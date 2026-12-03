using eShop.Basket.API.Model;

namespace eShop.Basket.API.Repositories;

public interface IBasketRepository : IBasketRemover
{
    Task<CustomerBasket> GetBasketAsync(string customerId);
    Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket);
}
