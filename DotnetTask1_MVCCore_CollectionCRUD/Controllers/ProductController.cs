using DotnetTask1_MVCCore_CollectionCRUD.Models;
using DotnetTask1_MVCCore_CollectionCRUD.Repository;
using Microsoft.AspNetCore.Mvc;

namespace DotnetTask1_MVCCore_CollectionCRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult DisplayProductById()
        {
            return View();
        }
            [HttpPost]
        public IActionResult DisplayProductById(int id)
        {
            var prod = _productRepository.GetById(id);
            return View(prod);
        }
        public IActionResult DisplayAllProducts()
        {
            var products = _productRepository.GetAllProducts();
            

            return View(products);
        }
        [HttpGet]
        public IActionResult AddNewProduct()
        {

            return View();
        }
        [HttpPost]
        public IActionResult AddNewProduct(Product product)
        {
            _productRepository.AddProduct(product);
            return RedirectToAction("DisplayAllProducts");
            
        }
        [HttpGet]
        public IActionResult UpdateProductPrice()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UpdateProductPrice(int id, double price)
        {
            var product = _productRepository.GetById(id);
            if (product != null)
            {
                _productRepository.UpdatePrice(id, price);
            }
            return RedirectToAction("DisplayAllProducts");
                   }
        [HttpGet]
        public IActionResult DeleteProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {

            var product = _productRepository.GetById(id);
            if (product != null)
            {
                _productRepository.Delete(id);
            }
            return RedirectToAction("DisplayAllProducts");
        }
    }
}
