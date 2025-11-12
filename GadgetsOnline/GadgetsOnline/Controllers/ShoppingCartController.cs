using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GadgetsOnline.Models;
using GadgetsOnline.Services;
using GadgetsOnline.ViewModel;
using Microsoft.AspNetCore.Mvc;

using System.Text.Encodings.Web;


namespace GadgetsOnline.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly Inventory inventory;
        private readonly ShoppingCart shoppingCart;

        public ShoppingCartController(Inventory inventory, ShoppingCart shoppingCart)
        {
            this.inventory = inventory;
            this.shoppingCart = shoppingCart;
        }

        // GET: ShoppingCart
        public ActionResult Index()
        {
            shoppingCart.ShoppingCartId = shoppingCart.GetCartId(this.HttpContext);
            var viewModel = new ShoppingCartViewModel
            {
                CartItems = shoppingCart.GetCartItems(),
                CartTotal = shoppingCart.GetTotal()
            };
            return View(viewModel);
        }

        public ActionResult AddToCart(int id)
        {
            shoppingCart.ShoppingCartId = shoppingCart.GetCartId(this.HttpContext);
            shoppingCart.AddToCart(id);
            return RedirectToAction("Index");
        }

        public ActionResult RemoveFromCart(int id)
        {
            shoppingCart.ShoppingCartId = shoppingCart.GetCartId(this.HttpContext);
            int itemCount = shoppingCart.RemoveFromCart(id);
            var productName = inventory.GetProductNameById(id);

            // Display the confirmation message
            var results = new ShoppingCartRemoveViewModel
            {
                Message = HtmlEncoder.Default.Encode(productName) + " has been removed from your shopping cart.",
                CartTotal = shoppingCart.GetTotal(),
                CartCount = shoppingCart.GetCount(),
                ItemCount = itemCount,
                DeleteId = id
            };
            return RedirectToAction("Index");            
        }

    }
}