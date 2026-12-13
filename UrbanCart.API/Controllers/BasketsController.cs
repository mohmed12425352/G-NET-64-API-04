using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanCart.Application.Contracts;
using UrbanCart.Application.DTOs.Baskets;

namespace UrbanCart.API.Controllers
{
    [Authorize]
    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BasketDto>> GetBasket(string id, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(id)) return Forbid();
            var basket = await _basketService.GetBasketAsync(id, cancellationToken);
            return ToActionResult(basket);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(basket.Id)) return Forbid();
            var saved = await _basketService.CreateOrUpdateBasketAsync(basket, cancellationToken);
            return ToActionResult(saved);
        }

        [HttpPost("{id}/items")]
        public async Task<ActionResult<BasketDto>> AddItem(string id, BasketItemDto item, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(id)) return Forbid();
            return ToActionResult(await _basketService.AddItemToBasketAsync(id, item, cancellationToken));
        }

        [HttpPut("{id}/items/{itemId:int}")]
        public async Task<ActionResult<BasketDto>> UpdateItemQuantity(string id, int itemId, [FromQuery] int quantity, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(id)) return Forbid();
            return ToActionResult(await _basketService.UpdateItemQuantityAsync(id, itemId, quantity, cancellationToken));
        }

        [HttpDelete("{id}/items/{itemId:int}")]
        public async Task<ActionResult<BasketDto>> RemoveItem(string id, int itemId, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(id)) return Forbid();
            return ToActionResult(await _basketService.RemoveItemFromBasketAsync(id, itemId, cancellationToken));
        }

        [HttpDelete("{id}/items")]
        public async Task<ActionResult<BasketDto>> ClearBasket(string id, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(id)) return Forbid();
            return ToActionResult(await _basketService.ClearBasketAsync(id, cancellationToken));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id, CancellationToken cancellationToken)
        {
            if (!IsBasketOwner(id)) return Forbid();
            var result = await _basketService.DeleteBasketAsync(id, cancellationToken);
            return ToActionResult(result);
        }

        private bool IsBasketOwner(string basketId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue(ClaimTypes.Email)
                         ?? User.Identity?.Name;
            return !string.IsNullOrWhiteSpace(userId)
                   && string.Equals(basketId, userId, StringComparison.Ordinal);
        }
    }
}
