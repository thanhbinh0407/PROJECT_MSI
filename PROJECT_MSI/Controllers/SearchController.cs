using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;
using CosplayRentalWeb.Data;

namespace PROJECT_MSI.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tìm kiếm tổng quát
        public IActionResult Index(string searchTerm, string categoryFilter, string priceRange)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return View(new SearchResultsViewModel
                {
                    SearchTerm = "",
                    Products = new List<Product>(),
                    Categories = new List<Category>(),
                    TotalResults = 0,
                    AvailableCategories = _context.Categories.ToList()
                });
            }

            var productsQuery = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(searchTerm) || 
                           p.Description.Contains(searchTerm) ||
                           p.Category.Name.Contains(searchTerm));

            // Apply category filter
            if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "all")
            {
                if (int.TryParse(categoryFilter, out int categoryId))
                {
                    productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
                }
            }

            // Apply price range filter
            if (!string.IsNullOrEmpty(priceRange))
            {
                switch (priceRange)
                {
                    case "0-50000":
                        productsQuery = productsQuery.Where(p => p.PricePerDay <= 50000);
                        break;
                    case "50000-100000":
                        productsQuery = productsQuery.Where(p => p.PricePerDay > 50000 && p.PricePerDay <= 100000);
                        break;
                    case "100000-200000":
                        productsQuery = productsQuery.Where(p => p.PricePerDay > 100000 && p.PricePerDay <= 200000);
                        break;
                    case "200000+":
                        productsQuery = productsQuery.Where(p => p.PricePerDay > 200000);
                        break;
                }
            }

            var products = productsQuery.ToList();
            var categories = _context.Categories
                .Where(c => c.Name.Contains(searchTerm))
                .ToList();

            var viewModel = new SearchResultsViewModel
            {
                SearchTerm = searchTerm,
                Products = products,
                Categories = categories,
                TotalResults = products.Count + categories.Count,
                AvailableCategories = _context.Categories.ToList(),
                SelectedCategoryFilter = categoryFilter,
                SelectedPriceRange = priceRange
            };

            return View(viewModel);
        }
    }

    public class SearchResultsViewModel
    {
        public string SearchTerm { get; set; } = "";
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public int TotalResults { get; set; }
        public List<Category> AvailableCategories { get; set; } = new List<Category>();
        public string SelectedCategoryFilter { get; set; } = "";
        public string SelectedPriceRange { get; set; } = "";
    }
}
