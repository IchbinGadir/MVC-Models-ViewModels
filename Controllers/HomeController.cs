using Microsoft.AspNetCore.Mvc;
using Task_12._12._25.Models;
using Task_12._12._25.ViewModels;

namespace Task_12._12._25
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>
            {
                new Product
                { 
                    Image="bilmirem",
                    Name="Phone",
                    Description="Smartphone",
                    Price=1000, DiscountPrice=900,
                    Category="Electronics",
                    Color="Black"
                },
                new Product
                { 
                    Image="bilirem",
                    Name="Laptop",
                    Description="Gaming Laptop",
                    Price=2500, DiscountPrice=2200,
                    Category="Electronics",
                    Color="Silver"
                },
                new Product
                { 
                    Image="bilirem amma demirem",
                    Name="Watch",
                    Description="Smart Watch",
                    Price=300,
                    DiscountPrice=250,
                    Category="Accessories",
                    Color="Blue"
                }
            };

            HomeVM homeVM = new HomeVM
            {
                Products = products
            };

            return View(homeVM);
        }
        public IActionResult Details()
        {
            return View();
        }

        public IActionResult Product()
        {
            return View();
        }

    }
}
