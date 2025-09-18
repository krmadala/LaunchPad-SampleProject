using System;


namespace BusinessEntities
{
    public class Product
    {
        private Guid _id;
        private string _name;
        private string _description;
        private decimal? _price;
        private int? _quantity;
        private CategoryTypes _categoryType = CategoryTypes.Default;
        private ProductStatus _productStatus = ProductStatus.Inactive;
        public Guid Id
        {
            get => _id;
            set => _id = value;
        }
        public string Name
        {
            get => _name;
            private set => _name = value;
        }
        public string Description
        {
            get => _description;
            private set => _description = value;
        }
        public decimal? Price
        {
            get => _price;
            private set => _price = value;
        }
        public int? Quantity
        {
            get => _quantity;
            private set => _quantity = value;
        }
        public CategoryTypes CategoryType
        {
            get => _categoryType;
            private set => _categoryType = value;
        }
        public ProductStatus Status
        {
            get => _productStatus;
            private set => _productStatus = value;
        }
        public void SetName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException("Name was not provided.");
            }
            _name = name;
        }
        public void SetPrice(decimal? price)
        {
            _price = price;
        }

        public void SetDescription(string description)
        {
            _description = description;
        }

        public void SetQuantity(int? quantity)
        {
            _quantity = quantity;
        }
        public void SetCategory(CategoryTypes type)
        {
            _categoryType = type;
        }
        public void SetStatus(ProductStatus type)
        {
            _productStatus = type;
        }
    }
}
