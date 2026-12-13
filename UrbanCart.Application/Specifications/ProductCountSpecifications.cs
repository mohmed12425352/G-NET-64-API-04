using UrbanCart.Application.Common;
using UrbanCart.Domain.Entities.Products;

namespace UrbanCart.Application.Specifications
{
    internal class ProductCountSpecifications : BaseSpecifications<Product, int>
    {
        public ProductCountSpecifications(ProductQueryParams queryParams)
            : base(p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value)
                && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
                && (string.IsNullOrWhiteSpace(queryParams.SearchValue)
                    || p.Name.ToLower().Contains(queryParams.SearchValue!.ToLower())))
        {
        }
    }
}
