
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Mvc;

namespace GadgetsOnline.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly Inventory inventory;

        public CategoryMenuViewComponent(Inventory inventory)
        {
            this.inventory = inventory;
        }

        public IViewComponentResult Invoke()
        {
            var categories = inventory.GetAllCategories();
            return View(categories);
        }
    }
}