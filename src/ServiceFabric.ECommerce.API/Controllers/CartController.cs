using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ServiceFabric.Actors;
using Microsoft.ServiceFabric.Actors.Client;
using ServiceFabric.ECommerce.API.Model;
using UserActor.Interfaces;

namespace ServiceFabric.ECommerce.API.Controllers
{
    [Produces("application/json")]
    [Route("api/Cart")]
    public class CartController : Controller
    {
        [HttpGet("{userId}")]
        public async Task<Cart> Get(string userId)
        {
            var actor = CreateActorProxy(userId);
            var cartContents = await actor.GetCart();

            return new Cart
            {
                UserId = userId,
                Items = ConvertCartItems(cartContents)
            };
        }

        [HttpPost("{userId}")]
        public async Task Add(string userId, [FromBody] AddToCartRequest request)
        {
            var actor = CreateActorProxy(userId);
            await actor.AddToCart(request.ProductId, request.Quantity);
        }

        [HttpDelete("{userId}")]
        public async Task Delete(string userId)
        {
            var actor = CreateActorProxy(userId);
            await actor.ClearCart();
        }

        private static IUserActor CreateActorProxy(string userId)
        {
            return ActorProxy.Create<IUserActor>(new ActorId(userId),
                                                 new Uri("fabric:/ServiceFabric.ECommerce/UserActorService"));
        }

        private static CartItem[] ConvertCartItems(IDictionary<System.Guid, int> cartContents)
        {
            return cartContents.Select(entry => new CartItem
            {
                ProductId = entry.Key.ToString(),
                Quantity = entry.Value
            }).ToArray();
        }
    }
}
