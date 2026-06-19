using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System.Security.Claims;
using Talabat.APIs.Errors;
using Talabat.Core.DTOs.Orders;
using Talabat.Core.Entity.OrderAggregate;
using Talabat.Core.ServicesContract;
using Order = Talabat.Core.Entity.OrderAggregate.Order;

namespace Talabat.APIs.Controllers
{
    [Authorize]
    public class OrdersController : BaseApiController
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService,
            IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost] // Post:/api/Order
        public async Task<ActionResult<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDTO)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);

            var address = _mapper.Map<AddressDTO, Address>(orderDTO.ShippingAddress);

            var createdOrder = await _orderService.CreateOrderAsync(buyerEmail, orderDTO.BasketId, orderDTO.DeliveryMethodId, address);

            if (createdOrder is null)
                return BadRequest(new ApiResponse(400));

            return Ok(_mapper.Map<Order, OrderToReturnDto>(createdOrder));
        }

        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet] // Get:/api/Order
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllAsync()
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            
            if (buyerEmail is null)
                return BadRequest(new ApiResponse(400));

            var order = await _orderService.GetAllOrdersForSpecificUserAsync(buyerEmail);

            return Ok(_mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(order));
        }

        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")] //Get:/api/id 
        public async Task<ActionResult<OrderToReturnDto>> GetOrder(int? id)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);

            if (id is null)
                return BadRequest(new ApiResponse(400));

            var order = await _orderService.GetOrderAsync(id.Value, buyerEmail);

            if (order is null)
                return NotFound(new ApiResponse(404));

            return Ok(_mapper.Map<OrderToReturnDto>(order));

        }

        [ProducesResponseType(typeof(DeliveryMethod), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
        [HttpGet("deliveryMethod")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDliveryMethod()
        {
            var deliveryMethod = await _orderService.GetDeliveryMethodAsync();

            if (deliveryMethod is null)
                return NotFound(new ApiResponse(404));

            return Ok(deliveryMethod);

        }

       
    }
}
