using System;
using System.Collections.Generic;
using System.Text;

namespace Data.InMemoryDB
{
    public interface IInMemorySession
    {
        void Add<T>(T entity) where T : class;
        T Get<T>(Guid id) where T : class;
        IEnumerable<T> GetAll<T>() where T : class;
        void Delete<T>(Guid id) where T : class;
        void DeleteAll<T>() where T : class;
        void SaveChanges();
    }
}
