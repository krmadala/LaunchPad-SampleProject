using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace BusinessEntities
{
    public class Order
    {
        private Guid _id;
        private Guid _productId;        
        private decimal _price;
        private int _quantity;
        private decimal? _totalPrice;
        private OrderStatus _orderStatus = OrderStatus.Initiated;        
        
        public Guid Id
        {
            get => _id;
            set => _id = value;
        }
        public Guid ProductId
        {
            get => _productId;
            private set => _productId = value;
        }
        public decimal UnitPrice
        {
            get => _price;
            private set => _price = value;
        }
        public decimal? TotalPrice
        {
            get => _totalPrice;
            private set => _totalPrice = value;
        }
        public int Quantity
        {
            get => _quantity;
            private set => _quantity = value;
        }
        public OrderStatus Status
        {
            get => _orderStatus;
            private set => _orderStatus = value;
        }
        public void SetProductId(Guid productId)
        {      
            _productId = productId;
        }
        public void SetQuantity(int Quantity)
        {
            _quantity = Quantity;
        }
        public void SetPrice(decimal price)
        {
            _price = price;
        }
        public void SetTotal() 
        {
           _totalPrice = _price * _quantity;
        }
        public void SetStatus(OrderStatus status)
        {
            _orderStatus = status;
        }
    }
}
