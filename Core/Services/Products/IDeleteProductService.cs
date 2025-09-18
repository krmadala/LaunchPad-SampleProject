using BusinessEntities;
using System;

namespace Core.Services.Products
{
    public interface IDeleteProductService
    {
        bool Delete(Guid id);
        bool DeleteAll();

    }
}