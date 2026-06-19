using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.Basket;

namespace Talabat.Core.DTOs.Basket
{
    public class CustometBasketDto
    {
        public string Id { get; set; }
        public List<BasketItemsDto> Items { get; set; }

        public CustometBasketDto(string id)
        {
            Id = id;
            Items = new List<BasketItemsDto>();
        }
    }
}
