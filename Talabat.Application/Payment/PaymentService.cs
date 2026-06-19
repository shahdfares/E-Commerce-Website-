using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.Basket;
using Talabat.Core.Entity.OrderAggregate;
using Talabat.Core.RepositoryContract;
using Talabat.Core.ServicesContract.Payment;
using Product =Talabat.Core.Entity.Products.Product;

namespace Talabat.Application.Payment
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepo;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IConfiguration configuration,
                              IBasketRepository basketRepo,
                              IUnitOfWork unitOfWork)
        {
            _configuration = configuration;
           _basketRepo = basketRepo;
            _unitOfWork = unitOfWork;
        }
        public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId)
        {
            // 1.Set The Secret Key

            StripeConfiguration.ApiKey = _configuration["Stripe:Secretkey"];

            //To Create PaymentIntent we need to know an amount
            //2.Chek on an amount

            var basket = await _basketRepo.GetBasketAsync(basketId);

            // If the basket is not existe , There are no an amount so, there are no Payment Intent

            if (basket is null)
                return null;

            // 3.Set am amount =>[Subtotal and Shipping Cost]

            var shippigPrice = 0m;

            if (basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetEntityAsync(basket.DeliveryMethodId.Value);
                basket.ShippingCost = deliveryMethod.Cost;
                shippigPrice = deliveryMethod.Cost;
            }

            // Chek om an items un basket are Correct or Not 

            if (basket?.Items?.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    var product = await _unitOfWork.Repository<Product>().GetEntityAsync(item.Id);

                    if (item.Price != product.Price)
                        item.Price = product.Price;
                }

            }

            //Create Payment Intent

            PaymentIntent paymentIntent;
            PaymentIntentService PaymentIntentService = new PaymentIntentService();

            if (string.IsNullOrWhiteSpace(basket.PaymentIntentId)) // Create New Payment Intent
            {
                var CreateOptions = new PaymentIntentCreateOptions()
                {
                    Amount = (long)basket.Items.Sum(items => items.Price * 100 * items.Quantity) + (long)basket.ShippingCost * 100,
                    Currency = "USD",
                    PaymentMethodTypes = new List<string>() { "card" }
                };

                paymentIntent = await PaymentIntentService.CreateAsync(CreateOptions);   // Integrate With Stripe 
                // paymnet Intent and Client Secret

                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;

            }
            else // Update Existed  Payment Intent
            {
                var UpdateOptions = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)basket.Items.Sum(items => items.Price * 100 * items.Quantity) + (long)basket.ShippingCost * 100
                };

                await PaymentIntentService.UpdateAsync(basket.PaymentIntentId, UpdateOptions);
            }

            await _basketRepo.UpdateBasketAsync(basket);

            return basket;


        }
    }
}
