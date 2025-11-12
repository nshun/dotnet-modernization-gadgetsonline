using GadgetsOnline.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;


namespace GadgetsOnline.Controllers
{
    public class HomeController : Controller
    {
        private readonly Inventory inventory;

        public HomeController(Inventory inventory)
        {
            this.inventory = inventory;
        }

        public ActionResult Index()
        {
            var products = inventory.GetBestSellers(6);
            return View(products);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}