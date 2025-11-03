using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using new_HW3_u24892859.Models;
using System.Collections.Generic;

namespace new_HW3_u24892859.Controllers
{
    
        public class MaintainViewModel
        {
            public List<staffs> StaffList { get; set; }
            public List<customers> CustomerList { get; set; }
            public List<products> ProductList { get; set; }
        }

        public class MaintainController : Controller
        {
            private readonly BikeStoresEntities db = new BikeStoresEntities();

            // GET: Maintain
            public async Task<ActionResult> Index()
            {
                var vm = new MaintainViewModel();

                vm.StaffList = await db.staffs.Include(s => s.stores).ToListAsync();
                vm.CustomerList = await db.customers.ToListAsync();
                vm.ProductList = await db.products.Include(p => p.brands)
                                                 .Include(p => p.categories)
                                                 .ToListAsync();

                return View(vm);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) db.Dispose();
                base.Dispose(disposing);
            }
        }
    
}