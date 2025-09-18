
using System;

namespace Core.Services.Orders
{
    public interface IDeleteOrderService
    {
        bool Delete(Guid id);
        bool DeleteAll();
    }
}