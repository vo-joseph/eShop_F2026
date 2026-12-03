using System;

namespace eShop.Basket.API.Repositories;

public interface IBasketRemover
{
    Task<bool> DeleteBasketAsync(string id);
}
