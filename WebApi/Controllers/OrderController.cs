using BusinessEntities;
using Core.Services.Orders;
using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using WebApi.Infrastructure;
using WebApi.Models;
using WebApi.Models.Orders;


namespace WebApi.Controllers
{
    [RoutePrefix("orders")]
    [InMemoryActionFilter]
    public class OrderController : BaseApiController
    {
        private readonly ICreateOrderService _createOrderService;
        private readonly IDeleteOrderService _deleteOrderService;
        private readonly IGetOrderService _getOrderService;
        private readonly IUpdateOrderService _updateOrderService;

        public OrderController(ICreateOrderService createOrderService, IDeleteOrderService deleteOrderService, IGetOrderService getOrderService, IUpdateOrderService updateOrderService)
        {
            _createOrderService = createOrderService;
            _deleteOrderService = deleteOrderService;
            _getOrderService = getOrderService;
            _updateOrderService = updateOrderService;
        }

        [HttpPost, Route("{id:Guid}")]
        public HttpResponseMessage Create(Guid id, [FromBody] OrderModel Order)
        {
            if (!ModelState.IsValid)
            {
                return InvalidRequest(ModelState);
            }
            var created = _createOrderService.Create(id, Order.ProductId, Order.Quantity, Order.Status);
            return Found(new OrderData(created));
        }

        [HttpGet, Route("{id:Guid}")]
        public HttpResponseMessage GetById(Guid id)
        {
            var Order = _getOrderService.Get(id);
            if (Order == null)
                return DoesNotExist();
            return Found(new OrderData(Order));
        }

        [HttpGet, Route("list")]
        public HttpResponseMessage GetOrders(int skip, int take, Guid? orderId = null, Guid? productId = null, OrderStatus? status = null)
        {
            var list = _getOrderService.GetOrders(orderId, productId, status)
                .Skip(skip).Take(take)
                .Select(q => new OrderData(q));
            return Found(list);
        }

        [HttpPut, Route("{id:Guid}")]
        public HttpResponseMessage Update(Guid id, OrderModel Order)
        {
            if (!ModelState.IsValid)
            {
                return InvalidRequest(ModelState);
            }

            Order order = _getOrderService.Get(id);

            if (order == null)
            {
                throw new ArgumentException("Invalid order id");
            }

            var updated = _updateOrderService.Update(order, Order.ProductId, Order.Quantity, Order.Status);

            if (updated == null)
                return DoesNotExist();

            return Found(updated);
        }

        [HttpDelete, Route("{id:Guid}")]
        public HttpResponseMessage Delete(Guid id)
        {
            if (_deleteOrderService.Delete(id))
                return Found("Order deleted successfully");
            return DoesNotExist();
        }

        [HttpDelete,Route("clear")]
        public HttpResponseMessage DeleteAllOrders()
        {
            _deleteOrderService.DeleteAll();
            return Found("All orders have been deleted successfully.");
        }
    }
}
