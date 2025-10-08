using DotnetTask1_MVCCore_CollectionCRUD.Models;

namespace DotnetTask1_MVCCore_CollectionCRUD.Repository
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAllProducts();
        Product GetById(int id);
        void AddProduct(Product product);
        void UpdatePrice(int id,double price);
        void Delete(int id);

    }
}
