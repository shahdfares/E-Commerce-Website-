namespace Talabat.Core.Entity.Basket
{
    public class CustomerBasket
    {
        public CustomerBasket(string basketId)
        {
            Id = basketId;
            Items = new List<BasketItems>();
        }
        public string Id { get; set; }
        public List<BasketItems> Items { get; set; }
        public int? DeliveryMethodId { get; set; }
        public decimal ShippingCost { get; set; }
        public string? PaymentIntentId { get; set; }
        public string? ClientSecret { get; set; }

        public CustomerBasket()
        {
            
        }

    }
}
