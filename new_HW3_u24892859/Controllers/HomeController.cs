using new_HW3_u24892859.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace new_HW3_u24892859.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        public class HomeViewModel
        {
            public List<staffs> StaffList { get; set; }
            public List<customers> CustomerList { get; set; }
            public List<products> ProductList { get; set; }

            // For product filtering UI
            public SelectList BrandSelectList { get; set; }
            public SelectList CategorySelectList { get; set; }

            public int? SelectedBrandId { get; set; }
            public int? SelectedCategoryId { get; set; }
        }

        // GET: Home
        public async Task<ActionResult> Index(int? brandId, int? categoryId)
        {
            // Staff
            var staffList = await db.staffs.ToListAsync();

            // Customers
            var customerList = await db.customers.ToListAsync();

            // Products with Brand and Category details
            var productQuery = db.products
                                 .Include(p => p.brands)
                                 .Include(p => p.categories)
                                 .AsQueryable();

            // Apply filters if any
            if (brandId.HasValue)
                productQuery = productQuery.Where(p => p.brand_id == brandId.Value);

            if (categoryId.HasValue)
                productQuery = productQuery.Where(p => p.category_id == categoryId.Value);

            var productList = await productQuery.ToListAsync();

            // Prepare SelectLists for filtering
            var brandSelectList = new SelectList(await db.brands.ToListAsync(), "brand_id", "brand_name");
            var categorySelectList = new SelectList(await db.categories.ToListAsync(), "category_id", "category_name");

            var model = new HomeViewModel
            {
                StaffList = staffList,
                CustomerList = customerList,
                ProductList = productList,
                BrandSelectList = brandSelectList,
                CategorySelectList = categorySelectList,
                SelectedBrandId = brandId,
                SelectedCategoryId = categoryId
            };

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}