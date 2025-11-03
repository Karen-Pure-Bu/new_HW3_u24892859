using new_HW3_u24892859.Models;
using new_HW3_u24892859.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Data.Entity;
using System.Web.Mvc;

namespace new_HW3_u24892859.Controllers
{
    public class ReportController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities(); // your EF context

        // GET: Report
        public async Task<ActionResult> Index()
        {
            // Existing report data fetch (grouped by product)
            var reportData = await db.order_items
                .Include(o => o.orders)
                .Include(o => o.products)
                .GroupBy(o => o.product_id)
                .Select(g => new
                {
                    ProductName = g.FirstOrDefault().products.product_name,
                    BrandName = g.FirstOrDefault().products.brands.brand_name,
                    CategoryName = g.FirstOrDefault().products.categories.category_name,
                    TotalOrders = g.Count()
                })
                .ToListAsync();

            ViewBag.ReportData = reportData;

            // Document archive logic
            string reportsFolder = Server.MapPath("~/SavedReports");
            if (!Directory.Exists(reportsFolder))
                Directory.CreateDirectory(reportsFolder);

            ViewBag.SavedReports = Directory.GetFiles(reportsFolder)
                                            .Select(f => Path.GetFileName(f))
                                            .ToList();

            return View();
        }

        // Save report to folder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveReport(string fileName, string fileType)
        {
            if (string.IsNullOrEmpty(fileName))
                return RedirectToAction("Index");

            string folder = Server.MapPath("~/SavedReports");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fullPath = Path.Combine(folder, fileName + "." + fileType);

            // Simple CSV for example
            var data = await db.order_items
                               .Include(o => o.products)
                               .Include(o => o.orders)
                               .ToListAsync();

            using (var writer = new StreamWriter(fullPath))
            {
                await writer.WriteLineAsync("Product,Brand,Category,Quantity");
                foreach (var item in data)
                {
                    string line = $"{item.products.product_name},{item.products.brands.brand_name},{item.products.categories.category_name},1";
                    await writer.WriteLineAsync(line);
                }
            }

            return RedirectToAction("Index");
        }

        // Download saved report
        public FileResult Download(string fileName)
        {
            string folder = Server.MapPath("~/SavedReports");
            string path = Path.Combine(folder, fileName);

            if (!System.IO.File.Exists(path))
                return null;

            string contentType = MimeMapping.GetMimeMapping(path);
            return File(path, contentType, fileName);
        }

        // Delete saved report
        [HttpPost]
        public ActionResult DeleteFile(string fileName)
        {
            string folder = Server.MapPath("~/SavedReports");
            string path = Path.Combine(folder, fileName);

            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    
}
}