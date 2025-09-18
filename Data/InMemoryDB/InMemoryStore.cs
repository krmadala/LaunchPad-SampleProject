using BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Data.InMemoryDB
{
    public class InMemoryStore
    {
        public List<Product> Products { get; } = new List<Product>();
        public List<Order> Orders { get; } = new List<Order>();
    }

}
