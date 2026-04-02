using Microsoft.AspNetCore.Mvc;
using ViewActionWays.Models;

namespace ViewActionWays.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var product=new Product()
            {
                Id=1,
                Name="Apple",
                Price=10
            };
            //birinci yol en asani viewin icine gondererek
            return View(product);
            //menfisi yanliz 1 deyer gondermek olur 2 ciye icaze yoxdur


            //diger yollar:
            //ViewData["product"]=product;
            //ViewBag.product=product;
            //TempData["product"]=product;


            ViewData["group"] = "PA401";
            ViewBag.group = "PA401-group";
            TempData["group"] = "PA401 is great";
        }
    }
}
