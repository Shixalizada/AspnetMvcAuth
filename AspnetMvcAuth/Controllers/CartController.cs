using Microsoft.AspNetCore.Mvc;
using AspnetMvcAuth.Models;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace AspnetMvcAuth.Controllers;

[Authorize] // səbət yalnız login olanlara
public class CartController : Controller
{
    private const string CartKey = "CART";

    private List<CartItem> GetCart()
    {
        var data = HttpContext.Session.GetString(CartKey);
        if (string.IsNullOrEmpty(data))
            return new List<CartItem>();

        return JsonSerializer.Deserialize<List<CartItem>>(data);
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }

    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    public IActionResult Add(int id)
    {
        var products = GetProducts();
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return RedirectToAction("Index", "Home");

        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.Product.Id == id);

        if (item == null)
            cart.Add(new CartItem { Product = product, Quantity = 1 });
        else
            item.Quantity++;

        SaveCart(cart);
        return RedirectToAction("Index", "Cart");
    }

    public IActionResult Increase(int id)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.Product.Id == id);
        if (item != null) item.Quantity++;
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    public IActionResult Decrease(int id)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.Product.Id == id);
        if (item != null)
        {
            item.Quantity--;
            if (item.Quantity <= 0)
                cart.Remove(item);
        }
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    public IActionResult Remove(int id)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.Product.Id == id);
        if (item != null)
            cart.Remove(item);

        SaveCart(cart);
        return RedirectToAction("Index");
    }

    private List<Product> GetProducts()
    {
        return new List<Product>()
        {
            new Product { Id = 1, Name = "Product 1", Price = 10 },
            new Product { Id = 2, Name = "Product 2", Price = 20 },
            new Product { Id = 3, Name = "Product 3", Price = 30 }
        };
    }
}
