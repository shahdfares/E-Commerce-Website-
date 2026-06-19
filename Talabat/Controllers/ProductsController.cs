using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.APIs.Errors;
using Talabat.Core.DTOs.Helper;
using Talabat.Core.DTOs.Products;
using Talabat.Core.Entity.Products;
using Talabat.Core.ServicesContract;
using Talabat.Core.Specification.ProductSpecs;

namespace Talabat.APIs.Controllers
{
    public class ProductsController : BaseApiController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
           _productService = productService;
        }

        [HttpGet] //Get :/api/Products?..
        public async Task <ActionResult<Pagination<ProductToReturnDto>>> GetAll([FromQuery]ProductSpecParams  specParams)
        {
            var products = await _productService.GetAllAsync(specParams);

            return Ok(products);
        }

        [ProducesResponseType(typeof(Product),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")] // Get : /api/Products?id
        public async Task<ActionResult<ProductToReturnDto>> GetEntity(int? id)
        {
            if (id is null)
                return BadRequest(new ApiResponse(400));        // Validation Error
            
            var product = await _productService.GetEntityAsync(id);

            if(product is null)
                return NotFound(new ApiResponse(404));

            return Ok(product);
        }

        [HttpGet("brand")] // Get: /api/Products/brand
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetAllBrans()
        {
            var brand = await _productService.GetAllBransAsync();

            return Ok(brand);
        }

        [HttpGet("category")] // Get:/api/Products/category
        public async Task<ActionResult<IReadOnlyList<ProductCategory>>> GetAllCategory()
        {
            var category = await _productService.GetAllCategoriesAsync();

            return Ok(category);
        }

    }
}
