using AutoMapper;
using UrbanCart.Application.Common;
using UrbanCart.Application.Contracts;
using UrbanCart.Application.DTOs.Baskets;
using UrbanCart.Domain.Contracts;
using UrbanCart.Domain.Entities.Baskets;

namespace UrbanCart.Application.Services
{
    public class BasketService(IBasketRepository basketRepository, IMapper mapper) : IBasketService
    {
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken cancellationToken = default)
        {
            var customerBasket = mapper.Map<CustomerBasket>(basket);
            var basketResult = await basketRepository.CreateOrUpdateBasketAsync(customerBasket, cancellationToken: cancellationToken);
            return basketResult is not null
                ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(basketResult))
                : Result<BasketDto>.Fail(Error.Failure("Basket.SaveFailed", "Cannot save basket."));
        }

        public async Task<Result<BasketDto>> AddItemToBasketAsync(string basketId, BasketItemDto item, CancellationToken cancellationToken = default)
        {
            if (item.Quantity <= 0)
                return Result<BasketDto>.Fail(Error.Validation("Basket.InvalidQuantity", "Quantity must be greater than zero."));

            var basket = await basketRepository.GetBasketAsync(basketId, cancellationToken)
                         ?? new CustomerBasket { Id = basketId };

            var existing = basket.Items.FirstOrDefault(i => i.Id == item.Id);
            if (existing is not null)
                existing.Quantity += item.Quantity;
            else
                basket.Items.Add(mapper.Map<BasketItem>(item));

            var saved = await basketRepository.CreateOrUpdateBasketAsync(basket, cancellationToken: cancellationToken);
            return saved is not null
                ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(saved))
                : Result<BasketDto>.Fail(Error.Failure("Basket.AddFailed", "Cannot add item to basket."));
        }

        public async Task<Result<BasketDto>> UpdateItemQuantityAsync(string basketId, int itemId, int quantity, CancellationToken cancellationToken = default)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, cancellationToken);
            if (basket is null)
                return Result<BasketDto>.Fail(Error.NotFound("Basket.NotFound", "Basket not found."));

            var existing = basket.Items.FirstOrDefault(i => i.Id == itemId);
            if (existing is null)
                return Result<BasketDto>.Fail(Error.NotFound("BasketItem.NotFound", $"Item {itemId} not found in basket."));

            if (quantity <= 0)
                basket.Items.Remove(existing);
            else
                existing.Quantity = quantity;

            var saved = await basketRepository.CreateOrUpdateBasketAsync(basket, cancellationToken: cancellationToken);
            return saved is not null
                ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(saved))
                : Result<BasketDto>.Fail(Error.Failure("Basket.UpdateFailed", "Cannot update basket item."));
        }

        public async Task<Result<BasketDto>> RemoveItemFromBasketAsync(string basketId, int itemId, CancellationToken cancellationToken = default)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, cancellationToken);
            if (basket is null)
                return Result<BasketDto>.Fail(Error.NotFound("Basket.NotFound", "Basket not found."));

            var existing = basket.Items.FirstOrDefault(i => i.Id == itemId);
            if (existing is null)
                return Result<BasketDto>.Fail(Error.NotFound("BasketItem.NotFound", $"Item {itemId} not found in basket."));

            basket.Items.Remove(existing);
            var saved = await basketRepository.CreateOrUpdateBasketAsync(basket, cancellationToken: cancellationToken);
            return saved is not null
                ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(saved))
                : Result<BasketDto>.Fail(Error.Failure("Basket.RemoveFailed", "Cannot remove item from basket."));
        }

        public async Task<Result<BasketDto>> ClearBasketAsync(string basketId, CancellationToken cancellationToken = default)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, cancellationToken);
            if (basket is null)
                return Result<BasketDto>.Fail(Error.NotFound("Basket.NotFound", "Basket not found."));

            basket.Items.Clear();
            var saved = await basketRepository.CreateOrUpdateBasketAsync(basket, cancellationToken: cancellationToken);
            return saved is not null
                ? Result<BasketDto>.Ok(mapper.Map<BasketDto>(saved))
                : Result<BasketDto>.Fail(Error.Failure("Basket.ClearFailed", "Cannot clear basket."));
        }

        public async Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken cancellationToken = default)
        {
            var result = await basketRepository.DeleteBasketAsync(id, cancellationToken);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("BasketDelete.Failure", "Can Not Delete Basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string id, CancellationToken cancellationToken = default)
        {
            var basket = await basketRepository.GetBasketAsync(id, cancellationToken);
            if (basket is null)
                return Result<BasketDto>.Fail(Error.NotFound("Basket Not Found"));
            return Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));
        }
    }
}
