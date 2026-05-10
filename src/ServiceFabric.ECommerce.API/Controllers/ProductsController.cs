using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ServiceFabric.Services.Client;
using Microsoft.ServiceFabric.Services.Remoting.Client;
using ServiceFabric.ECommerce.ProductCatalog.Model;
using Product = ServiceFabric.ECommerce.API.Model.Product;

namespace ServiceFabric.ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        private readonly IProductCatalogService _catalogService;

        public ProductsController()
        {
            _catalogService = ServiceProxy.Create<IProductCatalogService>(
                new Uri("fabric:/ServiceFabric.ECommerce/ServiceFabric.ECommerce.ProductCatalog"),
                new ServicePartitionKey(0));
        }

        [HttpGet]
        public async Task<IEnumerable<Product>> Get()
        {
            var products = await _catalogService.GetAllProducts();
            return products.Select(item => new Product(item));
        }

        [HttpPost]
        public async Task Post([FromBody] Product product)
        {
            var catalogProduct = MapToCatalogProduct(product);
            await _catalogService.AddProduct(catalogProduct);
        }

        private ProductCatalog.Model.Product MapToCatalogProduct(Product product)
        {
            return new ProductCatalog.Model.Product
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Availability = 100,
                Price = product.Price
            };
        }
    }
}
