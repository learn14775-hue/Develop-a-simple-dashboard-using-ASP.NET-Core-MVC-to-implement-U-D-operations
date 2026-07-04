using Microsoft.AspNetCore.Mvc;
using mini_store.Models;
using mini_store.Data;

namespace mini_store.Controllers
{
    public class ProductsController:Controller
    {
        private readonly AppDbContext _context  ;

        public ProductsController(AppDbContext cn)
        {
            _context=cn;
        }
         


        //داله القراءه
           [Route("dashboard")]

         public IActionResult Index()
        {
            var products=_context.Product.ToList();  // Read All Products
            var categories=_context.Categories.ToList();
            ViewBag.Categories=categories;

            return View(products);
        }


        public IActionResult Create()
        {
            return View();
        }

          
          //داله الإضافة
         [HttpPost]

         public IActionResult Create(Product product)
        {
            _context.Product.Add(product);  // insert into Products Table 
            _context.SaveChanges();

            return RedirectToAction("Index");

        }


            public IActionResult Delete(int id)
        {
            var products=_context.Product.Find(id);

            if(products !=null)
            {
                _context.Product.Remove(products);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
              var products=_context.Product.Find(id);
               var categories=_context.Categories.ToList();
            ViewBag.categories=categories;
               if(products == null)
            {
                return NotFound();
            }

            return View(products);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _context.Product.Update(product);
            _context.SaveChanges();

            return RedirectToAction("index");


        }

    }
}