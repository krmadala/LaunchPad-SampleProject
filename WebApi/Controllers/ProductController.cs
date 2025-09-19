using BusinessEntities;
using Core.Services.Products;
using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using WebApi.Infrastructure;
using WebApi.Models;


namespace WebApi.Controllers
{
    [RoutePrefix("products")]
    [InMemoryActionFilter]
    public class ProductController : BaseApiController
    {
        private readonly ICreateProductService _createProductService;
        private readonly IDeleteProductService _deleteProductService;
        private readonly IGetProductService _getProductService;
        private readonly IUpdateProductService _updateProductService;

        public ProductController(ICreateProductService createProductService, IDeleteProductService deleteProductService, IGetProductService getProductService, IUpdateProductService updateProductService)
        {
            _createProductService = createProductService;
            _deleteProductService = deleteProductService;
            _getProductService = getProductService;
            _updateProductService = updateProductService;
        }

        [HttpPost, Route("{id:Guid}")]
        public HttpResponseMessage Create(Guid id, [FromBody] ProductModel product)
        {
            if (!ModelState.IsValid)
            {
                return InvalidRequest(ModelState);
            }
            var created = _createProductService.Create(id, product.Name, product.Description, product.Category, product.Status, product.Price, product.Quantity);
            return Found(new ProductData(created));
        }

        [HttpGet, Route("{id:Guid}")]
        public HttpResponseMessage GetById(Guid id)
        {
            var product = _getProductService.Get(id);
            if (product == null)
                return DoesNotExist();
            return Found(new ProductData(product));
        }

        [HttpGet, Route("list")]
        public HttpResponseMessage GetProducts(int skip, int take, Guid? id = null, string name = null, CategoryTypes? category = null, ProductStatus? status = null)
        {
            var list = _getProductService.GetProducts(id, name, category, status)
                       .Skip(skip).Take(take)
                       .Select(q => new ProductData(q));

            return Found(list);
        }

        [HttpPut, Route("{id:Guid}")]
        public HttpResponseMessage Update(Guid id, [FromBody]ProductModel model)
        {
            if (!ModelState.IsValid)
            {
                return InvalidRequest(ModelState);
            }

            Product product = _getProductService.Get(id);

            if (product == null)
            {
                throw new ArgumentException("Invalid product id");
            }

            var updated = _updateProductService.Update(product, model.Name, model.Description, model.Category, model.Status, model.Price, model.Quantity);

            if (updated == null)
                return DoesNotExist();
            
            return Found(updated);
        }

        [HttpDelete, Route("{id:Guid}")]
        public HttpResponseMessage Delete(Guid id)
        {
            if (_deleteProductService.Delete(id))
                return Found("Product deleted successfully");
            return DoesNotExist();
        }

        [Route("clear")]
        [HttpDelete]
        public HttpResponseMessage DeleteAllProducts()
        {
            _deleteProductService.DeleteAll();
            return Found("All products have been deleted successfully.");
        }

    }
}
