using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GadgetsOnline.Models;
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Http;


namespace GadgetsOnline.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly OrderProcessing orderProcessing;

        public CheckoutController(OrderProcessing orderProcessing)
        {
            this.orderProcessing = orderProcessing;
        }

        // GET: Checkout
        public ActionResult Index()
        {
            return View();
        }

        // GET: Checkout
        public ActionResult AddressAndPayment()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddressAndPayment(Order order)
        {

            try
            {

                order.Username = "Anonymous";
                order.OrderDate = DateTime.Now;

                bool result = orderProcessing.ProcessOrder(order, this.HttpContext);

                return RedirectToAction("Complete",
                    new { id = order.OrderId });
            }
            catch
            {
                //Invalid - redisplay with errors
                return View(order);
            }
        }

        public ActionResult Complete(int id)
        {
            return View(id);
        }
    }
}