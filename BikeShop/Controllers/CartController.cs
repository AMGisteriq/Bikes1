using BikeShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace BikeShop.Controllers
{
    public class CartController : Controller
    {


             private const string SessionCartKey = "Cart";

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey);
            if (cart == null)
            {
                cart = new List<CartItem>();
                HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
            }
            return cart;
        }

       
        public IActionResult AddToCart(int id, string name, decimal price)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.Id == id);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Product = new Product { Id = id, Name = name, Price = price },
                    Quantity = 1
                });
            }
            HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.Id == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
            return RedirectToAction("Index");
        }
    }
}

   