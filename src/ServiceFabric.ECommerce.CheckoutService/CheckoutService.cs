using System;
using System.Collections.Generic;
using System.Fabric;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.ServiceFabric.Actors;
using Microsoft.ServiceFabric.Actors.Client;
using Microsoft.ServiceFabric.Services.Client;
using Microsoft.ServiceFabric.Services.Communication.Runtime;
using Microsoft.ServiceFabric.Services.Remoting.Client;
using Microsoft.ServiceFabric.Services.Remoting.Runtime;
using Microsoft.ServiceFabric.Services.Runtime;
using ServiceFabric.ECommerce.CheckoutService.Model;
using ServiceFabric.ECommerce.ProductCatalog.Model;
using UserActor.Interfaces;

namespace ServiceFabric.ECommerce.CheckoutService
{
    internal sealed class CheckoutService : StatefulService, ICheckoutService
    {
        public CheckoutService(StatefulServiceContext context)
            : base(context)
        {
        }

        protected override IEnumerable<ServiceReplicaListener> CreateServiceReplicaListeners()
        {
            return this.CreateServiceRemotingReplicaListeners();
        }

        public async Task<CheckoutSummary> Checkout(string userId)
        {
            var userActor = CreateUserActorProxy(userId);
            var cartItems = await userActor.GetCart();
            var catalogService = CreateProductCatalogServiceProxy();
            var productInformation = await catalogService.GetProducts(cartItems.Keys);

            var summary = new CheckoutSummary
            {
                Date = DateTime.UtcNow,
                Products = BuildCheckoutProducts(cartItems, productInformation)
            };

            await userActor.AddCheckoutInformationToHistory(summary);
            await userActor.ClearCart();
            return summary;
        }

        private static List<CheckoutProduct> BuildCheckoutProducts(IDictionary<Guid, int> cartItems, IDictionary<Guid, Product> catalogItems)
        {
            var checkoutProducts = new List<CheckoutProduct>(cartItems.Count);

            foreach (var cartEntry in cartItems)
            {
                if (!catalogItems.TryGetValue(cartEntry.Key, out var product))
                {
                    continue;
                }

                checkoutProducts.Add(new CheckoutProduct
                {
                    Product = product,
                    Price = product.Price,
                    Quantity = cartEntry.Value
                });
            }

            return checkoutProducts;
        }

        private static IUserActor CreateUserActorProxy(string userId)
        {
            return ActorProxy.Create<IUserActor>(new ActorId(userId), new Uri("fabric:/ServiceFabric.ECommerce/UserActorService"));
        }

        private static IProductCatalogService CreateProductCatalogServiceProxy()
        {
            return ServiceProxy.Create<IProductCatalogService>(new Uri("fabric:/ServiceFabric.ECommerce/ServiceFabric.ECommerce.ProductCatalog"), new ServicePartitionKey(0));
        }

        public async Task<IEnumerable<CheckoutSummary>> GetOrderHistory(string userId)
        {
            var userActor = CreateUserActorProxy(userId);
            return await userActor.GetCheckoutHistory();
        }
    }
}
