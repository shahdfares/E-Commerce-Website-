using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Talabat.APIs.Errors;
using Talabat.Core.DTOs.Basket;
using Talabat.Core.Entity.Basket;
using Talabat.Core.RepositoryContract;

namespace Talabat.APIs.Controllers
{

    public class BasketController : BaseApiController
    {
        private readonly IBasketRepository _basketRepos;
        private readonly IMapper _mapper;

        public BasketController(IBasketRepository basketRepos,
                                IMapper mapper )
        {
            _basketRepos = basketRepos;
            _mapper = mapper;
        }

        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomerBasket), StatusCodes.Status200OK)]
        [HttpGet] //Get : /api/Basket?{basketId}
        public async Task<ActionResult<CustomerBasket>> GetBasket(string? basketId)
        {
            if (string.IsNullOrEmpty(basketId))
                return BadRequest(new ApiResponse(400));

            var basket = await _basketRepos.GetBasketAsync(basketId);

            return Ok(basket ?? new CustomerBasket(basketId));
        }

        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomerBasket), StatusCodes.Status200OK)]
        [HttpPost] // Post: /api/Basket
        public async Task<ActionResult<CustomerBasket>> UpdateOrCreateBasket(CustometBasketDto custometBasketdto)
        {
           
            var basketToReturn = _mapper.Map<CustomerBasket>(custometBasketdto);

            var CreateOrUpdateBasket = await _basketRepos.UpdateBasketAsync(basketToReturn);

            if(CreateOrUpdateBasket is null)
                return BadRequest(new ApiResponse(400));

            return Ok(CreateOrUpdateBasket);
        }

        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [HttpDelete] //Put : /api/Basket?{baskedId}
        public async Task<ActionResult<CustomerBasket>> DeleteBasket(string? basketId)
        {
            if (basketId is null)
                return BadRequest(new ApiResponse(400));   // Validation Error

            var basket = await _basketRepos.GetBasketAsync(basketId);

            if(basket is null)
                return NotFound(new ApiResponse(404));

            return Ok(await _basketRepos.DeleteBasketAsync(basketId));

        }
    }
}
