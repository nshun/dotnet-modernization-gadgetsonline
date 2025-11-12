using System;
using System.Collections.Generic;
using System.Linq;
using GadgetsOnline.Models;
using Microsoft.AspNetCore.Http;


namespace GadgetsOnline.Services
{
    public class OrderProcessing
    {
        private readonly GadgetsOnlineEntities store;

        public OrderProcessing(GadgetsOnlineEntities context)
        {
            store = context;
        }

        internal bool ProcessOrder(Order order, HttpContext httpContext)
        {
            store.Orders.Add(order);
            store.SaveChanges();

            //Process the order
            var cart = ShoppingCart.GetCart(httpContext, store);
            cart.CreateOrder(order);

            return true;
        }
    }
}