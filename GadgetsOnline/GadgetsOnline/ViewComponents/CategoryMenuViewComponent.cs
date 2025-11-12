
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Mvc;

namespace GadgetsOnline.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var inventory = new Inventory();
            var categories = inventory.GetAllCategories();
            return View(categories);
        }
    }
}