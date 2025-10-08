using DotnetTask1_MVCCore_CollectionCRUD.Models;

namespace DotnetTask1_MVCCore_CollectionCRUD.Repository
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> _products = new List<Product>()
        {
            new Product{Id=1, Name="Chocolate",Price=90},
            new Product{Id=2,Name="Bingo",Price=20 },
            new Product{Id=3,Name="Biscuit",Price=30}
        };

        public void AddProduct(Product product)
        {
            _products.Add(product);
            
        }

        public void Delete(int id)
        {
            var product=_products.FirstOrDefault(x=>x.Id==id);
            if (product != null)
            {
                _products.Remove(product);
            }

        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            var product= _products.FirstOrDefault(x => x.Id==id);
            if (product != null)
            {
                return product;
            }
            return null;
        }

        public void UpdatePrice(int id,double price)
        {
            var existing= GetById(id);
            if (existing != null)
            {
                existing.Price = price;
            }
        }
    }
}
