using UrbanCart.Application.Common;
using UrbanCart.Application.DTOs.Baskets;

namespace UrbanCart.Application.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDto>> GetBasketAsync(string id, CancellationToken cancellationToken = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken cancellationToken = default);
        Task<Result<BasketDto>> AddItemToBasketAsync(string basketId, BasketItemDto item, CancellationToken cancellationToken = default);
        Task<Result<BasketDto>> UpdateItemQuantityAsync(string basketId, int itemId, int quantity, CancellationToken cancellationToken = default);
        Task<Result<BasketDto>> RemoveItemFromBasketAsync(string basketId, int itemId, CancellationToken cancellationToken = default);
        Task<Result<BasketDto>> ClearBasketAsync(string basketId, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken cancellationToken = default);
    }
}
